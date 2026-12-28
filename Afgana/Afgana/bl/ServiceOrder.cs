using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    /// <summary>  
    /// מחלקה לניהול פעולות על הזמנות במערכת  
    /// </summary>  
    internal class ServiceOrder
    {
        /// <summary>  
        /// הוספת הזמנה חדשה למאגר הנתונים  
        /// </summary>  
        /// <param name="order">אובייקט הזמנה להוספה</param>  
        /// <returns>מחזיר אמת אם ההוספה הצליחה</returns>  
        public static bool Add(order order)
        {
            Globaly.myDB.order.Add(order);
            Globaly.myDB.SaveChanges();
            return true;
        }

        /// <summary>  
        /// שליפת כל ההזמנות ממאגר הנתונים  
        /// </summary>  
        /// <returns>רשימה של כל ההזמנות</returns>  
        public static List<order> GetOrder()
        {
            return Globaly.myDB.order.ToList();
        }

        /// <summary>  
        /// שמירת שינויים שבוצעו במאגר הנתונים  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }

        /// <summary>  
        /// קבלת קוד הזמנה חדש  
        /// </summary>  
        /// <returns>קוד הזמנה חדש, אם אין הזמנות מחזיר 1</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.order.Count() == 0)
                return 1;
            return Globaly.myDB.order.Max(x => x.code) + 1;
        }
    }
}
