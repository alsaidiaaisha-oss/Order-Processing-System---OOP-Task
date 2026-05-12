using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project01
{
    public static class GlobalData
    {
        // هذه الكائنات ستكون مشتركة بين كل الفورمات
        public static Customer CurrentCustomer;
        public static Order CurrentOrder = new Order();
    }
}
