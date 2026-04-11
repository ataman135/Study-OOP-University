using Study.LabWork1.Features.Task3;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1() => throw new NotImplementedException();

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3()
    {
        TreeNode child1 = new TreeNode("B");
        TreeNode child2 = new TreeNode("C");
        TreeNode child3 = new TreeNode("D");

        TreeNode root = new TreeNode("A", new List<TreeNode>{child1, child2, child3});

        TreeNode grandchild1 = new TreeNode("AA");
        TreeNode grandchild12 = new TreeNode("AB");
        TreeNode grandchild2 = new TreeNode("BB");
        TreeNode grandchild3 = new TreeNode("CC");

        child1.AddChild(grandchild1);
        child1.AddChild(grandchild12);
        child2.AddChild(grandchild2);
        child3.AddChild(grandchild3);

        root.PrintSubtree();
    }
}
