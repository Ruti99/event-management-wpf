using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceSectorProduct
    {
        /// <summary>  
        /// הוספת אובייקט חדש של sectorProduct למסד הנתונים.  
        /// </summary>  
        /// <param name="sectorProduct">האובייקט של sectorProduct להוספה.</param>  
        /// <returns>מחזיר true אם הפעולה הצליחה.</returns>  
        public static bool Add(sectorProduct sectorProduct)
        {
            Globaly.myDB.sectorProduct.Add(sectorProduct);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// שליפת כל האובייקטים מסוג sectorProduct ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל האובייקטים מסוג sectorProduct.</returns>  
        public static List<sectorProduct> GetSectorProduct()
        {
            return Globaly.myDB.sectorProduct.ToList();
        }
        /// <summary>  
        /// שמירת שינויים שבוצעו במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// קבלת קוד חדש עבור אובייקט חדש של sectorProduct.  
        /// </summary>  
        /// <returns>הקוד החדש (מספר שלם).</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.sectorProduct.Count() == 0)
                return 1;
            return Globaly.myDB.sectorProduct.Max(x => x.code) + 1;
        }
    }
}
