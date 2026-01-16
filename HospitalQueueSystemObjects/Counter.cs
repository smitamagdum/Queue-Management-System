using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HospitalQueueSystemObjects
{
    public class Counter
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int SubCategoryId { get; set; }
        [Required]

        public string SubCategoryDescription { get; set; }
    }
    public class GetCounter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
    }
    public class CounterItem
    {
        public int CounterId { get; set; }
        public string CounterName { get; set; }
    }

    public class SubCategoryItem
    {
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public List<CounterItem> Counters { get; set; } = new List<CounterItem>();
    }

    public class CategoryItem
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<SubCategoryItem> SubCategories { get; set; } = new List<SubCategoryItem>();
    }

    public class GetCounterBySubCatID
    {
        public int CounterId { get; set; }
        public string CounterName { get; set; }
    }
    public class TokenStatusResponse
    {    
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int CounterId { get; set; }
        public string Token { get; set; }
        public int StatusId { get; set; }
    }
    public class TokenStatusRequest
    {
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int CounterId { get; set; }
        public string Token { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
    }
}
