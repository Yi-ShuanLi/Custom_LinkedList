using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Custom_LinkedList
{
    internal class Node
    {
        public string Data {  get; set; }   
        public Node Next { get; set; }
        public Node(string data) 
        {
            this.Data = data;
            this.Next = null;
            
        }
    }
}
