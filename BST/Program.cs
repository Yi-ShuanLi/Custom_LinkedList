using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tree tree = new Tree();
            tree.Add(40);
            tree.Add(20);
            tree.Add(60);
            tree.Add(10);
            tree.Add(30);
            tree.Add(50);
            tree.Add(70);
            tree.Add(9);
            tree.Add(11);
            tree.Add(28);
            tree.Add(31);
            tree.Add(45);
            tree.Add(55);
            tree.Add(65);
            tree.Add(75);
            tree.Add(29);
            //tree.Remove(20);
            //tree.WalkAllTreeNode();
            //Console.WriteLine($"index3是:{tree[15]}");
            foreach (var item in tree)
            {
                Console.WriteLine(item);
            }
        }
    }
}
