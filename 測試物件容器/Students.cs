using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試物件容器
{
    internal class Students
    {
        private String Name1;
        private String Name2;
        private String Name3;
        private String Name4;
        private String Name5;

        public int Count => 5;
        public String this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return Name1;
                    case 1:
                        return Name2;
                    case 2:
                        return Name3;
                    case 3:
                        return Name4;
                    case 4:
                        return Name5;
                }

                return null;
            }
            set
            {
                switch (index)
                {
                    case 0:
                        Name1 = value;
                        break;
                    case 1:
                        Name2 = value;
                        break;
                    case 2:
                        Name3 = value;
                        break;
                    case 3:
                        Name4 = value;
                        break;
                    case 4:
                        Name5 = value;
                        break;
                }
            }
        }

        private int index = 0;
        public void Add(String name)
        {
            this[index++] = name;
        }

        public IEnumerator GetEnumerator()
        {
            return new ForwardEnumerator(this);
        }
    }
}
