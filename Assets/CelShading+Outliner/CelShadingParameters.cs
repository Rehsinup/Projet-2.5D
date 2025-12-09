using UnityEngine;
using System;
public class CelShadingParameters : MonoBehaviour
{

    [Serializable]
    private struct Edges
    {
        [Range(0.0f, 1.0f)] public float Edge;
        [Range(0.0f, 0.1f)] public float Smooth;
    }
    [SerializeField] private Color _shadowColor = Color.black;
    [SerializeField] private Edges _shadowEdges = new Edges() { Edge = 0.5f, Smooth = 0.05f };
    [SerializeField] private Edges _lightsEdges = new Edges() { Edge = 0.5f, Smooth = 0.05f };
    [SerializeField] private Edges _specularEdges = new Edges() { Edge = 0.5f, Smooth = 0.05f };
    [SerializeField] private Edges _fresnelEdges = new Edges() { Edge = 0.5f, Smooth = 0.05f };
    [SerializeField] [Range(3.0f, 10.0f)]private float _fresnelPower = 5.0f;
    void Awake()
    {
        UpdateParameters();
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        UpdateParameters();
    }
#endif

    private void UpdateParameters()
    {
        Shader.SetGlobalColor("_GlobalShadowColor", _shadowColor);

        Shader.SetGlobalFloat("_GlobalShadowEdge", _shadowEdges.Edge);
        Shader.SetGlobalFloat("_GlobalShadowSmoothEdge", _shadowEdges.Smooth);

        Shader.SetGlobalFloat("_GlobalLightsEdge", _lightsEdges.Edge);
        Shader.SetGlobalFloat("_GlobalLightsSmoothEdge", _lightsEdges.Smooth);

        Shader.SetGlobalFloat("_GlobalSpecularEdge", _specularEdges.Edge);
        Shader.SetGlobalFloat("_GlobalSpecularSmoothEdge", _specularEdges.Smooth);

        Shader.SetGlobalFloat("_GlobalFresnelEdge", _fresnelEdges.Edge);
        Shader.SetGlobalFloat("_GlobalFresnelSmoothEdge", _fresnelEdges.Smooth);
        Shader.SetGlobalFloat("_GlobalFresnelPower", _fresnelPower);
    }
}
