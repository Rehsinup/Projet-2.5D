using TMPro.EditorUtilities;
using UnityEditor.SettingsManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutlineRenderPass : ScriptableRenderPass
{
    private Material _material = null;
    private OutlineSettings _settings = null;
    private RenderTargetIdentifier _source;
    private RenderTargetIdentifier _mainTex;
    private string _profilerTag = null;

    public void Setup(ScriptableRenderer renderer, string profilerTag)
    {
        _profilerTag = profilerTag;

        VolumeStack stack = VolumeManager.instance.stack;
        _settings = stack.GetComponent<OutlineSettings>();
        renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;

        if (_settings != null && _settings.IsActive())
        {
            renderer.EnqueuePass(this);
            _material = new Material(Shader.Find("Shader Graphs/SG_Outline"));
        }
    }

    public void SetCameraColorTarget(ScriptableRenderer renderer)
    {
        // Use the non-obsolete property for the camera color target
        _source = renderer.cameraColorTargetHandle;
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if (_settings != null)
            return;

        int id = Shader.PropertyToID("_MainTex");
        _mainTex = new RenderTargetIdentifier(id);
        cmd.GetTemporaryRT(id, cameraTextureDescriptor);

        base.Configure(cmd, cameraTextureDescriptor);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if (_settings == null || !_settings.IsActive())

            return;

        CommandBuffer cmd = CommandBufferPool.Get(_profilerTag);
        cmd.Blit(_source, _mainTex);
        _material.SetFloat("_Thickness", _settings.Thickness.value);
        cmd.Blit(_mainTex, _source, _material);

        context.ExecuteCommandBuffer(cmd);
        cmd.Clear();
        CommandBufferPool.Release(cmd);
    }

    public override void FrameCleanup(CommandBuffer cmd)
    {
        int id = Shader.PropertyToID("_MainTex");
        cmd.ReleaseTemporaryRT(id);
    }
}
