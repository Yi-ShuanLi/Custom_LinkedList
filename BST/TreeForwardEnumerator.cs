using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST
{
    internal class TreeForwardEnumerator : IEnumerator
    {
        private Tree Tree;
        private int index = -1;
        public object Current => Tree[index];

        public TreeForwardEnumerator(Tree tree)
        {
            this.Tree = tree;
        }
        public bool MoveNext()
        {
            index++;
            return index < Tree.Count;
        }

        public void Reset()
        {
            index = -1;
        }
    }
}
