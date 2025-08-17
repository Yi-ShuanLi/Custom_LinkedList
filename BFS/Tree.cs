using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BFS
{
    internal class Tree
    {
        public TreeNode head;
        public int Count { get; set; }
        public int this[int index] { get => FindTreeNode(index).Data; }

        private int indexForSearch;
        private TreeNode temp;
        public TreeNode FindTreeNode(int index)
        {
            indexForSearch = index;
            TreeNode treeNode = head;
            if (index > Count - 1 || index < 0)
            {
                throw new IndexOutOfRangeException();
            }
            ReturnTreeNodeByIndexForSearch(treeNode);
            return temp;
        }
        public void ReturnTreeNodeByIndexForSearch(TreeNode node)
        {
            if (node.Left != null)
            {
                ReturnTreeNodeByIndexForSearch(node.Left);
            }
            //Console.WriteLine(node.Data);
            indexForSearch--;
            if (indexForSearch == -1)
            {
                temp = node;
                return;
            }
            if (node.Right != null)
            {
                ReturnTreeNodeByIndexForSearch(node.Right);
            }

        }
        public void Add(int data)
        {
            head = AddRecursive(head, data);
            Count++;
        }

        private TreeNode AddRecursive(TreeNode node, int data)
        {
            if (node == null)
                return new TreeNode(data);

            if (data < node.Data)
            {
                node.Left = AddRecursive(node.Left, data);
            }
            else
            {
                node.Right = AddRecursive(node.Right, data);
            }
            return node;
        }
        public void Remove(int data)
        {
            head = RemoveRecursive(head, data);
            Count--;
        }

        private TreeNode RemoveRecursive(TreeNode node, int data)
        {
            if (node == null)
                return node;
            //節點搜索
            if (data < node.Data)
            {
                node.Left = RemoveRecursive(node.Left, data);
            }
            else if (data > node.Data)
            {
                node.Right = RemoveRecursive(node.Right, data);
            }
            else
            {
                // 1. 節點下沒有子節點
                if (node.Left == null && node.Right == null)
                    return null;

                // 2. 左/右任一子結點
                if (node.Left == null)
                    return node.Right;
                else if (node.Right == null)
                    return node.Left;

                // 3. 都有子結點的情況
                TreeNode minNode = FindTheRightSideMinItem(node.Right);
                node.Data = minNode.Data;
                node.Right = RemoveRecursive(node.Right, minNode.Data);
            }

            return node;
        }
        private TreeNode FindTheRightSideMinItem(TreeNode node)
        {
            if (node.Left != null)
            {
                node = FindTheRightSideMinItem(node.Left);
            }
            return node;
        }

        public void WalkAllTreeNode()
        {
            PrintAllTreeNode(head);

        }
        public void PrintAllTreeNode(TreeNode node)
        {
            TreeNode treeNode = node;
            Queue<TreeNode> tempQueue = new Queue<TreeNode>();
            tempQueue.Enqueue(treeNode);
            while (tempQueue.Count > 0)
            {
                TreeNode currentTreNode = tempQueue.Dequeue();
                Console.WriteLine(currentTreNode.Data);
                if (currentTreNode.Left != null)
                {
                    tempQueue.Enqueue((TreeNode)currentTreNode.Left);
                }
                if (currentTreNode.Right != null)
                {
                    tempQueue.Enqueue(((TreeNode)currentTreNode.Right));
                }
            }


        }



    }
}
