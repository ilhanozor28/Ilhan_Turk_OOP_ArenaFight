public class Spike : Pickup
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Health -= amount;
    }
}
