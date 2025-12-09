using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static AnimationControleur;

public class VFXManager : MonoBehaviour
{
    [System.Serializable]
    public class VFXAnimation
    {
        public string name;
        public float frameRate = 30;
        public List<Sprite> frames = new List<Sprite>();
    }

    [Header("VFXAnimations")]
    [SerializeField] private List<VFXAnimation> _vfxAnimations;

    public void PlayAnimation(string animationName, Vector3 position)
    {
        VFXAnimation animationToPlay = _vfxAnimations.Find(anim => anim.name == animationName);

        if (animationToPlay == null)
        {
            Debug.LogWarning("VFX Animation not found: " + animationName);
            return;
        }

        StartCoroutine(PlayVFXCoroutine(animationToPlay, position, animationToPlay.frameRate, animationToPlay.frames));
    }

    public void PlayAnimation(string animationName, Transform position)
    {
        PlayAnimation(animationName, position.position);
    }

    IEnumerator PlayVFXCoroutine(VFXAnimation animation, Vector3 position, float frameRate, List<Sprite> frames)
    {
        GameObject vfxObject = new GameObject("VFX_" + animation.name);
        vfxObject.transform.position = position;
        SpriteRenderer spriteRenderer = vfxObject.AddComponent<SpriteRenderer>();
        for (int i = 0; i < frames.Count; i++)
        {
            spriteRenderer.sprite = frames[i];
            yield return new WaitForSeconds(1f / frameRate);
        }
        Destroy(vfxObject);
    }

    //IEnumerator PlayVFXCoroutine(VFXAnimation animation, Vector3 position,float frameRate , List<Sprite> frame)
    //{
    //    GameObject vfxObject = new GameObject("VFX_" + animation.name);
    //    vfxObject.transform.position = position;
    //    SpriteRenderer spriteRenderer = vfxObject.AddComponent<SpriteRenderer>();
    //    for (int i = 0; i < animation.frames.Count; i++)
    //    {
    //        spriteRenderer.sprite = animation.frames[i];
    //        yield return new WaitForSeconds(1f / animation.frameRate);
    //    }
    //    Destroy(vfxObject);
    //}
}
