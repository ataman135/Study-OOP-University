using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task3
{
    public class TreeNode
    {
        public string Value;
        public List<TreeNode> Children = new List<TreeNode>();

        public TreeNode(string value, List<TreeNode> children)
        {
            foreach (TreeNode child in children) {
                if (this == child)
                {
                    throw new InvalidOperationException($"Цикл обнаружен! Узел '{Value}' уже существует");
                }
            }
            Value = value;
            Children = children ?? new List<TreeNode>();
        }

        public TreeNode(string value)
        {
            Value = value;
        }

        public void AddChild(TreeNode child)
        {
            if (this == child)
            {
                throw new InvalidOperationException($"Цикл обнаружен! Узел '{Value}' уже существует");
            }
            Children.Add(child);
        }

        public void PrintSubtree(string indent = "")
        {
            Console.WriteLine(indent + Value);

            if (Children.Count > 0)
            {
                string newIndent = indent + "\t";
                foreach (var child in Children)
                {
                    child.PrintSubtree(newIndent);
                }
            }
        }
    }
}
