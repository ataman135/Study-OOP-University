using System;
using System.Collections.Generic;
using System.Text;
using Study.LabWork1.Features.Task3;

namespace Study.LabWork1.UnitTests.Features.Task3
{
    [TestFixture]
    internal class TreeNodeTests
    {
        [Test]
        public void PrintSubtree_ShouldOutputTreeWithIndent()
        {
            var root = new TreeNode("A");
            var child2 = new TreeNode("B");
            var child3 = new TreeNode("C");
            var grandchild4 = new TreeNode("D");

            root.AddChild(child2);
            root.AddChild(child3);
            child2.AddChild(grandchild4);

            Assert.DoesNotThrow(() =>{root.PrintSubtree();});
        }

        [Test]
        public void AddChild_SelfReference()
        {
            var node = new TreeNode("A");

            var ex = Assert.Throws<InvalidOperationException>(() =>
            {
                node.AddChild(node);
            });

            Assert.That(ex.Message, Does.Contain("Цикл обнаружен"));
        }

        [Test]
        public void AddChild_NormalTree()
        {
            var root = new TreeNode("Root");
            var a = new TreeNode("A");
            var b = new TreeNode("B");
            var c = new TreeNode("C");

            Assert.DoesNotThrow(() =>
            {
                root.AddChild(a);
                root.AddChild(b);
                a.AddChild(c);
            });
        }

        [Test]
        public void AddChild_ShouldMaintainCorrectHierarchy()
        {
            var root = new TreeNode("Root");
            var child1 = new TreeNode("Child1");
            var child2 = new TreeNode("Child2");
            var grandchild = new TreeNode("Grandchild");

            root.AddChild(child1);
            root.AddChild(child2);
            child1.AddChild(grandchild);

            Assert.That(root.Children.Count, Is.EqualTo(2));
            Assert.That(child1.Children.Count, Is.EqualTo(1));
            Assert.That(child2.Children.Count, Is.EqualTo(0));
            Assert.That(root.Children[0], Is.SameAs(child1));
            Assert.That(root.Children[1], Is.SameAs(child2));
            Assert.That(child1.Children[0], Is.SameAs(grandchild));
        }
    }
}
