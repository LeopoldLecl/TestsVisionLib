using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.IO;
using UnityEngine;
#if UNITY_IOS
public class Void3DiOSHelper : IVoid3DHelper
{
    const string dllName = "__Internal";
    [DllImport(dllName)]
    private static extern void _initBGTexture(ref int textureY, ref int textureCbCr, ref int width, ref int height);
    [DllImport(dllName)]
	private static extern void _initLibrary(int type, int trackmax, bool isMirror, float scenescale,int focusMode);
    [DllImport(dllName)]
    private static extern void _getFOV(int width, int height, ref float fovx, ref float scalex, ref float scaley, ref float scalesilx,ref float scalesily);
    [DllImport(dllName)]
    private static extern void _openCamera(int cameraIndex, ref int opened);
    [DllImport(dllName)]
    private static extern void _closeCamera();
    [DllImport(dllName)]
    private static extern void _startCapture();
    [DllImport(dllName)]
    private static extern void _stopCapture();
    [DllImport(dllName)]
    private static extern void _getMatchResult(IntPtr frame, ref int width, ref int height, ref int flip, double[] matrix, byte[] markers, ref int mainMarker, int[] scores);
    [DllImport(dllName)]
    private static extern void _unloadResource();


    [DllImport(dllName)]
    private static extern void _reset();
    [DllImport(dllName)]
    private static extern void _getTrackStatus(int[] status);


    [DllImport(dllName)]
    private static extern bool _checkNet();
  
  


    [DllImport(dllName)]
    private static extern void _startProfile();
    [DllImport(dllName)]
    private static extern void _stopProfile();



    [DllImport(dllName)]
    private static extern void setMirror(bool isMirror);

    [DllImport(dllName)]
    private static extern void _setAPPKey(string appkey, ref int result);

    [DllImport(dllName)]
    private static extern void _environmentalLight(ref float intensity);

    [DllImport(dllName)]
    private static extern void _setFlashTorchMode(bool open);

    [DllImport(dllName)]
    private static extern void _setModelInfo(IntPtr modelInfo);




    // [DllImport(dllName)]
    // private static extern void _getPostionOnTarget(int inputX, int inputY, ref int outputX, ref int outputY);


    //[DllImport(dllName)]
    //private static extern void savePhotosAlbum(string imageFilePath); //和录屏同一个静态库


	public void Init(int markerType, bool enableExtensionTracking, int trackmax, bool isMirror, float sceneScale,int focusMode)
    {
		//Debug.Log ("sdfsdfdffdfsfs");
		//Debug.Log ("Markertype111: " + markerType );
		_initLibrary(markerType, trackmax,isMirror,sceneScale,focusMode);
       
    }

    public void InitBGTexture(ref int textureY, ref int textureCbCr, ref int width, ref int height)
    {
        _initBGTexture(ref textureY, ref textureCbCr, ref width, ref height);
    }

    public void GetFOV(int width, int height, ref float fovx, ref float scalex, ref float scaley, ref float scalesilx,ref float scalesily)
    {
        _getFOV(width, height, ref fovx, ref scalex, ref scaley,ref scalesilx, ref scalesily);
    }

    public bool OpenCamera(int cameraIndex, int cameraWidth, int cameraHeight, int focusMode)
    {
        int isOpen = 0;
        _openCamera(cameraIndex, ref isOpen);
        return isOpen == 1;
    }

    public void CloseCamera()
    {
        _closeCamera();
    }

    public void StartCapture()
    {
        _startCapture();
    }

    public void StopCapture()
    {
        _stopCapture();
    }

    public void GetMatchResult(IntPtr frame, ref int width, ref int height, ref int flip, double[] matrix, byte[] markers, ref int mainMarker, int[] scores)
    {
        _getMatchResult(frame, ref width, ref height, ref flip, matrix, markers, ref mainMarker, scores);
    }



    public void Reset()
    {
        _reset();
    }

    public int GetTrackingStatus()
    {
        int[] status = new int[1];
        _getTrackStatus(status);
        return status[0];
    }
    
    
    public bool HasNetworkConnection()
    {
        return _checkNet();
    }

  
    public void AddImageTarget(string path, byte[] data, int width, int height)
    {
       // _addTarget(path, data, width, height);
       // Debug.Log("width:" + width + "height:" + height);
    }

    
    public void UnloadResource()
    {
        _unloadResource();
    }

    

    private Texture2D videoPlayShareTexture;
    public Texture2D VideoPlayInit()
    {
        if (videoPlayShareTexture == null)
        {
            videoPlayShareTexture = new Texture2D(0, 0, TextureFormat.RGBA32, false);
            videoPlayShareTexture.filterMode = FilterMode.Bilinear;
            videoPlayShareTexture.wrapMode = TextureWrapMode.Clamp;
        }
        return videoPlayShareTexture;
    }

    
    public void SaveScreenshot(string imageFilePath)
    {
        //savePhotosAlbum(imageFilePath);
    }


    public void StartProfile()
    {
        _startProfile();
    }

    public void StopProfile()
    {
        _stopProfile();
    }

    

    public void SetCameraMirror(bool isMirror)
    {
        setMirror(isMirror);
    }

    public void SetAPPKey(string appkey, ref int result)
    {
        _setAPPKey(appkey, ref result);
    }

    public void GetEnvironmentalLight(ref float intensity)
    {
        _environmentalLight(ref intensity);
    }

    public void SetFlashTorchMode(bool open)
    {
        _setFlashTorchMode(open);
    }

    public virtual void SetModelInfo(IntPtr modelInfo)
    {
        _setModelInfo(modelInfo);
    }
}
#endif