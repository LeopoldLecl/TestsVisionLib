using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateInitData : MonoBehaviour {

    public GameObject Model3D;
    public string outputPath;
    //public string contour_name;
    private Texture2D contour_tex;
    // Use this for initialization
    void Start () {
        contour_tex = new Texture2D(1, 1);
    }
	
	// Update is called once per frame
	void Update () {
		
	}


    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination);

        RenderTexture.active = destination;
        if (contour_tex.width != source.width || contour_tex.height != source.height)
            contour_tex = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        // false, meaning no need for mipmaps
        contour_tex.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        contour_tex.Apply();
        RenderTexture.active = null; //can help avoid errors 
    }

   

    private void writeFloat(System.IO.FileStream filestream, float val)
    {
        byte[] b = System.BitConverter.GetBytes(val);
        filestream.Write(b, 0, 4);
    }
    private void writeInt(System.IO.FileStream filestream, int val)
    {
        byte[] b = System.BitConverter.GetBytes(val);
        filestream.Write(b, 0, 4);
    }

    private void writeVector3(System.IO.FileStream filestream, Vector3 val)
    {
        writeFloat(filestream, val.x);
        writeFloat(filestream, val.y);
        writeFloat(filestream, val.z);
    }

    public void CreateContour()
    {
        if ( contour_tex != null )
        {
            byte[] png_bytes;
            png_bytes = contour_tex.EncodeToPNG();
            string contour_name = Model3D.name + ".png";
            string pose_name = Model3D.name + ".bytes";
            System.IO.File.WriteAllBytes(outputPath + "/" + contour_name, png_bytes);

            System.IO.FileStream filestream = new System.IO.FileStream(outputPath + "/" + pose_name, System.IO.FileMode.Create, System.IO.FileAccess.Write);
            Vector3 rot = Model3D.transform.localRotation.ToEuler();

            writeVector3(filestream,Model3D.transform.position);
            writeVector3(filestream, Model3D.transform.localScale);
            writeVector3(filestream, rot);

            int subObjCount = Model3D.transform.childCount;


            writeInt(filestream, subObjCount);
            for (int meshIdx = 0; meshIdx < subObjCount; meshIdx++)
            {
                GameObject subObj = Model3D.transform.GetChild(meshIdx).gameObject;
                Mesh mesh = subObj.GetComponent<MeshFilter>().sharedMesh;
                List<Vector3> _vertices = new List<Vector3>();
                mesh.GetVertices(_vertices);

                if (_vertices.Count == 0 )
                {
                    Debug.Log("Initialization data created Error!!!");
                    return;
                }

                writeInt(filestream, _vertices.Count);
                for (int i = 0; i < _vertices.Count; i++)
                {
                    writeVector3(filestream, _vertices[i]);
                }

                writeInt(filestream, mesh.subMeshCount);
                for (int i = 0; i < mesh.subMeshCount; i++)
                {
                    int[] indices = mesh.GetIndices(i);
                    writeInt(filestream, indices.Length);
                    for (int j = 0; j < indices.Length; j++)
                    {
                        writeInt(filestream, indices[j]);
                    }
                }
            }

            filestream.Close();

            Debug.Log("Initialization data created successfully.");
        }
       
    }
}
