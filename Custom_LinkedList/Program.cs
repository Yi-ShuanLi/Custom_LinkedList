using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Custom_LinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<int> list = new List<int>();
            //list.Add(10)

            JennyList list = new JennyList();
            //Node nodeA = new Node("A");
            //Node nodeB = new Node("B");
            //Node nodeC = new Node("C");
            //Node nodeD = new Node("D");

            //list.head = nodeA;
            //nodeA.Next = nodeB;
            //nodeB.Next = nodeC;
            //nodeC.Next = nodeD;
            list.Add("A");
            list.Add("B");
            list.Add("C");
            list.Add("D");

            list.Insert(6,"AA");
            list.RemoveAt(0);



            
            //JennyList list2 = new JennyList();

            //Node nodeE = new Node("E");
            //Node nodeF = new Node("F");
            //Node nodeG = new Node("G");
            //Node nodeH = new Node("H");
            

            //list2.head = nodeE;
            //nodeE.Next = nodeF;
            //nodeF.Next = nodeG;
            //nodeG.Next = nodeH;
            //nodeH.Next = nodeC;
            

            //Console.WriteLine(nodeE);


            //list.AddRange(list2);

            for (int i = 0; i < list.Count; i++) {
                Console.WriteLine(list[i]);
            }


            foreach(string data in list)
            {
                Console.WriteLine(data);
            }

            //list.AddRange(list2);
            //list.Remove("E");
            //Console.WriteLine("");
            //JennyList list3 = new JennyList();
            //list3.Add("B");
            //list3.Add("C");

            //list.RemoveRange(list3); // 刪除的時候不用考慮不連續的情況，也就是 同時刪除 A,E情況
            Console.WriteLine("");

        }
    }
}
