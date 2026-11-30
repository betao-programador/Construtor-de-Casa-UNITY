    using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Reflection;
using System;
using UnityEngine.ProBuilder;

public static class AutoCSG
{
    static readonly Type booleanEditor = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetType("UnityEditor.ProBuilder.BooleanEditor") != null)?.GetType("UnityEditor.ProBuilder.BooleanEditor");
    [MenuItem("ProBuilder/Fazer buracos %#X")]
    public static void FazerBuracos()
    {
        if (booleanEditor == null)
        {
        Debug.LogWarning("Os recursos experimentais do ProBuilder estão desabilitados. Habilite em Edit > Preferences > ProBuilder > Experimental Features Enabled.");
        return;
        }
        List<GameObject> selecionados = Selection.gameObjects.ToList();

        if (selecionados.Count < 2) return;

        GameObject maior = selecionados.OrderByDescending(Volume).First();
        string nomeOriginal = maior.name;

        List<GameObject> resultados = new();
        List<GameObject> menores = selecionados
    .Where(objeto => objeto != maior)
    .OrderByDescending(objeto => objeto.name.Contains("Porta", StringComparison.OrdinalIgnoreCase))
    .ThenBy(objeto => objeto.transform.position.x)
    .ToList();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Auto CSG");
        GameObject resultado = maior;

        for (int i = 0; i < menores.Count; i++)
        {
            Debug.Log($"CSG {i + 1}/{menores.Count}: {resultado.name} - {menores[i].name}");
            resultado = Subtrair(resultado, menores[i]);
            Undo.RegisterCreatedObjectUndo(resultado, "Auto CSG");
            resultados.Add(resultado);
            maior = resultado;
        }

        resultado.name = nomeOriginal;

        for (int i = 0; i < selecionados.Count; i++) Undo.DestroyObjectImmediate(selecionados[i]);
        for (int i = 0; i < resultados.Count - 1; i++) Undo.DestroyObjectImmediate(resultados[i]);

        Selection.activeGameObject = resultado;
        Undo.CollapseUndoOperations(undoGroup);
    }

    static float Volume(GameObject objeto)
    {
        var meshFilter = objeto.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null) return 0;
        Vector3 tamanho = meshFilter.sharedMesh.bounds.size;
        Vector3 escala = objeto.transform.localScale;
        return tamanho.x * Mathf.Abs(escala.x)* tamanho.y * Mathf.Abs(escala.y) * tamanho.z * Mathf.Abs(escala.z);
    }

    static GameObject Subtrair(GameObject maior, GameObject menor)
{
    Material materialParede = maior.GetComponent<MeshRenderer>().sharedMaterial;

    ActionResult resultado = (ActionResult)booleanEditor
        .GetMethod("MenuSubtract", BindingFlags.Public | BindingFlags.Static)
        .Invoke(null, new object[] {
            maior.GetComponent<ProBuilderMesh>(),
            menor.GetComponent<ProBuilderMesh>()
        });

    if (resultado.status != ActionResult.Status.Success) return null;

    GameObject objeto = Selection.activeGameObject;
    ProBuilderMesh mesh = objeto.GetComponent<ProBuilderMesh>();

    mesh.GetComponent<MeshRenderer>().sharedMaterials = new[] { materialParede };

    foreach (Face face in mesh.faces)
        face.submeshIndex = 0;

    mesh.ToMesh();
    mesh.Refresh();

    return objeto;
}
}