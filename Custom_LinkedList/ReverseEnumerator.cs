using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Custom_LinkedList
{
    internal class ReverseEnumerator<T> : IEnumerator<T>
    {
        private JennyList<T> jennyList;
        private int index;
        public object Current => jennyList[index];

        T IEnumerator<T>.Current => jennyList[index];

        public ReverseEnumerator(JennyList<T> jennyList)
        {
            this.jennyList = jennyList;
            this.index = jennyList.Count;
        }
        public bool MoveNext()
        {
            index--;
            return index > -1;
        }
        public void Reset()
        {
            index = jennyList.Count;
        }

        public void Dispose()
        {

        }
    }
}
