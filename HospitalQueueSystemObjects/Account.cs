using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{

    public class NewUser
    {
        public string NewUserId { get; set; }
        public List<UserInfo> ExistUsers { get; set; }
        public int CompState { get; set; }
    }
    public class UserInfo
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public int UserType { get; set; }
        public Address Address { get; set; }
        public string EmailId { get; set; }
        public string Mobile { get; set; }
        public int OrgId { get; set; }
        public string GovtIdType { get; set; }
        public int IsMobileVerified { get; set; }
        public int IsEmailVerified { get; set; }
        public int IsGovtIdVerified { get; set; }
        //public int GovtIdTypeId { get; set; }
        public int UserStatus { get; set; }
    }
    public class UserSub
    {
        public string UserId { get; set; }
        public int OrgId { get; set; }
        public int CompletionState { get; set; }
    }
    public class UserData
    {
        public string UserId { get; set; }
        [Required]
        public string FirstName { get; set; }      
        public string LastName { get; set; }
        [Required]
        public int UserType { get; set; }
        public string EmailId { get; set; }
        [Required]
        public string Mobile { get; set; }
        [Required]
        public int OrgId { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        public string EmployeeID { get; set; }


    }
    public class UserDetail
    {
        public string UserId { get; set; }
        [Required]
        public int SecurtyQuestionId { get; set; }
        [Required]
        public string SecurtyAnswer { get; set; }
        [Required]
        public int GovtIdTypeId { get; set; }
        [Required]
        public string GovtId { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
    public class Register
    {
        public string Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Password { get; set; }
        public string EmailId { get; set; }
        [Required]
        public string Mobile { get; set; }
        [Required]
        public int UserType { get; set; }
    }
    public class RegisterAddress
    {
        public string UserId { get; set; }

        public Address Address { get; set; }
        [Required]
        public int SecurtyQuestionId { get; set; }
        [Required]
        public string SecurtyAnswer { get; set; }
        [Required]
        public int GovtIdTypeId { get; set; }
        [Required]
        public string GovtId { get; set; }

    }
    public class User
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public string NewPassword { get; set; }
        public string PwdSalt { get; set; }
        public string PwdHash { get; set; }
    }
    public class Login
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class AuthUser
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int UserType { get; set; }
        public int IsTermCondition { get; set; }
        public int IsUpdateOrg { get; set; }
        public DateTime? ExpiryTime { get; set; }
        public int CompState { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime AccessTokenExpire { get; set; }
        public DateTime RefreshtokenExpire { get; set; }
        public string StatusId { get; set; }

    }
    public class APISession
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public int OrgId { get; set; }
        public UserTypes UserType { get; set; }
    }
   
    public class GetUserData
    {

        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public int UserType { get; set; }
        public Address Address { get; set; }
        public string EmailId { get; set; }
        public string Mobile { get; set; }
        public int OrgId { get; set; }
        public string GovtIdType { get; set; }
        public string GovtIdDetails { get; set; }
        public string Type { get; set; }
        public string GSTNo { get; set; }
        public string CompanyName { get; set; }
        public decimal OpeningBalance { get; set; }
        public int IsMobileVerified { get; set; }
        public int IsEmailVerified { get; set; }
        public int IsGovtIdVerified { get; set; }
        public bool IsActive { get; set; }
        //public int GovtIdTypeId { get; set; }
        public int UserStatus { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal Balance_Available { get; set; }
        public decimal Balance_Used { get; set; }
        public decimal Additional_CreditLimit { get; set; }
        public int totalRowCount { get; set; }
        public int GSTTypeID { get; set; }
        public string GSTType { get; set; }
        public string Offline_Id { get; set; }
    }
   
    public class ForgetPassword
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Token { get; set; }
        public string EmailId { get; set; }
        public string Question { get; set; }

    }
    public class UserDetails
    {
        //public string Username { get; set; }
        public string Firstname { get; set; }
        public string Middlename { get; set; }
        public string Lastname { get; set; }
        public string EmailId { get; set; }
        public string Mobile { get; set; }
        public Address Address { get; set; }
        //public DateTime DOB { get; set; }
        public int UserTypeId { get; set; }
        //public string SecurityAnswer { get; set; }
        //public int SecurityId { get; set; }

    }
  
    public class SubscriptionPayment
    {
        public int Id { get; set; }
        public string OrderId { get; set; }
        public string OrderStatus { get; set; }

        public String PaymentMethod { get; set; }
        public Int64 TransactionId { get; set; }
        public decimal? TransactionAmount { get; set; }
        public String TransactionStatus { get; set; }
        public string Transaction_Message { get; set; }
        public  int Subscription_Type { get; set; }
        public string Organization_Name { get; set; }
        public int ExpiryTime { get; set; }
        public DateTime? ExpirySubscription { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? ActivationTime { get; set; }
        public string CustomerName { get; set; }
        public string CustomerMobileNo { get; set; }
        public String CustomerEmail { get; set; }
        public bool FreeTrial { get; set; }
        public int OrgId { get; set; }
        public decimal? SubscriptionAmountLeft { get; set; }
        public decimal? Subscription_BasePlane { get; set; }
        public decimal? SubscriptionBasePrice { get; set; }
        public int activationdays { get; set; }
        public int planType { get; set; }
        public String PlanDetails { get; set; }
        public Int32 PromocodeId { get; set; }

    }
    public class GenerateAppIdandSecurityCode
    {
        public string Appid { get; set; }
        public string Security { get; set; }
    }

    //---------------User Previlege
    public class UserCategory
    {
        public int UserCategoryId { get; set; }   // PK
        public string UserId { get; set; }           // FK
        public int CategoryId { get; set; }       // FK
    }

    public class UserCategoryRequest
    {
        public string UserId { get; set; }
        public List<CategoryRequest> Categories { get; set; }
    }

    public class CategoryRequest
    {
        public int CategoryId { get; set; }
        public List<SubCategoryRequest> SubCategories { get; set; }
    }

    public class SubCategoryRequest
    {
        public int SubCategoryId { get; set; }
        public List<CounterRequest> Counters { get; set; }
    }

    public class CounterRequest
    {
        public int CounterId { get; set; }
    }


    //---------------User Privilege get
    public class UserCategoryResponse
    {
        public string UserId { get; set; }
        public string UserType { get; set; }
        public string Name { get; set; }
        public string EmployeeID { get; set; }
        public int UId { get; set; }
        public bool IsActive { get; set; }

        public List<UserCategoryModel> Categories { get; set; }
    }

    public class UserCategoryModel
    {
        public int Id { get; set; }
        
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }

        public List<UserSubCategoryModel> SubCategories { get; set; }
    }

    public class UserSubCategoryModel
    {
        public int Id { get; set; }
        public string SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }

        public List<UserCounterModel> Counters { get; set; }
    }

    public class UserCounterModel
    {
        public int Id { get; set; }
        public string CounterId { get; set; }
        public string CounterName { get; set; }
    }

    //----------Access Token and Refresh Token Expiry time Configurable
    public class TokenRequestModel
    {
        public string UserId { get; set; }

        public int? AccessTokenDays { get; set; }
        public int? AccessTokenHours { get; set; }
        public int? AccessTokenMinutes { get; set; }

        public int? RefreshTokenDays { get; set; }
        public int? RefreshTokenHours { get; set; }
        public int? RefreshTokenMinutes { get; set; }
    }

    //------------Token Prefix configuration by category Id and subcategory
    public class NumberSeriesModel
    {
        public int Id { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public string Prefix { get; set; }
        public string InitializeNo { get; set; }  // "01", "001"
        public string CurrentNo { get; set; }     // "01", "001"
        public int ResetTypeId { get; set; }
        public DateTime? LastResetDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
    public class TokenPrefixSeriesDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public string Prefix { get; set; }
        public string InitializeNo { get; set; }
        public string CurrentNo { get; set; }
        public int ResetTypeId { get; set; }
        public DateTime LastResetDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }


}
