using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試物件容器
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Students students = new Students();
            //students.Add("Leo");
            //students.Add("Kelly");
            //students.Add("Alice");
            //students.Add("Bob");
            //students.Add("Jelly");


            //foreach (var student in students)
            //{
            //    Console.WriteLine(student);
            //}

            //Console.ReadKey();

            foreach (var mail in GetData())
            {
                using (mail)
                {
                    Console.WriteLine($"Received: {mail.Title}");
                    // 可在這裡處理 mail.Buffer 資料
                }
            }

            Console.ReadKey();


        }
        #region 記憶體寫法優化
        //url=>  https://chatgpt.com/share/6895b549-35a8-8004-ae4a-92e026989652
        //
        #endregion
        static IEnumerable<Mail> GetData()
        {
            int buffer_size = 1024 * 1024 * 4;  // 4MB
            var pool = ArrayPool<byte>.Shared;
            Random _rnd = new Random();

            for (int index = 0; index < 1024; index++)
            {
                byte[] _buffer = pool.Rent(buffer_size); // 租借 4MB
                _rnd.NextBytes(_buffer); // 填資料

                yield return new Mail()
                {
                    Title = $"buffer[{index}], {buffer_size / 1024 / 1024} MB",
                    Buffer = _buffer
                };

                // 若你在外部用完 buffer 後記得要手動還回 pool
                // pool.Return(_buffer, clearArray: true);  // 請由外部控制何時歸還
            }
        }

    }
}
