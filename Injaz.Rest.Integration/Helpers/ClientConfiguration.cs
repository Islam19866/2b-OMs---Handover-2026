using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Rest.Integration
{
    public partial class ClientConfiguration
    {

        public static ClientConfiguration Default
        {
            get { return ClientConfiguration.OneBox; }
        }

        public static ClientConfiguration OneBox = new ClientConfiguration()
        {


            
            UriString = GetIntegrationUrl(),
            // UriString = System.Configuration. ["IntegrationUrl"];
            UserName = "",
            // Insert the correct password here for the actual test.
            Password = "",

            // You need this only if you logon via service principal using a client secret. See: https://docs.microsoft.com/en-us/dynamics365/unified-operations/dev-itpro/data-entities/services-home-page to get more data on how to populate those fields.
            // You can find that under AAD in the azure portal
            ActiveDirectoryResource = GetIntegrationUrl(), // Don't have a trailing "/". Note: Some of the sample code handles that issue.
          
            // Change TLS version of HTTP request from the client here
            // Ex: TLSVersion = "1.2"
            // Leave it empty if want to use the default version
            TLSVersion = "1.2",
            Company = "ETSL"
        };
        public string Company { get; set; }
        public string TLSVersion { get; set; }
        public string UriString { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ActiveDirectoryResource { get; set; }
        public String ActiveDirectoryTenant { get; set; }
        public String ActiveDirectoryClientAppId { get; set; }
        public string ActiveDirectoryClientAppSecret { get; set; }

        public static string GetIntegrationUrl()
        {
            AppSettingsReader reader = new AppSettingsReader();

            string IntegrationUrl = (string)reader.GetValue("IntegrationUrl", typeof(string));
            return IntegrationUrl;
        }
    }


}
