using UnityEditor;
using UnityEngine;

public class AnimationLunchAction : StateAction
{
    AnimationControleur _animationControleur;
    string _animationName;
    Rigidbody2D _rigidbody;

    public AnimationLunchAction(string name, AnimationControleur animationControleur, string animationName, Rigidbody2D rigidbody) : base(name)
    {
        _animationControleur = animationControleur;
        _animationName = animationName;
        _rigidbody = rigidbody;
    }

    public override void Init()
    {
        base.Init();
        _animationControleur.PlayAnimation(_animationName);
        _rigidbody.linearVelocity = Vector2.zero;
    }
}
