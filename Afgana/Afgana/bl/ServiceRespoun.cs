using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceRespoun
    {
        /// <summary>  
        /// הוספת אובייקט חדש מסוג respoun למסד הנתונים.  
        /// </summary>  
        /// <param name="respoun">האובייקט להוספה.</param>  
        /// <returns>מחזיר true אם הפעולה הצליחה.</returns>  
        public static bool Add(respoun respoun)
        {
            Globaly.myDB.respoun.Add(respoun);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// שליפת כל האובייקטים מסוג respoun ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל האובייקטים מסוג respoun.</returns>  
        public static List<respoun> GetRespoun()
        {
            return Globaly.myDB.respoun.ToList();
        }
        /// <summary>  
        /// שמירת שינויים שבוצעו במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// שליפת הקוד הגבוה ביותר מסוג respoun והוספת 1, או החזרת 1 אם אין רשומות.  
        /// </summary>  
        /// <returns>הקוד הבא לשימוש.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.respoun.Count() == 0)
                return 1;
            return Globaly.myDB.respoun.Max(x => x.code) + 1;
        }
    }
}
