using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    /// <summary>  
    /// מחלקה זו מספקת שירותים לניהול לקוחות במערכת.  
    /// </summary>  
    internal class ServiceCastumer
    {
        /// <summary>  
        /// מוסיף לקוח חדש למסד הנתונים.  
        /// </summary>  
        /// <param name="castumer">אובייקט הלקוח להוספה.</param>  
        /// <returns>מחזיר true אם ההוספה הצליחה.</returns>  
        public static bool Add(castumer castumer)
        {
            Globaly.myDB.castumer.Add(castumer);
            Globaly.myDB.SaveChanges();
            return true;
        }

        /// <summary>  
        /// מחזיר רשימה של כל הלקוחות במערכת.  
        /// </summary>  
        /// <returns>רשימת כל הלקוחות.</returns>  
        public static List<castumer> GetCastumer()
        {
            return Globaly.myDB.castumer.ToList();
        }

        /// <summary>  
        /// מעדכן שינויים במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }

        /// <summary>  
        /// מחפש לקוח לפי מזהה ייחודי.  
        /// </summary>  
        /// <param name="id">מזהה הלקוח לחיפוש.</param>  
        /// <returns>אובייקט הלקוח אם נמצא, אחרת null.</returns>  
        public static castumer FindCastumer(string id)
        {
            return GetCastumer().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>  
        /// מחזיר רשימה של לקוחות פעילים בלבד.  
        /// </summary>  
        /// <returns>רשימת לקוחות פעילים.</returns>  
        public static List<castumer> GetActiveCastumer()
        {
            return Globaly.myDB.castumer.Where(x => x.status == true).ToList();
        }
    }
}
