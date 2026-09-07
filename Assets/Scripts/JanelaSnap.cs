using UnityEngine;
using UnityEngine.ProBuilder;

[ExecuteAlways]
public class JanelaSnap : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] readonly float distânciaSnap = 0.15f;
    [SerializeField] readonly float distânciaDoTopo = 0.40f;
    [SerializeField] readonly float passo = 0.05f;
    public readonly bool porta;

    void Update()
    {
        if (Application.isPlaying) return;
        Snap();
    }

    public void CentralizarNoMeio()
    {
        Renderer janelaRenderer = GetComponent<Renderer>();
        if (janelaRenderer == null) return;
        Bounds janela = janelaRenderer.bounds;
        ProBuilderMesh parede = ParedePróxima(janela);
        if (parede == null) return;
        Renderer paredeRenderer = parede.GetComponent<Renderer>();
        if (paredeRenderer == null) return;
        Bounds p = paredeRenderer.bounds;
        Vector3 pos = transform.position;
        pos.x = p.center.x;
        pos.z = p.center.z;
        pos.y = p.max.y - distânciaDoTopo - janela.size.y / 2f;
        transform.position = pos;
    }

    void Snap()
    {
        Renderer janelaRenderer = GetComponent<Renderer>();

        if (janelaRenderer == null) return;

        Bounds janela = janelaRenderer.bounds;

        ProBuilderMesh parede = ParedePróxima(janela);

        if (parede == null) return;

        Renderer paredeRenderer = parede.GetComponent<Renderer>();

        if (paredeRenderer == null) return;

    #if UNITY_EDITOR
        if (ProBuilderShapeUtility.InverterSeNecessário(gameObject, parede.gameObject))
        {
            janela = janelaRenderer.bounds;
        }
    #endif

        Bounds p = paredeRenderer.bounds;

        Vector3 pos = transform.position;

        // -----------------------------------------
        // Descobre qual eixo é a espessura da janela
        // -----------------------------------------

        bool espessuraX = janela.size.x < janela.size.z;
        pos.x = espessuraX ? p.center.x : Mathf.Round(pos.x / passo) * passo; // X é a espessura -> fica travado, senão é o eixo livre
        pos.z = espessuraX ? Mathf.Round(pos.z / passo) * passo : p.center.z; // Z é a espessura -> fica travado, senão é o eixo livre

        // -----------------------------------------
        // Y sempre fixo
        // -----------------------------------------

        pos.y = p.max.y - distânciaDoTopo - janela.size.y / 2f;
        transform.position = pos;
    }

    ProBuilderMesh ParedePróxima(Bounds janela)
    {
        ProBuilderMesh melhor = null;
        float menorDistância = float.MaxValue;
        ProBuilderMesh[] meshes = FindObjectsByType<ProBuilderMesh>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (ProBuilderMesh mesh in meshes)
        {
            if (mesh.gameObject == gameObject) continue;
    
            Renderer renderer = mesh.GetComponent<Renderer>();

            if (renderer == null) continue;
                
            Bounds parede = renderer.bounds;

            float distância = DistânciaHorizontal(janela, parede);

            if (distância < menorDistância)
            {
                menorDistância = distância;
                melhor = mesh;
            }
        }

        if (menorDistância <= distânciaSnap) return melhor;
        return null;
    }

    float DistânciaHorizontal(Bounds a, Bounds b)
    {
        float dx = 0f;
        float dz = 0f;

        if (a.max.x < b.min.x) dx = b.min.x - a.max.x;
        else if (a.min.x > b.max.x) dx = a.min.x - b.max.x;

        if (a.max.z < b.min.z) dz = b.min.z - a.max.z;
        else if (a.min.z > b.max.z) dz = a.min.z - b.max.z;

        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}