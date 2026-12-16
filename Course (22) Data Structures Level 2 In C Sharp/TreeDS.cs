using System;
using System.Collections.Generic;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public class TreeDS<T>
    {
        private TreeNode _rootNode;

        public TreeDS(TreeNode rootNode) 
        {
            if(rootNode is null)
                throw new ArgumentNullException(nameof(rootNode));

            _rootNode = rootNode;
        }

        public void PrintTree(string indent = "")
        {
            PrintTree(_rootNode, indent);
        }

        private void PrintTree(TreeNode node, string indent)
        {
            Console.WriteLine(indent + node.Value);
            foreach(var child in node.Children)
            {
                PrintTree(child, "   " + indent);
            }
        }

        public TreeNode Find(T value)
        {
            return Find(_rootNode, value);
        }

        private TreeNode Find(TreeNode node, T value)
        {
            if(EqualityComparer<T>.Default.Equals(value, node.Value))
                return node;

            foreach(var child in node.Children)
            {
                var searchedNode = Find(child, value);
                
                if(!(searchedNode is null))
                    return searchedNode;
            }

            return null;
        }

        public class TreeNode
        {
            public T Value { get; private set; }
            public List<TreeNode> Children { get; } = new List<TreeNode>();

            private TreeNode(T value)
            {
                Value = value;
            }

            public TreeNode(T value, List<TreeNode> children) : this(value)
            {
                if(children != null)
                    Children.AddRange(children);
            }

            public TreeNode(T value, Action<List<TreeNode>> AddChildren = null) : this(value)
            {
                AddChildren?.Invoke(Children);
            }

            public void AddChild(TreeNode child)
            {
                Children.Add(child);
            }
        }
    }

}
