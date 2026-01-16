using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalQueueSystemObjects;


namespace HospitalQueueSystemDA
{
   public interface IDemoDA
    {
        int InsertDemo(Demo obj);
        bool UpdateDemo(Demo obj);
        bool DeleteDemo(int id);
        IEnumerable<Demo> GetDemodetails();
        IEnumerable<Demo> GetDemodetailsbyname(string name);
        Demo GetDemobyid(int id);
        int InsertContactMessage(ContactUs obj);
    }
}
