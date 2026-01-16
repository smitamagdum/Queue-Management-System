using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HospitalQueueSystemDA
{
    public interface IReportDA
    {
        IEnumerable<GetCategorySubcategory> getCategoryAndSubCategoryByDate(DateTime From, DateTime To, int OrgId, int PageNumber, int PageSize);
        List<UserWiseReport> getReportByUser(string UserId, string UserName, string Category, string SubCategory, int Numbers = 0);
        IEnumerable<CategorySubcategoryReport> getCategoryAndSubCategory(int? categoryId, int? subCategoryId, int PageNumber=1, int PageSize=10);
        IEnumerable<CategorySubcategoryReportdetail> getCategoryAndSubCategoryDetail(int? categoryId, int? subCategoryId, int PageNumber = 1, int PageSize = 10);

        List<ReportUserbyDetail> getReportUserbyDetail(string UserId, string UserName, string Category, string SubCategory, DateTime? StartDate, DateTime? EndDate, int? Numbers);
  }
}