using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using Project.V10.Core;

namespace Project.V10
{
    public partial class MainForm_MFO : Form
    {
        private object dataGridViewOrders_MFO;

        public MainForm_MFO()
        {
            InitializeComponent();
        }

        private void MainForm_MFO_Load(object sender, EventArgs e)
        {
            string filePath = "orders_MFO.csv";
            var orders = new List<Order_MFO>();

            if (!File.Exists(filePath))
            {
                orders = new List<Order_MFO>
                {
                    new Order_MFO {
                        OrderId = 1,
                        ClientFullName = "Иванов Иван Иванович",
                        AccountNumber = "1234567890",
                        Address = "г. Москва, ул. Ленина, д. 1",
                        Phone = "+79001234567",
                        OrderNumber = "ORD-001",
                        ExecutionDate = DateTime.Today.AddDays(2),
                        ProductName = "Ноутбук",
                        Price = 50000,
                        Quantity = 1
                    }
                };
                CsvService_MFO.SaveOrdersToCsv(filePath, orders);
            }

            orders = CsvService_MFO.LoadOrdersFromCsv(filePath);
           
        }
    }
}