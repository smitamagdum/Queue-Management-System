using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HospitalQueueSystemDA
{
    public interface ICategoryDA
    {
        //--------Main Category
        int InsertCategory(Category obj, string tokenId);
        IEnumerable<GetCategory> GetCategory(int orgId);
        GetCategory GetCategoryDetailsById(int id);
        bool DeleteCategory(int obj);

        //---------------Sub Category
        IEnumerable<GetSubCategoryByCatID> GetSubCategoryByCategoryID(int catid);
        int InsertSubCategory(SubCategory obj, string tokenId);
        IEnumerable<GetSubCategory> GetSubCategory(int orgId);
        GetSubCategory GetSubCategoryDetails(int id);
        bool DeleteSubCategory(int obj);
        

    }
}
