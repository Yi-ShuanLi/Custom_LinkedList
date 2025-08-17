using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST
{
    internal class TreeReverseEnumerator : IEnumerator
    {
        private Tree Tree;
        private int index = -1;
        public object Current => Tree[index];
        public TreeReverseEnumerator(Tree tree)
        {
            this.Tree = tree;
            this.index = tree.Count;
        }

        public bool MoveNext()
        {
            index--;
            return index > -1;
        }

        public void Reset()
        {
            index = Tree.Count;
        }
    }
}
