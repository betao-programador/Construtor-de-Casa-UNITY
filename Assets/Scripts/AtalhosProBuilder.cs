using UnityEngine;
using UnityEditor;
using System.Linq;
[InitializeOnLoad]
public static class AtalhosProBuilder
{
    private static int cantoAtual;
    private static GameObject ultimoMovel;

    static AtalhosProBuilder() { SceneView.duringSceneGui += DuranteSceneGUI; }
    
    [MenuItem("ProBuilder/Inverter Dimensões X e Z %g")] // CTRL + G Gira o objeto em 90°
    private static void InverterXZProBuilder()
    {
        foreach (GameObject obj in Selection.gameObjects) ProBuilderShapeUtility.InverterDimensõesXZ(obj);
    }

    [MenuItem("ProBuilder/Abrir Boolean (CSG) Tool %&e")] // CTRL + ALT + E Abre a janela de CSG
    private static void AbrirJanelaCSGProBuilder() { EditorApplication.ExecuteMenuItem("Tools/ProBuilder/Experimental/Boolean (CSG) Tool"); }

    private static void DuranteSceneGUI(SceneView sceneView) // Chama JanelaSnap do objeto ativo, se houver
    {
        Event e = Event.current;
        if (e.type != EventType.KeyDown) return;

        if (!e.control) return;

        if (e.keyCode == KeyCode.G)
        {
            InverterXZProBuilder();
            e.Use();
            sceneView.Repaint();
            return;
        }

        if (e.keyCode == KeyCode.L)
        {
            if (e.shift)
                EncostarObjetoNoApoio(); // CTRL + SHIFT + L Encosta no chão ou no apoio abaixo
            else
                ColarParedeNoCanto(); // CTRL + L Ajusta a parede ao canto da parede mais próxima

            e.Use();
            sceneView.Repaint();
            return;
        }

        if (e.keyCode != KeyCode.M) return; // CTRL + M Centraliza o bloco no meio da parede
        GameObject selecionado = Selection.activeGameObject;
        if (selecionado == null) return;
        if (!selecionado.TryGetComponent<JanelaSnap>(out var janela)) return;
        Undo.RecordObject(janela.transform, "Centralizar Janela");
        janela.CentralizarNoMeio();
        EditorUtility.SetDirty(janela.transform);
        e.Use();
        sceneView.Repaint();
    }

[MenuItem("Ferramentas/Colar Parede", false, 0)]
private static void ColarParede()
{
    ColarParedeNoCanto();
}

[MenuItem("Ferramentas/Encostar no chão ou apoio", false, 1)]
private static void EncostarObjetoNoApoioMenu()
{
    EncostarObjetoNoApoio();
}

private static void EncostarObjetoNoApoio()
{
    GameObject selecionado = Selection.activeGameObject;

    if (selecionado == null) return;

    if (!TentarObterLimitesRenderizados(selecionado, out Bounds limitesSelecionado))
    {
        Debug.LogWarning("O objeto selecionado não possui um Renderer para calcular sua base.", selecionado);
        return;
    }

    float alturaApoio = 0f;
    Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);

    for (int i = 0; i < renderers.Length; i++)
    {
        Renderer renderer = renderers[i];
        Transform transformRenderer = renderer.transform;

        if (transformRenderer == selecionado.transform
            || transformRenderer.IsChildOf(selecionado.transform)
            || selecionado.transform.IsChildOf(transformRenderer))
            continue;

        Bounds limitesApoio = renderer.bounds;

        if (limitesApoio.max.x < limitesSelecionado.min.x
            || limitesApoio.min.x > limitesSelecionado.max.x
            || limitesApoio.max.z < limitesSelecionado.min.z
            || limitesApoio.min.z > limitesSelecionado.max.z
            || limitesApoio.max.y > limitesSelecionado.max.y)
            continue;

        if (limitesApoio.max.y <= alturaApoio) continue;

        alturaApoio = limitesApoio.max.y;
    }

    float deslocamentoY = alturaApoio - limitesSelecionado.min.y;

    Undo.RecordObject(selecionado.transform, "Encostar no chão ou apoio");
    selecionado.transform.position += Vector3.up * deslocamentoY;
    EditorUtility.SetDirty(selecionado.transform);
    SceneView.RepaintAll();
}

