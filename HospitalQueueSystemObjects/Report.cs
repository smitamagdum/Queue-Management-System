using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace HospitalQueueSystemObjects
{
    public class Report
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class GetCategorySubcategory
    {
        public static int OrgId { get; set; }
        public DateTime DateAndTime { get; set; }
        public string MobileNumber { get; set; }
        public string UserName { get; set; }
        public DateTime CallTime { get; set; }
        public DateTime CompleteTime { get; set; }
        public DateTime ReceiveTime { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int NoOfToken { get; set; }
        public string Token { get; set; }
        public int SrNo { get; set; }
        public string TAT1 { get; set; }
        public string TAT2 { get; set; }
        public string TAT3 { get; set; }
        public string Status { get; set; }
        public string UserTypeName { get; set; }
        public string UserTypeId { get; set; }
        public int SubCategoryId { get; set; }
        public int CategoryId { get; set; }
        public string UserId { get; set; }

        public string Remarks { get; set; }
    }

    public class CategorySubcategoryReport
    {
        public int SubCategoryId;


        public string From { get; set; }
        public string To { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int NoOfToken { get; set; }
        public int CategoryId { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int AutoClosed { get; set; }
    }
    public class CategorySubcategoryReportdetail
    {
        public int SubCategoryId;
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int NoOfToken { get; set; }
        public  DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int AutoClosed { get; set; }
    }
    public class UserWiseReport
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int NoOfToken { get; set; }
        public int SubCategoryId { get; set; }
        public int CategoryId { get; set; }
       
    }
    public class ReportUserbyDetail
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public DateTime? Date { get; set; }  
        public int SequenceNo { get; set; }
       
        public int Numbers { get; set; }
      
    }
}
