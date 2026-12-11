using NUnit.Framework;

public class MonitorTests
{
    [Test]
    public void RenderGraph_HasTwentyColumns()
    {
        Assert.That(Monitor.RenderGraph(new double[20]).Length, Is.EqualTo(20));
    }
}
