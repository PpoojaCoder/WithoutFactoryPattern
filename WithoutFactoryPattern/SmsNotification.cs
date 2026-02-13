using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WithoutFactoryPattern
{
    public class SmsNotification
    {
        public void Send()
        {
            Console.WriteLine("SMS sent");
        }
    }
}
