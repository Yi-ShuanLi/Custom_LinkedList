using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Custom_LinkedList
{
    internal class Program
    {
        #region 示意圖
        //https://exfast.me/wp-content/uploads/2016/08/c8b3760274815e3c5fee36028b3fe8f0.png
        #endregion
        static void Main(string[] args)
        {
            //List<int> list = new List<int>();
            //list.Add(10)

            JennyList<int> list = new JennyList<int>();
            //Node nodeA = new Node("A");
            //Node nodeB = new Node("B");
            //Node nodeC = new Node("C");
            //Node nodeD = new Node("D");

            //list.head = nodeA;
            //nodeA.Next = nodeB;
            //nodeB.Next = nodeC;
            //nodeC.Next = nodeD;
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Add(6);
            list.Add(7);
            list.Add(8);


            //list.Insert(6,"AA");
            //list.RemoveAt(0);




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

            //for (int i = 0; i < list.Count; i++) {
            //    Console.WriteLine(list[i]);
            //}

            //IEnumerator enumerator = list.GetEnumerator();
            //while (enumerator.MoveNext())
            //{

            //    Console.WriteLine(enumerator.Current);
            //}


            // var res = list.filter(list, x => x % 2 == 0);
            var res = list.map(list, x => x * 3);

            foreach (var data in res)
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
            //ShowScore(list);

            //IEnumerator enumerator = list.GetEnumerator();

            //while (enumerator.MoveNext())
            //{
            //    Console.WriteLine(enumerator.Current);
            //}
            //HashSet<int> list2 = new HashSet<int>();
            //var enumerator = list2.GetEnumerator();
            //Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            //foreach (var data in list)
            //{
            //    Console.WriteLine(data);
            //}
            //多型:對外一致姓、對內條件約束
            //foreach是 while (enumerator.MoveNext())的封裝


        }


        private static void ShowScore<T>(T value) where T : IEnumerable
        {
            if (value is int score)
            {

                if (score >= 90)
                    Console.WriteLine("A");
                else if (score >= 80)
                    Console.WriteLine("B");
                else if (score >= 70)
                    Console.WriteLine("C");
                else
                    Console.WriteLine("D");
            }
            else if (value is string scoreString)
            {

                if (scoreString == "甲")
                    Console.WriteLine("A");
                else if (scoreString == "乙")
                    Console.WriteLine("B");
                else if (scoreString == "丙")
                    Console.WriteLine("C");
                else
                    Console.WriteLine("D");
            }


        }
    }
}
