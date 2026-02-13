using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WithoutFactoryPattern
{
    public class PaymentService
    {
        public void Notify(string type)
        {
            if (type == "Email")
            {
                var notification = new EmailNotification();
                notification.Send();
            }
            else if (type == "SMS")
            {
                var notification = new SmsNotification();
                notification.Send();
            }
            
        }
    }
              
}
