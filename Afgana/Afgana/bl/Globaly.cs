using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class Globaly
    {
        public static RozenbergDBEntities1 myDB;
        static Globaly()
        {
            myDB = new RozenbergDBEntities1();
        }
    }
}
