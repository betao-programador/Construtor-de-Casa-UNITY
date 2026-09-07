using UnityEngine;
using UnityEditor;
public class AtalhosProBuilder : Editor
{
    private void OnEnable() { SceneView.duringSceneGui += DuranteSceneGUI; }

    private void OnDisable() { SceneView.duringSceneGui -= DuranteSceneGUI; }
    
    [MenuItem("ProBuilder/Inverter Dimensões X e Z %g")] // CTRL + G Gira o objeto em 90°
    private static void InverterXZProBuilder()
    {
        foreach (GameObject obj in Selection.gameObjects) ProBuilderShapeUtility.InverterDimensõesXZ(obj);
    }

    [MenuItem("ProBuilder/Abrir Boolean (CSG) Tool %&e")] // CTRL + ALT + E Abre a janela de CSG
    private static void AbrirJanelaCSGProBuilder() { EditorApplication.ExecuteMenuItem("Tools/ProBuilder/Experimental/Boolean (CSG) Tool"); }

    private void DuranteSceneGUI(SceneView sceneView) // Chama JanelaSnap do objeto ativo, se houver
    {
        Event e = Event.current;
        if (e.type != EventType.KeyDown || e.keyCode != KeyCode.M || !e.control) return; // CTRL + M Centraliza o bloco no meio da parede
        GameObject selecionado = Selection.activeGameObject;
        if (selecionado == null) return;
        if (!selecionado.TryGetComponent<JanelaSnap>(out var janela)) return;
        Undo.RecordObject(janela.transform, "Centralizar Janela");
        janela.CentralizarNoMeio();
        EditorUtility.SetDirty(janela.transform);
        e.Use();
        sceneView.Repaint();
    }
}