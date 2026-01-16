using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemDA
{
    public interface ICounterDA
    {
        //--------------------Counter
        int InsertCounter(Counter obj, string tokenId);
        IEnumerable<CategoryItem> GetCounter(int orgId);
        GetCounter GetCounterDetailsById(int id);
        bool DeleteCounter(int obj);
        IEnumerable<GetCounterBySubCatID> GetCounterdetailsbycategoryid(int SubCatid);

        //List<GetObject> GetTokenBySubCatagoryId(int CategoryId, int SubCategoryId, int CounterId);

        TokenStatusResponse AddTokenVisitDetails(TokenStatusRequest obj,string UserId);
    }
}
