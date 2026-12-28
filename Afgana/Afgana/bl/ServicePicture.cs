using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    /// <summary>
    /// מחלקה זו מספקת פעולות לניהול אובייקטים מסוג picture במסד הנתונים.
    /// </summary>
    internal class ServiceuPicture
    {
        /// <summary>
        /// מוסיף אובייקט חדש מסוג picture למסד הנתונים.
        /// </summary>
        /// <param name="picture">האובייקט להוספה.</param>
        /// <returns>מחזיר true אם הפעולה הצליחה.</returns>
        public static bool Add(picture picture)
        {
            Globaly.myDB.picture.Add(picture);
            Globaly.myDB.SaveChanges();
            return true;
        }

        /// <summary>
        /// מחזיר רשימה של כל האובייקטים מסוג picture ממסד הנתונים.
        /// </summary>
        /// <returns>רשימה של אובייקטים מסוג picture.</returns>
        public static List<picture> GetPictre()
        {
            return Globaly.myDB.picture.ToList();
        }

        /// <summary>
        /// מעדכן את השינויים שבוצעו במסד הנתונים.
        /// </summary>
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }

        /// <summary>
        /// מחזיר את הקוד הגבוה ביותר הקיים במסד הנתונים ומוסיף לו 1.
        /// אם אין רשומות, מחזיר 1.
        /// </summary>
        /// <returns>הקוד הבא לשימוש.</returns>
        public static int GetCode()
        {
            if (Globaly.myDB.picture.Count() == 0)
                return 1;
            return Globaly.myDB.picture.Max(x => x.code) + 1;
        }
    }
}
