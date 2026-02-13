using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WithoutFactoryPattern
{
    public class EmailNotification
    {
        public void Send()
        {
            Console.WriteLine("Email sent");
        }
    }
}
