using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Custom_LinkedList
{
    internal class ForwardEnumerator<T> : IEnumerator
    {
        private JennyList<T> jennyList;
        private int index = -1;
        public object Current => jennyList[index];
        public ForwardEnumerator(JennyList<T> jennyList)
        {
            this.jennyList = jennyList;
        }
        public bool MoveNext()
        {
            index++;
            return index < jennyList.Count;
        }
        public void Reset()
        {
            index = -1;
        }
    }
}
