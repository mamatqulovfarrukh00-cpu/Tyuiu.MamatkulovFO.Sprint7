using System;
using System.Windows.Forms;
using Project.V10.Core;

namespace Project.V10
{
    public partial class FormAddOrder_MFO : Form
    {
        public Order_MFO NewOrder { get; private set; }

        public FormAddOrder_MFO()
        {
            InitializeComponent();
            // Автоматик заказ номери
            textBoxOrderNumber_MFO.Text = "ORD-" + (DateTime.Now.Ticks % 1000).ToString("000");
            // Сана минимум — бугун
            dateTimePickerExecutionDate_MFO.MinDate = DateTime.Today;
            dateTimePickerExecutionDate_MFO.Value = DateTime.Today.AddDays(1);
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void buttonSaveOrder_MFO_Click(object sender, EventArgs e)
        {
            // Маълумотларни текшириш
            if (string.IsNullOrWhiteSpace(textBoxClientFullName_MFO.Text) ||
                string.IsNullOrWhiteSpace(textBoxProductName_MFO.Text) ||
                !decimal.TryParse(textBoxPrice_MFO.Text, out decimal price) ||
                !int.TryParse(textBoxQuantity_MFO.Text, out int quantity) ||
                quantity <= 0 || price <= 0)
            {
                MessageBox.Show("Пожалуйста, заполните все поля корректно.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Янги заказ яратиш
            NewOrder = new Order_MFO
            {
                OrderId = DateTime.Now.Millisecond,
                ClientFullName = textBoxClientFullName_MFO.Text,
                AccountNumber = textBoxAccountNumber_MFO.Text,
                Address = textBoxAddress_MFO.Text,
                Phone = textBoxPhone_MFO.Text,
                OrderNumber = textBoxOrderNumber_MFO.Text,
                ExecutionDate = dateTimePickerExecutionDate_MFO.Value,
                ProductName = textBoxProductName_MFO.Text,
                Price = price,
                Quantity = quantity
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_MFO_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}