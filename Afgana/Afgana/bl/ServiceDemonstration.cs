using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceDemonstration
    {
        /// <summary>  
        /// הוספת הפגנה חדשה למסד הנתונים.  
        /// </summary>  
        /// <param name="demonstration">אובייקט ההפגנה להוספה.</param>  
        /// <returns>מחזיר אמת אם ההוספה הצליחה.</returns>  
        public static bool Add(demonstration demonstration)
        {
            Globaly.myDB.demonstration.Add(demonstration);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// שליפת כל ההפגנות ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל ההפגנות.</returns>  
        public static List<demonstration> GetDemonstration()
        {
            return Globaly.myDB.demonstration.ToList();
        }
        /// <summary>  
        /// שמירת שינויים במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// שליפת קוד ההפגנה הבא.  
        /// </summary>  
        /// <returns>הקוד הבא של ההפגנה.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.demonstration.Count() == 0)
                return 1;
            return Globaly.myDB.demonstration.Max(x => x.code) + 1;
        }
        /// <summary>  
        /// שליפת כל ההפגנות הפעילות ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל ההפגנות הפעילות.</returns>  
        public static List<demonstration> GetActiveDemonstration()
        {
            return Globaly.myDB.demonstration.Where(x => x.status == true).ToList();
        }
    }
}

