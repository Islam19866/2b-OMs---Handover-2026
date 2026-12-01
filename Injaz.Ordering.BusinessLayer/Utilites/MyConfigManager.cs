using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Utilites
{
    public class MyConfigManager
    {
        public static string GetIntegrationURL(string filterName)
        {
            AppSettingsReader reader = new AppSettingsReader();

            string result = (string)reader.GetValue(filterName, typeof(string));
            return result;
        }
    }
}
