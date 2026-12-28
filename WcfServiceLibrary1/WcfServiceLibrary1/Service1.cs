using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using WcfServiceLibrary1.Model;

namespace WcfServiceLibrary1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class Service1 : IService1
    {
        PoliceDBEntities myDb = new PoliceDBEntities();
        public bool AddDemoToPrem(demoToPrem demoToPrem)
        {
            try
            {
                myDb.demoToPrem.Add(demoToPrem);
                myDb.SaveChanges();
                return true;
            }
            catch 
            { 
                return false;
            }
        }

        public int GetCode()
        {
            if (GetDemoToPrem().Count() == 0)
                return 1;
            return GetDemoToPrem().Max(x => x.code) + 1;
        }

        public List<demoToPrem> GetDemoToPrem()
        {
            return myDb.demoToPrem.ToList();
        }

        public void SetStatus(demoToPrem demoToPrem ,bool b)
        {
            demoToPrem.status = b;
            myDb.SaveChanges();
        }

        public void update(demoToPrem d)
        {
            demoToPrem demoToPrem = myDb.demoToPrem.FirstOrDefault(x=> x.code == d.code);
            demoToPrem.status = d.status;
            myDb.SaveChanges();
            
        }
    }
}
