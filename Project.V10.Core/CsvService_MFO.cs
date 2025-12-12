using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Project.V10.Core
{
    public class CsvService_MFO
    {
        public static List<Order_MFO> LoadOrdersFromCsv(string filePath)
        {
            var orders = new List<Order_MFO>();
            if (!File.Exists(filePath)) return orders;

            var lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length >= 10)
                {
                    orders.Add(new Order_MFO
                    {
                        OrderId = int.Parse(parts[0]),
                        ClientFullName = parts[1],
                        AccountNumber = parts[2],
                        Address = parts[3],
                        Phone = parts[4],
                        OrderNumber = parts[5],
                        ExecutionDate = DateTime.Parse(parts[6]),
                        ProductName = parts[7],
                        Price = decimal.Parse(parts[8]),
                        Quantity = int.Parse(parts[9])
                    });
                }
            }
            return orders;
        }

        public static void SaveOrdersToCsv(string filePath, List<Order_MFO> orders)
        {
            var lines = new List<string>();
            lines.Add("OrderId,ClientFullName,AccountNumber,Address,Phone,OrderNumber,ExecutionDate,ProductName,Price,Quantity");
            foreach (var order in orders)
            {
                lines.Add($"{order.OrderId},{order.ClientFullName},{order.AccountNumber},{order.Address},{order.Phone},{order.OrderNumber},{order.ExecutionDate:yyyy-MM-dd},{order.ProductName},{order.Price},{order.Quantity}");
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}