using UnityEngine;

public class DebugVFXLunch : MonoBehaviour
{
    public VFXManager vfxManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LaunchVFX(string vfxName)
    {
        Vector3 position = transform.position;
        vfxManager.PlayAnimation(vfxName, position);
    }
}
