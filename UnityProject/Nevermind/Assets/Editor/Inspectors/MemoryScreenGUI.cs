using System.Collections.Generic;
using Nevermind.MemorySystem;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MemoryScreen))]
public class MemoryScreenGUI : Editor
{
    [DrawGizmo(GizmoType.Selected | GizmoType.Active)]
    private void OnSceneGUI()
    {
        MemoryScreenGraphics graphics = serializedObject.FindProperty("graphics").objectReferenceValue as MemoryScreenGraphics;
        if (graphics == null) return;
        
        SerializedObject graphicsSO = new SerializedObject(graphics);
        
        SerializedProperty start = graphicsSO.FindProperty("startPoint");
        SerializedProperty end = graphicsSO.FindProperty("endPoint");
        GameObject startObj = graphics.transform.GetChild(0).gameObject;
        GameObject endObj = graphics.transform.GetChild(1).gameObject;
        EdgeCollider2D coll = ((MemoryScreen)target).GetComponent<EdgeCollider2D>();
        
        Vector3 sp = graphics.transform.InverseTransformPoint(Handles.PositionHandle(startObj.transform.position, Quaternion.identity));
        Vector3 ep = graphics.transform.InverseTransformPoint(Handles.PositionHandle(endObj.transform.position, Quaternion.identity));
        
        startObj.transform.localPosition = sp;
        endObj.transform.localPosition = ep;
        
        start.vector3Value = sp;
        end.vector3Value = ep;
        graphicsSO.ApplyModifiedProperties();

        coll.SetPoints(new List<Vector2>() { sp, ep });
    }
}