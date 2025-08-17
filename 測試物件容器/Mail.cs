using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試物件容器
{
    public class Mail : IDisposable
    {
        public string Title { get; set; }
        public byte[] Buffer { get; set; }

        public void Dispose()
        {
            if (Buffer != null)
            {
                ArrayPool<byte>.Shared.Return(Buffer, clearArray: false);
                Buffer = null;
            }
        }
    }
}
