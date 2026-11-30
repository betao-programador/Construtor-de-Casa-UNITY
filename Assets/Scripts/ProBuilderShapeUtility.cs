using System.Reflection;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class ProBuilderShapeUtility
{
    public static bool InverterDimensõesXZ(GameObject obj)
    {
#if UNITY_EDITOR
        Component shapeComponent = obj.GetComponent("ProBuilderShape");
        if (shapeComponent == null)
        {
            if (obj.GetComponent("ProBuilderMesh") == null) return false;

            Undo.RecordObject(obj.transform, "Inverter X e Z com Rotação");
            obj.transform.Rotate(0f, 90f, 0f, Space.Self);
            EditorUtility.SetDirty(obj.transform);
            return true;
        }

        SerializedObject serializedShape = new SerializedObject(shapeComponent);
        SerializedProperty sizeProperty = serializedShape.FindProperty("m_Size");
        if (sizeProperty == null) return false;

        Undo.RegisterCompleteObjectUndo(new Object[] { obj.transform, shapeComponent }, "Inverter X e Z com Rotação");

        Vector3 tamanhoAtual = sizeProperty.vector3Value;
        sizeProperty.vector3Value = new Vector3(tamanhoAtual.z, tamanhoAtual.y, tamanhoAtual.x);
        serializedShape.ApplyModifiedProperties();

        obj.transform.Rotate(0f, 90f, 0f, Space.Self);

        MethodInfo reconstructMethod = shapeComponent.GetType().GetMethod("ReconstructWithElements", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        if (reconstructMethod != null) reconstructMethod.Invoke(shapeComponent, null);
        else shapeComponent.SendMessage("UpdateShape", SendMessageOptions.DontRequireReceiver);

        EditorUtility.SetDirty(obj);
        return true;
#else
        return false;
#endif
    }

    public static bool InverterSeNecessário(GameObject janela, GameObject parede, float tolerância = 5f)
    {
        float diferença = Mathf.Abs(Mathf.DeltaAngle(janela.transform.eulerAngles.y, parede.transform.eulerAngles.y));
        diferença = Mathf.Min(diferença, 180f - diferença);
        if (Mathf.Abs(diferença - 90f) > tolerância) return false;
        return InverterDimensõesXZ(janela);
    }
}