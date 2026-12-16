using System;
using System.Collections.Generic;
using System.Text;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public class BinaryTreeDS<T>
    {
        public BTNode Root { private set;  get; }

        public BinaryTreeDS(BTNode root = null)
        {
            Root = root;
        }

        public void Insert(T newNodeValue)
        {
            if(Root is null)
            {
                Root = new BTNode(newNodeValue);
                return;
            }

            Queue<BTNode> nodesQueue = new Queue<BTNode>();
            nodesQueue.Enqueue(Root);

            while(nodesQueue.Count > 0)
            {
                var currentNode = nodesQueue.Peek();

                if(currentNode.Left is null)
                {
                    currentNode.Left = new BTNode(newNodeValue);
                    return;
                }
                else if (currentNode.Right is null) 
                {
                    currentNode.Right = new BTNode(newNodeValue);
                    return;
                }

                nodesQueue.Dequeue();

                nodesQueue.Enqueue(currentNode.Left);
                nodesQueue.Enqueue(currentNode.Right);
            }
        }

        /// <summary>
        /// Print level by level
        /// </summary>
        public void PrintBinaryTree()
        {
            if (Root is null)
                return;

            Queue<BTNode> bTNodes = new Queue<BTNode>();
            bTNodes.Enqueue(Root);

            int numOfNodesToBreak = 2;
            StringBuilder bTLevelSpace = new StringBuilder("");

            while (bTNodes.Count > 0)
            {
                if(numOfNodesToBreak == bTNodes.Count)
                {
                    numOfNodesToBreak *= 2;
                    Console.WriteLine(bTLevelSpace + "└───│");
                    bTLevelSpace.Insert(0, "    ");
                }

                var node = bTNodes.Dequeue();

                if (node is null)
                    return;

                Console.WriteLine(bTLevelSpace + "├─" + node.Value);

                bTNodes.Enqueue(node.Left);
                bTNodes.Enqueue(node.Right);
            }
        }

        public void PreOrderTraversal()
        {
            if (Root is null)
                return;

            Stack<BTNode> bTNodes = new Stack<BTNode>();
            bTNodes.Push(Root);

            while (bTNodes.Count > 0)
            {
                var currentNode = bTNodes.Pop();

                Console.Write(currentNode.Value + " ");

                if (currentNode.Right is BTNode)
                    bTNodes.Push(currentNode.Right);

                if(currentNode.Left is BTNode)
                    bTNodes.Push(currentNode.Left);
            }
        }

        public void PostOrderTraversal()
        {
            if (Root is null)
                return;

            Stack<BTNode> bTNodes = new Stack<BTNode>();
            Stack<BTNode> printStack = new Stack<BTNode>();
            bTNodes.Push(Root);

            while (bTNodes.Count > 0)
            {
                var currentNode = bTNodes.Pop();
                printStack.Push(currentNode);

                if (currentNode.Left is BTNode)
                    bTNodes.Push(currentNode.Left);

                if (currentNode.Right is BTNode)
                    bTNodes.Push(currentNode.Right);
            }

            while (printStack.Count > 0)
            {
                var currentNode = printStack.Pop();
                Console.Write(currentNode.Value + " ");
            }
        }

        public void InOrderTraversal()
        {
            if (Root is null)
                return;

            InOrderTraversal(Root);
        }

        public void InOrderTraversal(BTNode node)
        {
            if(node is BTNode)
            {
                InOrderTraversal(node.Left);
                Console.Write(node.Value + " ");
                InOrderTraversal(node.Right);
            }
        }

        public class BTNode
        {
            public T Value { set; get; }
            public BTNode Left { set; get; }
            public BTNode Right { set; get; }

            public BTNode(T value, BTNode left = null, BTNode right = null)
            {
                Value = value;
                Left = left;
                Right = right;
            }
        }
    }
}
