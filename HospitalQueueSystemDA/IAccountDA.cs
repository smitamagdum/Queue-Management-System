using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalQueueSystemObjects;
namespace HospitalQueueSystemDA
{
   public interface IAccountDA
    {
        string CreateUser(Register obj);
        int RegisterAddres(RegisterAddress obj, APISession api);
        AuthUser ValidateLogin(User obj);
        AuthUser ValidateRefreshToken( string refreshToken, DateTime CurrentTime);
        string GetImageExtension(string id);
        string GetImageOrgExtension(string id);
        string GetImageUserExtension(string id);
        UserSub ValidateOrganization(string id);
        UserSub ValidateNewUser(string id);
        void Logout(string Accesstoken, string RefreshToken);
        string ValidatePasswordResetOtp(string otp);
        //string ValidateUserEmailId(string id);
        string ValidateDeleteOrgOtp(string otp, string Token);
        string ValidateCustomerEmailOtp(string otp, int orgId);
    }
}
