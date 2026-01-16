using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{
    
   class Enums
    {
    }

    public enum UserTypes
    {
        All = 0,
        SuperAdmin = 1,
        Admin = 2,
        Employee = 3,
        Retailer = 4,
        smaketUser = 5,

    }
    public enum DocumentTypes
    {
        PANCard = 1,
        Aadhar = 2,
        SocialSecuritycard = 3,
        Passport = 4,
        DriverlicenseIDcard = 5,
        Others = 6,
    }
    public enum Protocol
    { email, application, sms }
    public enum PlatformApplicationArn
    {
           Android_Mobile,
        WebApp
    }
    public enum PaymentMethod
    {
        Cash = 1,
        Cheque = 2,
        Online=3,
        Adjustment= 4,
        Card=5,
        CreditNote=6,
        Upi = 7,
        Neft = 8
    }
    public enum OnlineCardType
    {
        CreditCard =1,
        DebitCard = 2,
        UpiTransaction=3
    }
    public enum InvoiceType
    {
        GST = 1,
        NON_GST = 2,
        NON_TAXABLE = 3
    }

    public enum PlanType
    {
        yearly = 1,
        Quaternar = 2,
        monthly = 3

    }
    public enum SubscriptionPlanBaseAmount
    {
        Basic = 99,
        Premium=199,
        Gold  = 429,
        BasicOneMonth =149,
        BasicQuaternary=389,
        PremiumOneMonth = 289,
        PremiumQuaternary = 749,
        GoldOneMonth = 649,
        GoldQuaternary = 1799



    }
    public enum SubscriptionType
    {
        Basic = 0,
        Premium=1,
        Gold = 2
    }
}
