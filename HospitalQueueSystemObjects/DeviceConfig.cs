using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{
    public class DeviceConfig
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string recVersionTimer { get; set; }
        public string IOSminVersion { get; set; }
        public string IOSrecVersion { get; set; }
        public string IOSAppStore { get; set; }
        public string AndroidminVersion { get; set; }
        public string AndroidrecVersion { get; set; }
        public string AndroidPlayStore { get; set; }
        public string Aboutus { get; set; }
        public string Faq { get; set; }
        public string ContactUs { get; set; }
        public string globalretry { get; set; }
    }

    public class DeviceConfiguration
    {
        public string Content { get; set; }
        public string recVersionTimer { get; set; }
        public string IOSminVersion { get; set; }
        public string IOSrecVersion { get; set; }
        public string IOSAppStore { get; set; }
        public string AndroidminVersion { get; set; }
        public string AndroidrecVersion { get; set; }
        public string AndroidPlayStore { get; set; }
        public string Aboutus { get; set; }
        public string Faq { get; set; }
        public string ContactUs { get; set; }
        public string globalretry { get; set; }
        public bool ForceLogout { get; set; }
    }
}
