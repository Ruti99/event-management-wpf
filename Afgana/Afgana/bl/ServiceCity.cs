using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceCity
    {
        /// <summary>  
        /// מוסיף עיר חדשה למסד הנתונים.  
        /// </summary>  
        /// <param name="city">אובייקט עיר להוספה.</param>  
        /// <returns>מחזיר אמת אם הפעולה הצליחה.</returns>  
        public static bool Add(city city)
        {
            Globaly.myDB.city.Add(city);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// מחזיר רשימה של כל הערים ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימת ערים.</returns>  
        public static List<city> GetCity()
        {
            return Globaly.myDB.city.ToList();
        }
        /// <summary>  
        /// מעדכן שינויים במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// מחזיר את הקוד הבא הזמין לעיר חדשה.  
        /// </summary>  
        /// <returns>קוד העיר הבא.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.city.Count() == 0)
                return 1;
            return Globaly.myDB.city.Max(x => x.code) + 1;
        }
    }
}
