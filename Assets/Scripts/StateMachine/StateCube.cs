using UnityEngine;

public class StateCube : MonoBehaviour
{
    private StateMachine stateMachine;

    MeshRenderer meshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        ChangeColorAction colorA = new ChangeColorAction("colorA", Color.red, meshRenderer);
        ChangeColorAction colorB = new ChangeColorAction("colorB", Color.blue, meshRenderer);
        //DistanceTransition transitionAtoB = new DistanceTransition(colorB, transform, 5);
        TimeTransition transitionAtoBTime = new TimeTransition(colorB, 10f);
        TimeTransition transitionBtoA = new TimeTransition(colorA, 4f);

        //colorA.AddTransition(transitionAtoB);
        //colorA.AddTransition(transitionAtoBTime);
        colorB.AddTransition(transitionBtoA);

        stateMachine = new StateMachine(colorA);
        stateMachine.isActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.Update();
    }
}
