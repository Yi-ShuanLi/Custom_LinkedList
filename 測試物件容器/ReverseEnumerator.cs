using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試物件容器
{
    internal class ReverseEnumerator : IEnumerator
    {
        private Students list;
        private int index;

        public object Current => list[index];

        public ReverseEnumerator(Students list)
        {
            this.list = list;
            this.index = list.Count;
        }
        public bool MoveNext()
        {
            index--;
            return index > -1;
        }

        public void Reset()
        {
            index = list.Count;
        }
    }
}
