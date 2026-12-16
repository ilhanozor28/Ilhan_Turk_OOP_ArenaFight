public class Potion : Pickup
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Health += amount;
    }
}
