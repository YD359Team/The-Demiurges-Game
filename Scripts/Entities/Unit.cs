using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space

public class Unit : DamageableWidget
{
    public Player OwningPlayer { get; set; }

    public float BaseAttackDamage { get; set; }
    public int AttackDiceSides { get; set; }
    public int AttackDiceCount { get; set; }
    public float BaseAttackInterval { get; set; }
    public AttackModes AttackMode { get; set; }
    public float AttackRange { get; set; }
    // range for attack dont required moving to target
    public float AttackRangeBuffer { get; set; }
    public float AttackMissileSpeed { get; set; }
    public float AttackMissileTrajectory { get; set; }

    public float BaseArmor { get; set; }
    public float BaseMagicResistance { get; set; }
    public float BaseStatusResistance { get; set; }
    public float BaseSlowResistance { get; set; }

    public float MaxMana { get; set; }
    public float Mana { get; set; }
    public float ManaRegeneration { get; set; }

    public float BaseMoveSpeed { get; set; }
    public float TurnRate { get; set; }
    public float FacingAngle { get; set; }

    // temporary without order queue
    public Order? CurrentOrder { get; set; }

    public bool CanIssueAttack => this.AttackMode != AttackModes.Unset;
    public bool AttackAvailable { get; set; }

    // temporary simple and lazy implementation!
    public bool IsEnemyOf(Unit whichUnit)
    {
        return this.OwningPlayer != whichUnit.OwningPlayer;
    }

    public void IssueImmediateOrder(ImmediateOrder order)
    {
        this.CurrentOrder = order;
    }

    public void IssuePointOrder(PointOrder order)
    {
        this.CurrentOrder = order;
    }

    public void IssueTargetOrder(TargetOrder order)
    {
        this.CurrentOrder = order;
    }
}
