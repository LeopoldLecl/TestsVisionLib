using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;

public class Void3DBehaviour : Void3DBase
{
    protected override void Awake()
    {
        //自定义对焦：CameraFocusMode的值为-1时，为infinity模式，值为2时为continuous-video模式
        //CameraFocusMode = -1;

        Application.targetFrameRate = 60;

        base.Awake();
      
    }

}