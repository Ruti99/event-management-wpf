using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServicePramition
    {
        /// <summary>  
        /// הוספת פרמישן חדש למסד הנתונים.  
        /// </summary>  
        /// <param name="pramition">אובייקט פרמישן להוספה.</param>  
        /// <returns>מחזיר אמת אם ההוספה הצליחה.</returns>  
        public static bool Add(pramition pramition)
        {
            Globaly.myDB.pramition.Add(pramition);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// שליפת כל הפרמישנים ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל הפרמישנים.</returns>  
        public static List<pramition> GetPramition()
        {
            return Globaly.myDB.pramition.ToList();
        }
        /// <summary>  
        /// שמירת שינויים במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// שליפת קוד חדש לפרמישן הבא.  
        /// </summary>  
        /// <returns>הקוד החדש לפרמישן.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.pramition.Count() == 0)
                return 1;
            return Globaly.myDB.pramition.Max(x => x.code) + 1;
        }
        /// <summary>  
        /// שליפת כל הפרמישנים הפעילים ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל הפרמישנים הפעילים.</returns>  
        public static List<pramition> GetActivePramition()
        {
            return Globaly.myDB.pramition.Where(x => x.status == true).ToList();
        }
    }
}
