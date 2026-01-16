using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalQueueSystemObjects;

namespace HospitalQueueSystemDA
{
   public interface IAjaxDA
    {
        int InsertDeviceConfig(DeviceConfig obj, string tokenId);
        int InsertIndustry(IndustryTypes obj);
        int AddGSTRate(GSTRate gstRate); 
        IEnumerable<DeviceConfig> GetDeviceConfigDetails();
        IEnumerable<IDName> GetCities(int id);
        IEnumerable<IDName> GetCitiesByDistricts(int id);
        IEnumerable<IDName> GetStates(int id);
        IEnumerable<IDName> GetDistricts(int id);
        IEnumerable<IDName> GetCountries();
        IEnumerable<Country> GetContStatesCities();
        IEnumerable<IDName> GetGSTType();
        IEnumerable<IDName> GetUserTypes();
        IEnumerable<IDName> GetIndustryTypes(string sortOrder, string sortColumn);
        IEnumerable<GSTRate> GetGSTRate();
       
        object IsMailExist(string emailId);
      
        object IsUserExist(string username);
        object IsMobileExist(string number);

        int SubscriptionPayment(SubscriptionPayment subscriptionPayment);
    }
}
