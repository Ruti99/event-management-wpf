using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceProduct
    {
        /// <summary>  
        /// הוספת מוצר חדש למסד הנתונים.  
        /// </summary>  
        /// <param name="product">אובייקט המוצר להוספה.</param>  
        /// <returns>מחזיר אמת אם ההוספה הצליחה.</returns>  
        public static bool Add(product product)
        {
            Globaly.myDB.product.Add(product);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// קבלת רשימת כל המוצרים ממסד הנתונים.  
        /// </summary>  
        /// <returns>רשימה של כל המוצרים.</returns>  
        public static List<product> GetProduct()
        {
            return Globaly.myDB.product.ToList();
        }
        /// <summary>  
        /// שמירת שינויים שבוצעו במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// קבלת קוד מוצר חדש על פי הקוד הגבוה ביותר הקיים במסד הנתונים.  
        /// </summary>  
        /// <returns>קוד המוצר החדש.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.product.Count() == 0)
                return 1;
            return Globaly.myDB.product.Max(x => x.code) + 1;
        }
    }
}
