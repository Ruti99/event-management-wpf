using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceSector
    {
        /// <summary>
        /// הוספת אובייקט חדש לטבלת הסקטורים ושמירת השינויים בבסיס הנתונים.
        /// </summary>
        /// <param name="sector">אובייקט סקטור להוספה.</param>
        /// <returns>מחזיר אמת אם הפעולה הצליחה.</returns>
        public static bool Add(sector sector)
        {
            Globaly.myDB.sector.Add(sector);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>
        /// שליפת כל הסקטורים מבסיס הנתונים.
        /// </summary>
        /// <returns>רשימה של כל הסקטורים.</returns>
        public static List<sector> GetSector()
        {
            return Globaly.myDB.sector.ToList();
        }
        /// <summary>
        /// שמירת כל השינויים שבוצעו בבסיס הנתונים.
        /// </summary>
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>
        /// שליפת הקוד הגבוה ביותר בטבלת הסקטורים והוספת 1, או החזרת 1 אם הטבלה ריקה.
        /// </summary>
        /// <returns>הקוד הבא לשימוש.</returns>
        public static int GetCode()
        {
            if (Globaly.myDB.sector.Count() == 0)
                return 1;
            return Globaly.myDB.sector.Max(x => x.code) + 1;
        }
    }
}
