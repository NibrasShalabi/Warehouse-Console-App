using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Domain.Models;

namespace WarehouseApp1.Application.Services
{
    // منع التوريث الغير مرغوب به منع اي عميلة توسع او انشاء 
    public sealed class InvoiceService
    {

        public string GenerateInvoice(Order order)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== Invoice ==========");
            sb.AppendLine($"Order ID : {order.Id}");
            sb.AppendLine($"Date : {order.Date}");
            sb.AppendLine("-----------------------------");

            foreach (var item in order.Items) {
                sb.AppendLine($"{item.ProductName} x {item.Quantity} $ {item.Price} = $ {item.Total}");
            }
            
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"TOTAL: {order.TotalAmount}");
            sb.AppendLine("================================");
            sb.AppendLine("Thank you for your purchase!");
            return sb.ToString();

        }
    }
}
