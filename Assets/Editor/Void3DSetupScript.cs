using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class VoidARSetupScript {
	static VoidARSetupScript()
	{


        GraphicsDeviceType[] apis_ios = { GraphicsDeviceType.OpenGLES2, GraphicsDeviceType.Metal };
		PlayerSettings.SetGraphicsAPIs ( BuildTarget.iOS, apis_ios );
		PlayerSettings.SetUseDefaultGraphicsAPIs (BuildTarget.iOS, false);

		GraphicsDeviceType[] apis_android = { GraphicsDeviceType.OpenGLES2 };
		PlayerSettings.SetGraphicsAPIs ( BuildTarget.Android, apis_android );
		PlayerSettings.SetUseDefaultGraphicsAPIs (BuildTarget.Android, false);
#if UNITY_2017_2_OR_NEWER
        PlayerSettings.SetMobileMTRendering(BuildTargetGroup.Android, false);
#endif
    }
}

