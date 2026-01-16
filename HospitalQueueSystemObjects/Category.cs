using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace HospitalQueueSystemObjects
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required]
        public string Categoryname { get; set; }
        [Required]
        public string CategoryDescription { get; set; }
    }
    public class SubCategory
    {
        public int Id { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string SubCategoryDescription { get; set; }
    }

    public class GetCategory
    {
        public int CategoryId { get; set; }
        public string Categoryname { get; set; }
        public int SubCategoryCount { get; set; }
    }
    public class GetSubCategory
    {
        public int CategoryId { get; set; }
        public string Categoryname { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryname { get; set; }
        public int CounterCount { get; set; }
    }
    public class GetSubCategoryByCatID
    {
        public int SubCategoryId { get; set; }
        public string SubCategoryname { get; set; }
    }

}
