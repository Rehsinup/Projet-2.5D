using UnityEngine;
using UnityEngine.Rendering;

[SerializeField, VolumeComponentMenu("Outline")]
public class OutlineSettings : VolumeComponent, IPostProcessComponent
{
    public ClampedIntParameter Thickness = new ClampedIntParameter(1,0,5);

    public bool IsActive()
    {
        return Thickness.value > 0 && active;
    }

    public bool IsTileCompatible()
    {
        return false;
    }
}
