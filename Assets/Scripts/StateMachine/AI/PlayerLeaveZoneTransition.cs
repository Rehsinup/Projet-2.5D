using UnityEngine;

public class PlayerLeaveZoneTransition : StateTransition
{
    Collider2D zone;

    public PlayerLeaveZoneTransition(StateAction to, Collider2D zone) : base(to)
    {
        this.zone = zone;
    }

    protected override bool Check()
    {
        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(LayerMask.GetMask("Player"));
        int nbContact = Physics2D.OverlapCollider(zone, contactFilter, new Collider2D[10]);

        if (nbContact <= 0)
        {
            return true;
        }
        return false;
    }
}
