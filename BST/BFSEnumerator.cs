using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST
{
    internal class BFSEnumerator : IEnumerator
    {
        Queue<TreeNode> queue = new Queue<TreeNode>();
        public BFSEnumerator(Tree tree)
        {
            queue.Enqueue(tree.head);
        }

        public object Current
        {
            get
            {
                TreeNode currentTreNode = queue.Dequeue();
                int data = currentTreNode.Data;

                if (currentTreNode.Left != null)
                {
                    queue.Enqueue(currentTreNode.Left);
                }
                if (currentTreNode.Right != null)
                {
                    queue.Enqueue(currentTreNode.Right);
                }
                return data;
            }
        }

        public bool MoveNext()
        {
            return queue.Count > 0;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
