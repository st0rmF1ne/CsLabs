using NUnit.Framework;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;

[TestFixture]
public class ProgramTests
{
    private static string[] Run(params string[] lines)
    {
        File.WriteAllLines("tree.txt", lines);

        var output = new StringWriter();
        Console.SetOut(output);
        Console.SetIn(TextReader.Null);

        Assembly.Load("sem-1-lab-07-directory-tree") 
            .GetType("Program")!
            .GetMethod("Main", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, null);

        return output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }

    [Test]
    public void OnlyRoot()
    {
        Assert.That(Run("Root"), Is.EqualTo(new[] { "Root" }));
    }

    [Test]
    public void OneChild()
    {
        Assert.That(Run("Root", "BEGIN A", "END"),
            Is.EqualTo(new[] { "Root", "├─A" }));
    }

    [Test]
    public void TwoChildren()
    {
        Assert.That(Run("Root", "BEGIN A", "END", "BEGIN B", "END"),
            Is.EqualTo(new[] { "Root", "├─A", "├─B" }));
    }

    [Test]
    public void NestedChild()
    {
        Assert.That(Run("Root", "BEGIN A", "BEGIN B", "END", "END"),
            Is.EqualTo(new[] { "Root", "├─A", "│ ├─B" }));
    }
}