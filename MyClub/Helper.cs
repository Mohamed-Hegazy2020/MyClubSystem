using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClub
{
    public static class Helper
    {
      
       public static string GetDescription(Enum value)
       {
           var field = value.GetType().GetField(value.ToString());
           var attribute = field.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault() as DescriptionAttribute;
           return attribute != null? attribute.Description: value.ToString();
       }

        public enum TablesTypes
        {
            [Description("ترابيزه بلياردو")]
            BilliardTable=0,
            [Description("ترابيزه بينج")]
            PingPongTable
        }
    }
}
