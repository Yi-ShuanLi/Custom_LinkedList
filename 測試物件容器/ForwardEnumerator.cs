using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試物件容器
{
    internal class ForwardEnumerator : IEnumerator
    {
        private Students students;
        private int index = -1;
        public object Current => students[index];
        public ForwardEnumerator(Students jennyList)
        {
            this.students = jennyList;
        }
        public bool MoveNext()
        {
            index++;
            return index < students.Count;
        }

        public void Reset()
        {
            index = -1;
        }
    }
}
