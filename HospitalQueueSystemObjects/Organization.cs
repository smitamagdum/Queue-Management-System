using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HospitalQueueSystemObjects
{
    public class Organization
    {
        public int Id { get; set; }
        [Required, MaxLength(100, ErrorMessage = "Maximum 100 chars allowed")]
        public string Name { get; set; }

        public Address Address { get; set; }
        [Required, MaxLength(5, ErrorMessage = "Maximum 5 chars allowed")]
        public string ShortName { get; set; }
        [Required, MaxLength(10, ErrorMessage = "Maximum 10 chars allowed")]
        public string PanOrTan { get; set; }
        public string ImagePath { get; set; }
        public string ImageLogoPath { get; set; }
        [Required]
        //public List<int> IndTypes { get; set; }
        //[Required, MaxLength(50, ErrorMessage = "Maximum 50 chars allowed")]
        public string EmailId { get; set; }
        [Required, MaxLength(10, ErrorMessage = "Maximum 10 chars allowed")]
        //public string IndustryTypeName { get; set; }
        public string Phone { get; set; }
        public int SubscriptionType { get; set; }
        public string GSTNo { get; set; }
        public string ContactPerson { get; set; }
        public string OtherIndustryName { get; set; }
        public string SignatureImage { get; set; }
        public string CINNumber { get; set; }
        public bool CompletedataOrgStatus { get; set; }
        public List<IndustryTypes> lstIndustryDetails { get; set; }

        public int GSTTypeID { get; set; }
        public int subscription_paymentId { get; set; }
        public int StatusId { get; set; }
        public string GSTType { get; set; }
        public string ReferenceId { get; set; }
        public string SrcUrl { get; set; }
        public String FirstName { get; set; }
        public String LastName { get; set; }


    }

    public class updateOrgModel
    {
        public int ID { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public int Pin { get; set; }
        public int City { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string PanOrTan { get; set; }
        public string EmailId { get; set; }
        public string Phone { get; set; }
        public int SubscriptionType { get; set; }
        public string ImagePath { get; set; }
        public string ImageLogoPath { get; set; }
        public string GSTNo { get; set; }
        public string ContactPerson { get; set; }
        public string CINNumber { get; set; }
        public bool CompletedataOrgStatus { get; set; }
        public int GSTTypeID { get; set; }
        public List<int> IndTypeId { get; set; }
        public string OtherIndustryName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }

    }

    public class createOrganisationConfigKeys
    {
        public int ID { get; set; }
        public string Keys { get; set; }
        public string Description { get; set; }
    }
    public class createOrganisationConfigKeysValues
    {
        public int ID { get; set; }
        public int ConfigKey_Id { get; set; }
        public int OrgId { get; set; }
        public string Values { get; set; }
        public string Key { get; set; }
        public string Defaults { get; set; }
    }

    public class GSTTypeDetails
    {
        public int GSTType_ID { get; set; }
        public string GSTType { get; set; }

    }


}

