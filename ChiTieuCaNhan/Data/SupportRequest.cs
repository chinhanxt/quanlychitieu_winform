using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit;

namespace ChiTieuCaNhan
{
    public class SupportRequest
    {

        public UniqueId Uid { get; set; }
        public string Sender { get; set; }
        public string Subject { get; set; }
        public string Time { get; set; }

        // Ghi đè để hiển thị đẹp hơn trong ListBox
        public override string ToString()
        {
            return $"[{Time}] {Sender}";
        }
    }
}
