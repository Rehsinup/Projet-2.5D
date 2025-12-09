using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class CanView : Conditional
{
	public PolygonCollider2D viewCollider;

    public override TaskStatus OnUpdate()
	{
		if (viewCollider == null)
		{
			Debug.LogError("View Collider is not assigned.");
			return TaskStatus.Failure;
        }

		

        return TaskStatus.Success;
	}
}