using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BST
{
    internal class Tree : IEnumerable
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


            //TreeNode treeNode = head;
            //while (treeNode != null)
            //{
            //    if (treeNode.Left?.Data == data)
            //    {
            //        TreeNode tempNextLeft = treeNode.Left.Left;
            //        TreeNode tempNextRight = treeNode.Left.Right;
            //        if (tempNextLeft == null && tempNextRight == null)// 0 子
            //        {
            //            treeNode.Left = null;
            //        }
            //        else if (tempNextLeft == null && tempNextRight != null) // 1 子，左側無子，右側有子
            //        {
            //            treeNode.Left = tempNextRight;
            //        }
            //        else if (tempNextLeft != null && tempNextRight == null) // 1 子，左側有子，右側無子
            //        {
            //            treeNode.Left = tempNextLeft;
            //        }
            //        else // 2 子，找出右側最小值，或左側最大值
            //        {
            //            int newNum = 0;
            //            TreeNode findMin = tempNextRight;
            //            int count = -1;
            //            while (findMin.Left != null)
            //            {
            //                findMin = findMin?.Left;
            //                count++;
            //            }
            //            newNum = findMin.Data;
            //            treeNode.Left.Data = newNum;
            //            TreeNode findMin2 = tempNextRight;
            //            while (count > 0)
            //            {
            //                findMin2 = findMin?.Left;
            //                count--;
            //            }
            //            if (findMin.Right == null)
            //            {
            //                findMin2.Left = null;
            //            }
            //            else
            //            {
            //                findMin2.Left = findMin.Right;
            //            }
            //            //findMin.Left = null;
            //        }
            //        Count--;
            //    }
            //    if (treeNode.Right?.Data == data)
            //    {
            //        TreeNode tempNextLeft = treeNode.Right.Left;
            //        TreeNode tempNextRight = treeNode.Right.Right;
            //        if (tempNextLeft == null && tempNextRight == null)// 0 子
            //        {
            //            treeNode.Right = null;
            //        }
            //        else if (tempNextLeft == null && tempNextRight != null) // 1 子，左側無子，右側有子
            //        {
            //            treeNode.Right = tempNextRight;
            //        }
            //        else if (tempNextLeft != null && tempNextRight == null) // 1 子，左側有子，右側無子
            //        {
            //            treeNode.Right = tempNextLeft;
            //        }
            //        else// 2 子
            //        {
            //            int newNum = 0;
            //            TreeNode findMin = tempNextRight;

            //            int count = 0;
            //            while (findMin.Left != null)
            //            {
            //                findMin = findMin?.Left;
            //                count++;
            //            }
            //            newNum = findMin.Data;
            //            treeNode.Left.Data = newNum;
            //            TreeNode replaceMin = findMin?.Right;
            //            findMin.Left = null;
            //        }
            //        Count--;
            //    }
            //    treeNode = data >= treeNode.Data ? treeNode.Right : treeNode.Left;
            //}
            //if (head.Data.Equals(data))
            //{
            //    int newNum = 0;
            //    TreeNode findMin = head.Right;
            //    while (findMin.Left != null)
            //    {
            //        findMin = findMin?.Left;
            //    }
            //    newNum = findMin.Data;
            //    head.Data = newNum;
            //    TreeNode replaceMin = findMin?.Right;
            //    //head.Right = replaceMin;
            //    Count--;

            //}
            //return null;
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
            //if (node == null)
            //    return;
            //Console.WriteLine(node.Data);

            if (node.Left != null)
            {
                PrintAllTreeNode(node.Left);
            }
            Console.WriteLine(node.Data);
            if (node.Right != null)
            {
                PrintAllTreeNode(node.Right);
            }



        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new BFSEnumerator(this);
        }

        //public IEnumerator GetEnumerator()
        //{
        //    throw new TreeForwardEnumerator(this);
        //}
    }
}
