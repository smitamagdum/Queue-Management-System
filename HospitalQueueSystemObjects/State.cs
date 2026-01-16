using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<District> Districts { get; set; }
       
    }

    public class District
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<IDName> Cities { get; set; }
    }
    public class IDName
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Offline_Id { get; set; }
        public string StateCode { get; set; }
    }

    public class Reportdate
    {
       
        public string Period { get; set; }
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }
    }


    public class AllOrder
    {
        public string OrderId { get; set; }
        public DateTime Orderdate { get; set; }
        
       
    }
    public class OrderDetails
    {
        public string ProductId { get; set; }
        public int Orderqty { get; set; }
        public int Receiveqty { get; set; }
    }


    public class IDNameString
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class GSTRate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Percent_Rate { get; set; }
    }
    public class IsBillOfSupply
    {
        public int Id { get; set; }
        public string billtypeName { get; set; }
    }

}