private static bool TentarObterLimitesRenderizados(GameObject objeto, out Bounds limites)
{
    Renderer[] renderers = objeto.GetComponentsInChildren<Renderer>(true);

    if (renderers.Length == 0)
    {
        limites = new Bounds();
        return false;
    }

    limites = renderers[0].bounds;

    for (int i = 1; i < renderers.Length; i++)
        limites.Encapsulate(renderers[i].bounds);

    return true;
}

private static void ColarParedeNoCanto()
{
    GameObject movel = Selection.activeGameObject;

    if (movel == null) return;

    if (movel != ultimoMovel)
    {
        ultimoMovel = movel;
        cantoAtual = 0;
    }

    GameObject referencia = EncontrarParedeMaisProxima(movel);

    if (referencia == null) return;

    if (EixoXParalelo(movel, referencia)) ProBuilderShapeUtility.InverterDimensõesXZ(movel);
    Vector3 direçãoParaFora = (movel.transform.position - referencia.transform.position).normalized;
    Vector3 pontoMovel = EncontrarCantoExterior(movel, direçãoParaFora);
    Vector3 pontoReferencia = GetCantoSuperior(referencia, cantoAtual);
    Undo.RecordObject(movel.transform, "Colar Parede");
    movel.transform.position += pontoReferencia - pontoMovel;
    cantoAtual = (cantoAtual + 1) % 8;
    Debug.Log(cantoAtual);
    
}

static bool EixoXParalelo(GameObject primeiro, GameObject segundo)
{
    Vector3 eixoXPrimeiro = primeiro.transform.right;
    Vector3 eixoXSegundo = segundo.transform.right;

    return Mathf.Abs(Vector3.Dot(eixoXPrimeiro.normalized, eixoXSegundo.normalized)) >= 0.999f;
}

static Bounds GetBounds(GameObject objeto)
{
    MeshFilter meshFilter = objeto.GetComponent<MeshFilter>();

    if (meshFilter == null || meshFilter.sharedMesh == null)
        return new Bounds(objeto.transform.position, Vector3.zero);

    return meshFilter.sharedMesh.bounds;
}

static Vector3 GetCantoSuperior(GameObject objeto, int canto)
{
    Bounds bounds = GetBounds(objeto);

    Vector3 pontoLocal = canto switch
    {
        0 => new Vector3(bounds.min.x, bounds.max.y, bounds.min.z),
        1 => new Vector3(bounds.max.x, bounds.max.y, bounds.min.z),
        2 => new Vector3(bounds.max.x, bounds.max.y, bounds.min.z),
        3 => new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
        4 => new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
        5 => new Vector3(bounds.max.x, bounds.max.y, bounds.max.z),
        6 => new Vector3(bounds.max.x, bounds.max.y, bounds.max.z),
        7 => new Vector3(bounds.min.x, bounds.max.y, bounds.min.z),
        _ => bounds.min
    };

    return objeto.transform.TransformPoint(pontoLocal);
}

static Vector3 EncontrarCantoExterior(GameObject objeto, Vector3 direção)
{
    Vector3 centro = objeto.transform.TransformPoint(GetBounds(objeto).center);
    Vector3 maisExterior = GetCantoSuperior(objeto, 0);
    float maiorProjeção = Vector3.Dot(maisExterior - centro, direção);

    for (int i = 1; i < 8; i++)
    {
        Vector3 candidato = GetCantoSuperior(objeto, i);
        float projeção = Vector3.Dot(candidato - centro, direção);

        if (projeção <= maiorProjeção) continue;

        maiorProjeção = projeção;
        maisExterior = candidato;
    }

    return maisExterior;
}

static GameObject EncontrarParedeMaisProxima(GameObject origem)
{
    GameObject[] objetos = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);

    GameObject maisProxima = null;
    float menorDistancia = float.MaxValue;

    for (int i = 0; i < objetos.Length; i++)
    {
        GameObject objeto = objetos[i];

        if (objeto == origem) continue;
        if (objeto.GetComponent<MeshFilter>() == null) continue;

        float distancia = Vector3.Distance(origem.transform.position, objeto.transform.position);

        if (distancia >= menorDistancia) continue;

        menorDistancia = distancia;
        maisProxima = objeto;
    }

    return maisProxima;
}
}