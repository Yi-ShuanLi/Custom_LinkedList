using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Custom_LinkedList
{
    internal class JennyList<T> : IEnumerable<T>
    {
        public Node<T> head = null;
        public int Count;
        private int index = -1;


        public object Current => FindNode(index).Data;

        public T this[int index] { get => FindNode(index).Data; set => FindNode(index).Data = value; }

        private Node<T> FindNode(int index)
        {
            Node<T> node = head;
            if (index > Count - 1 || index < 0)
            {
                throw new IndexOutOfRangeException();
            }
            for (int i = 0; i < index; i++)
            {
                node = node.Next;
            }
            return node;
        }
        public JennyList<T2> map<T2>(JennyList<T> datas, Func<T, T2> callback)
        {
            JennyList<T2> list = new JennyList<T2>();
            for (int i = 0; i < Count; i++)
            {
                list.Add(callback(datas[i]));
            }
            return list;
        }
        public JennyList<T> filter<T>(JennyList<T> datas, Func<T, bool> callback)
        {
            JennyList<T> list = new JennyList<T>();
            for (int i = 0; i < Count; i++)
            {
                if (callback(datas[i]))
                {
                    list.Add(datas[i]);
                }
            }
            return list;
        }
        public void Add(T data)
        {
            if (head == null)
            {
                head = new Node<T>(data);
                Count++;
                return;
            }
            Node<T> node = head;
            while (node.Next != null)
            {
                node = node.Next;
            }
            node.Next = new Node<T>(data);
            Count++;
            //else if (head.Next==null)
            //{
            //    head.Next = new Node(data);
            //}
            //else if(head.Next.Next==null)
            //{
            //    head.Next.Next = new Node(data);
            //}
            //else
            //{
            //    head.Next.Next.Next=new Node(data);
            //}
        }
        public void Insert(int index, T data)
        {
            index = index < 0 ? 0 : index;
            index = index > Count ? Count : index;
            Node<T> node = head;
            if (index == 0)
            {
                Node<T> index1 = head;
                head = new Node<T>(data);
                head.Next = index1;
                Count++;
                return;
            }
            Node<T> pervious = FindNode(index - 1);
            Node<T> temp = pervious?.Next;
            Node<T> myNode = new Node<T>(data);
            pervious.Next = myNode;
            myNode.Next = temp;
            Count++;
            #region 隱藏
            //for(int i = 1; i < index; i++)
            //{
            //    node = node.Next;
            //}           
            //if (node.Next == null) 
            //{
            //    node.Next = new Node(data);
            //    return;
            //}            
            //Node behind = node.Next;
            //node.Next = new Node(data);
            //Count++;
            //node.Next.Next= behind;
            #endregion
        }
        public void Remove(T data)
        {
            Node<T> node = head;
            while (node != null)
            {
                //bool? t = null;
                //bool t1 = null;
                var tempNode = node.Next?.Data.Equals(data);
                if (tempNode != null && tempNode.Value)
                {
                    Node<T> later2 = node.Next.Next;
                    node.Next = later2;
                    Count--;
                }
                node = node?.Next;
            }
            if (head.Data.Equals(data))
            {
                Node<T> later2 = head.Next;
                head = later2;
                Count--;
            }
            //for (int i = 0; i < Count - 1; i++)
            //{
            //    if (node.Next.Data == data)
            //    {
            //        break;
            //    }
            //    node = node.Next;
            //    if (i == Count - 2)
            //    {
            //        return;
            //    }
            //}
            //Node later = node.Next.Next;           
            //node.Next = later;
            //Count--;
        }
        public void RemoveAt(int index)
        {
            // IEnumerable IEnumerator ICollection IList
            index = index < 0 ? 0 : index;
            index = index > Count ? Count : index;

            if (index == 0)
            {
                head = head?.Next;
                Count = head != null ? Count - 1 : Count;
                return;
            }
            Node<T> pervious = FindNode(index - 1);
            pervious.Next = pervious.Next?.Next;
            Count--;
            #region 隱藏
            //if (index == 1)
            //{
            //    Node index1 = head.Next.Next;
            //    head.Next = index1;
            //    Count--;
            //    return;
            //}
            //if (index == 2)
            //{
            //    Node index1 = head.Next.Next.Next;
            //    head.Next.Next = index1;
            //    Count--;
            //    return;
            //}
            //for (int i = 0; i <= index; i++)
            //{
            //    if (i < index - 1)
            //    {
            //        behind = behind.Next;
            //    }
            //    later = later.Next;
            //}
            //behind.Next = later;
            //Count--;
            #endregion
        }

        internal void AddRange(JennyList<T> list2)
        {
            #region 龜兔賽跑1
            //this.head = list2.head;
            //Node turtle = this.head;
            //Node rabbit = this.head;

            //while loop :
            //turtle = turtle.next;
            //rabbit = rabbit.next.next;
            //if turtle == rabbit:

            //  detect cyrcle!


            //Node node = this.head;
            //while (node.Next != null)
            //{
            //    node = node.Next;
            //}
            //Node temp = list2.head;
            //node.Next = list2.head;
            //Node turtle = this.head;
            //Node rabbit = this.head;
            //while (node != null)
            //{
            //    if (turtle == rabbit)
            //    {
            //        temp.Next = null;
            //        break;
            //    }
            //    turtle = turtle.Next;
            //    rabbit = rabbit.Next.Next;
            //    node = node.Next;
            //    this.Count++;
            //}
            #endregion
            #region 龜兔賽跑(全部斷開)

            Node<T> node = this.head;
            while (node.Next != null)
            {
                node = node?.Next;
            }
            Node<T> temp = node;
            node.Next = list2.head;
            Node<T> turtle = this.head;
            Node<T> rabbit = this.head;
            while (turtle.Next != null && rabbit.Next.Next != null)
            {
                turtle = turtle?.Next;
                rabbit = rabbit?.Next.Next;
                if (turtle.Data.Equals(rabbit.Data))
                {
                    temp.Next = null;
                    break;
                }
            }
            this.Count += list2.Count;
            #endregion

            #region 記憶體位置 + HashSet
            //HashSet<int> memoryLocationRecord = new HashSet<int>();
            //Node node = this.head;
            //while (node.Next != null)
            //{
            //    memoryLocationRecord.Add(node.GetHashCode());
            //    node = node?.Next;
            //}
            //node.Next = list2.head;
            //while (node.Next != null)
            //{
            //    if (!memoryLocationRecord.Add(node.Next.GetHashCode()))
            //    {
            //        node.Next = null;
            //        break;
            //    }
            //    node = node?.Next;
            //    this.Count++;
            //}
            #endregion
            #region 記憶體位置(全部斷開)
            //HashSet<int> memoryLocationRecord = new HashSet<int>();
            //Node node = this.head;
            //while (node.Next != null)
            //{
            //    memoryLocationRecord.Add(node.GetHashCode());
            //    node = node?.Next;
            //}
            //Node temp= node;
            //node.Next = list2.head;
            //while (node.Next != null)
            //{
            //    if (!memoryLocationRecord.Add(node.Next.GetHashCode()))
            //    {
            //        temp.Next = null;
            //        break;
            //    }
            //    node = node?.Next;
            //    this.Count++;
            //}
            #endregion

        }

        internal void RemoveRange(JennyList<T> list3)
        {
            Node<T> inputNode = list3.head;
            while (inputNode != null)
            {
                this.Remove(inputNode.Data);
                inputNode = inputNode?.Next;
            }
        }

        internal void PrintAllNode()
        {
            Node<T> node = this.head;
            while (node != null)
            {
                Console.WriteLine(node.Data);
                node = node?.Next;
            }
        }


        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return new ReverseEnumerator<T>(this);
        }

        public IEnumerator GetEnumerator()
        {
            return new ReverseEnumerator<T>(this);
        }

    }
}
