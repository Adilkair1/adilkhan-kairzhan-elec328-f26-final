using UnityEngine;

// Feeds the preview rock the PROJECTOR's frame and view-projection matrix,
// so in VR it looks like the real projector is shining on the rock.
[ExecuteAlways]
public class ProjectorPreview : MonoBehaviour
{
    static readonly int TextureId = Shader.PropertyToID("_UserViewTexture");
    static readonly int MatrixId = Shader.PropertyToID("_UserViewProjection");

    [SerializeField] Camera projectorCamera;
    [SerializeField] Renderer[] previewSurfaces;

    MaterialPropertyBlock properties;

    void LateUpdate()
    {
        if (!projectorCamera || !projectorCamera.targetTexture || previewSurfaces == null)
            return;

        if (properties == null)
            properties = new MaterialPropertyBlock();

        // Same math as UserViewProjection.cs, but for the projector: P_projector * V_projector
        Matrix4x4 viewProjection = projectorCamera.projectionMatrix * projectorCamera.worldToCameraMatrix;

        foreach (Renderer surface in previewSurfaces)
        {
            if (!surface)
                continue;

            surface.GetPropertyBlock(properties);
            properties.SetTexture(TextureId, projectorCamera.targetTexture);
            properties.SetMatrix(MatrixId, viewProjection);
            surface.SetPropertyBlock(properties);
        }
    }
}