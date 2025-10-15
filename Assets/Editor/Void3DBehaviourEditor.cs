using UnityEngine;
using System.Collections;
using UnityEditor;
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;


[CustomEditor(typeof(Void3DBehaviour))]
public class Void3DBehaviourEditor : Editor
{

#if UNITY_IPHONE
    const string dllName = "__Internal";
#elif UNITY_ANDROID
    const string dllName = "Void3D-Plugin";
#else
    const string dllName = "Void3D-Plugin";
#endif
    [DllImport(dllName)]
    private static extern void _getCameraList(byte[] names);

    // Use this for initialization
	Void3DBehaviourEditor() {
    }

    public override void OnInspectorGUI()
    {
        Void3DBehaviour obj = target as Void3DBehaviour;
        EditorStyles.textField.wordWrap = true;
        obj.appKey = EditorGUILayout.TextField("App License Key", obj.appKey, new GUILayoutOption[] { GUILayout.MinHeight(30f), GUILayout.MaxHeight(50f) });

        obj.modelTarget = EditorGUILayout.ObjectField("ModelTarget", obj.modelTarget, typeof(GameObject), true) as GameObject;

	//obj.useAREnvironmentProbe = EditorGUILayout.Toggle("Use EnvironmentProbe", obj.useAREnvironmentProbe);

#if UNITY_IPHONE || UNITY_ANDROID
        //string[] deviceNames = new string[2];
        //deviceNames[0] = "后置摄像头";
        //if (obj.markerType == VoidARBehaviour.EMarkerType.Image)
        //{
        //    deviceNames[1] = "前置摄像头";
        //}
        //obj.CameraIndex = EditorGUILayout.Popup("Camera", obj.CameraIndex, deviceNames);
        //EditorUtility.SetDirty(target);
#else
        byte[] names = new byte[1024];
        _getCameraList(names);
        string result = System.Text.Encoding.UTF8.GetString(names);
        char[] delimiterChars = { ',' };
        string[] deviceNames = result.Split(delimiterChars);
        obj.CameraIndex = EditorGUILayout.Popup("Camera Device", obj.CameraIndex, deviceNames);

#endif

        EditorUtility.SetDirty(target);
        Undo.RecordObject(target,"change property");
    }

}
