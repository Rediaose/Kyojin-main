using UnityEngine;

[ExecuteInEditMode]
public class FogOfWarPost : MonoBehaviour
{
    public Material fogMaterial;
    public Vector3 center = Vector3.zero;
    public float radius = 35f;
    public float softness = 3f;
    public Color fogColor = new Color(0,0,0,0.85f);

    Camera cam;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
        cam.depthTextureMode |= DepthTextureMode.Depth; // 必须
    }

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (!fogMaterial) { Graphics.Blit(src, dest); return; }

        // 用 GPU 投影矩阵，避免平台差异，然后再求逆传给 shader
        var gpuProj      = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false);
        var invGpuProj   = gpuProj.inverse;
        var camToWorld   = cam.cameraToWorldMatrix;

        fogMaterial.SetMatrix("_InvProj", invGpuProj);
        fogMaterial.SetMatrix("_CamToWorld", camToWorld);

        fogMaterial.SetVector("_Center", center);
        fogMaterial.SetFloat ("_Radius", radius);
        fogMaterial.SetFloat ("_Softness", softness);
        fogMaterial.SetColor ("_FogColor", fogColor);

        Graphics.Blit(src, dest, fogMaterial);
    }
}