using UnityEngine.Rendering.Universal;

public class OutlineFeature : ScriptableRendererFeature
{

    private OutlineRenderPass _pass = null;
    public override void Create()
    {
        name = "Outline";
        _pass = new OutlineRenderPass();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
       _pass.Setup(renderer, "Outline post process");
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        _pass.SetCameraColorTarget(renderer);
    }

}
