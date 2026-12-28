using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    /// <summary>
    /// מחלקה זו מספקת שירותים לניהול אובייקטים מסוג productInOrder במסד הנתונים.
    /// </summary>
    internal class ServiceProductInOrder
    {
        /// <summary>
        /// מוסיף אובייקט חדש מסוג productInOrder למסד הנתונים.
        /// </summary>
        /// <param name="productInOrder">האובייקט להוספה.</param>
        /// <returns>מחזיר true אם הפעולה הצליחה.</returns>
        public static bool Add(productInOrder productInOrder)
        {
            Globaly.myDB.productInOrder.Add(productInOrder);
            Globaly.myDB.SaveChanges();
            return true;
        }

        /// <summary>
        /// מחזיר רשימה של כל האובייקטים מסוג productInOrder ממסד הנתונים.
        /// </summary>
        /// <returns>רשימה של אובייקטים מסוג productInOrder.</returns>
        public static List<productInOrder> GetProductInOrder()
        {
            return Globaly.myDB.productInOrder.ToList();
        }

        /// <summary>
        /// מעדכן את השינויים שבוצעו במסד הנתונים.
        /// </summary>
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }

        /// <summary>
        /// מחזיר את הקוד הבא הזמין עבור אובייקט חדש מסוג productInOrder.
        /// </summary>
        /// <returns>מספר שלם המייצג את הקוד הבא.</returns>
        public static int GetCode()
        {
            if (Globaly.myDB.productInOrder.Count() == 0)
                return 1;
            return Globaly.myDB.productInOrder.Max(x => x.code) + 1;
        }
    }
}
