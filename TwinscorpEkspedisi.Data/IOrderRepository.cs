using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IOrderRepository
    {
        List<OrderModels> GetOrderAll();
        List<AttachmentOrderModels> GetAttachmentOrders(Guid OrderId);
        string GetTrackingNo(string month, string typeTrx, string dokType, string date, string year);
        bool InsertOrder(OrderModels order);
        bool InsertOrderHistory(OrderHistoryModels orderHist);
        List<OrderModels> GetUnitSender();
        List<OrderModels> GetUnitReceiver();
        bool UpdateOrder(OrderModels order);
        List<OrderHistoryModels> GetOrderHistoryById(Guid OrderId);
        bool InsertAttachmentOrders(AttachmentOrderModels attach);
        List<OrderHistoryModels> GetOrderHistoryAll();
        bool UpdateOrdersHistory(OrderHistoryModels orderHist);
        List<CityModels> GetAllCity();
        List<TransactionTypeModels> GetTransactionTypeAll();
        List<SenderModels> GetAllSender();
        List<ReceiverModels> GetAllReceiver();
        //List<OrderModels> GetOrderByParameter(Parameter parameter);
    }
}
