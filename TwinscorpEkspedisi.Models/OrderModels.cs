using System;
using System.Collections.Generic;

namespace TwinscorpEkspedisi.Models
{
    public class OrderModels
    {
        public string OrderDates { get; set; }
        public Guid OrderId { get; set; }
        public string TrackingNo { get; set; }
        public string TransactionType { get; set; }
        public Guid CategoryId { get; set; }
        public Guid SubCategoryId { get; set; }
        public string Sender { get; set; }
        public string Courier { get; set; }
        public Guid CourierId { get; set; }
        public string Receiver { get; set; }
        public string AdminMailingRoom { get; set; }
        public string ItemName { get; set; }
        public string Remarks { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime StatusDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedDateString { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public string CreatedName { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDesc { get; set; }
        public string SubCategoryName { get; set; }
        public string SubCategoryDesc { get; set; }
        public string EmailSender { get; set; }
        public string UnitSender { get; set; }
        public string DepartmentSender { get; set; }
        public string AddressSender { get; set; }
        public string HPSender { get; set; }
        public string EmailReceiver { get; set; }
        public string UnitReceiver { get; set; }
        public string DepartmentReceiver { get; set; }
        public string AddressReceiver { get; set; }
        public string HPReceiver { get; set; }
        public string TelephoneCourier { get; set; }
        public string CityReceiver { get; set; }
        public List<AttachmentOrderModels> AttachmentOrderList { get; set; }
        public string Type_Code { get; set; }
        public string Value { get; set; }
        public List<OrderHistoryModels> OrderHistoryList { get; set; }
    }

   
}
