using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Afgana.bl
{
    internal class ServiceJoinersInDemo
    {
        /// <summary>  
        /// הוספת מצטרף חדש להפגנה.  
        /// </summary>  
        /// <param name="joinersInDemo">האובייקט של המצטרף להפגנה להוספה.</param>  
        /// <returns>מחזיר אמת אם ההוספה הצליחה.</returns>  
        public static bool Add(joinersInDemo joinersInDemo)
        {
            Globaly.myDB.joinersInDemo.Add(joinersInDemo);
            Globaly.myDB.SaveChanges();
            return true;
        }
        /// <summary>  
        /// קבלת רשימת כל המצטרפים להפגנות.  
        /// </summary>  
        /// <returns>רשימה של כל המצטרפים להפגנות.</returns>  
        public static List<joinersInDemo> GetJoinersInDemo()
        {
            return Globaly.myDB.joinersInDemo.ToList();
        }
        /// <summary>  
        /// עדכון שינויים במסד הנתונים.  
        /// </summary>  
        public static void Update()
        {
            Globaly.myDB.SaveChanges();
        }
        /// <summary>  
        /// קבלת קוד חדש למצטרף להפגנה.  
        /// </summary>  
        /// <returns>הקוד החדש למצטרף להפגנה.</returns>  
        public static int GetCode()
        {
            if (Globaly.myDB.joinersInDemo.Count() == 0)
                return 1;
            return Globaly.myDB.joinersInDemo.Max(x => x.code) + 1;
        }
    }
}
