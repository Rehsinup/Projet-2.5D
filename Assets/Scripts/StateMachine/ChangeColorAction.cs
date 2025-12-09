using UnityEngine;

public class ChangeColorAction : StateAction
{
    Color color;
    MeshRenderer meshRenderer;

    public ChangeColorAction(string name, Color newColor, MeshRenderer newMeshRenderer) : base(name)
    {
        color = newColor;
        meshRenderer = newMeshRenderer;


    }

    public override void Init()
    {
        base.Init();
        meshRenderer.material.color = color;
    }
}
