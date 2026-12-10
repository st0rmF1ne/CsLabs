using NUnit.Framework;

public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        var Map = map.maploader();
        var savepos = Map.player.Pos;
        var snapshot = Map.Snap();
        Map.MovePlayer(2, 2);
        Map.Restore(snapshot);
        Assert.That(Map.player.Pos, Is.EqualTo(snapshot.player.Pos));
    }
}