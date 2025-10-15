using System.Collections.Generic;
using UnityEngine.Experimental;
using UnityEngine;
public static class VoidARBridge
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        Debug.Log("VoidARBridge");
#if UNITY_ANDROID
        Void3D.GetInstance().helper = new Void3DAndroidHelper();
#elif UNITY_IOS
        Void3D.GetInstance().helper = new Void3DiOSHelper();
#else
        Void3D.GetInstance().helper = new Void3DDefaultHelper();
#endif
    }
}