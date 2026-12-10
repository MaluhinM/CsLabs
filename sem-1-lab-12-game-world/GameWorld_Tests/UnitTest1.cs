using GameWorld;

namespace GameWorld_Tests;

[TestFixture]
public class GameWorldTests
{
    [Test]
    public void Player_TakeDamage_ReducesHealthButNotBelowZero()
    {
        var player = new Player(30);
        player.TakeDamage(40);
        Assert.That(player.Health, Is.EqualTo(0));
    }

    [Test]
    public void Player_Heal_IncreasesHealthButNotAboveMax()
    {
        var player = new Player(10);
        player.Heal(50);
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Monster_Interact_DamagesPlayer()
    {
        var player = new Player(30);
        var monster = new Monster(1, 1);
        string result = monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(20));
        Assert.That(result, Does.Contain("10 урона"));
    }

    [Test]
    public void Campfire_Interact_HealsPlayer()
    {
        var player = new Player(10);
        var campfire = new Campfire(1, 1);
        string result = campfire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(15));
    }

    [Test]
    public void Chest_Interact_OpensOnceAndChangesSymbol()
    {
        var player = new Player(30);
        var chest = new Chest(1, 1);

        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
        string result1 = chest.Interact(player);
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(result1, Does.Contain("открыт"));

        string result2 = chest.Interact(player);
        Assert.That(result2, Does.Contain("уже открыт"));
    }

    [Test]
    public void Trap_Interact_TriggersOnce()
    {
        var player = new Player(30);
        var trap = new Trap(1, 1);

        string result1 = trap.Interact(player);
        Assert.That(player.Health, Is.EqualTo(15));
        Assert.That(result1, Does.Contain("сработала"));

        string result2 = trap.Interact(player);
        Assert.That(player.Health, Is.EqualTo(15));
        Assert.That(result2, Does.Contain("уже сработала"));
    }
}