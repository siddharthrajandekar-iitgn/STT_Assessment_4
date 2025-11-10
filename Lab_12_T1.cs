using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrderPipeline
{
    public partial class Form1 : Form
    {
        // Define delegates for the custom events
        public delegate void OrderCreatedEventHandler(object sender, ShipEventArgs e);
        public delegate void OrderRejectedEventHandler(object sender, EventArgs e);
        public delegate void OrderConfirmedEventHandler(object sender, EventArgs e);

        // Define custom events
        public event OrderCreatedEventHandler OrderCreated;
        public event OrderRejectedEventHandler OrderRejected;
        public event OrderConfirmedEventHandler OrderConfirmed;

        public Form1()
        {
            InitializeComponent();

            // Subscribe methods to events
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            OrderRejected += ShowRejection;
            OrderConfirmed += ShowConfirmation;

            // Initialize combo box defaults
            comboBox1.SelectedIndex = 0;
        }

        // Raise the OrderCreated event when Process Order is clicked
        private void btnProcessOrder_Click(object sender, EventArgs e)
        {
            string customer = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(customer))
            {
                MessageBox.Show("Please enter a customer name.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            string product = comboBox1.SelectedItem.ToString().Replace("\"", "");
            int quantity = (int)numericUpDown1.Value;

            // Express = true if quantity > 5, just for demonstration
            bool express = quantity > 5;

            // Create the event args and raise the OrderCreated event
            ShipEventArgs args = new ShipEventArgs(product, express);
            OnOrderCreated(args, quantity, customer);
        }

        // Event invoker for OrderCreated
        protected virtual void OnOrderCreated(ShipEventArgs e, int quantity, string customer)
        {
            lblStatus.Text = "Order Created...";
            _currentQuantity = quantity;
            _currentCustomer = customer;

            OrderCreated?.Invoke(this, e);
        }

        // Validation and chaining logic
        private int _currentQuantity;
        private string _currentCustomer = "";

        private void ValidateOrder(object sender, ShipEventArgs e)
        {
            if (_currentQuantity <= 0)
            {
                // Invalid order → trigger OrderRejected
                lblStatus.Text = "Validation Failed";
                OnOrderRejected(EventArgs.Empty);
            }
            else
            {
                lblStatus.Text = "Validated";
                // Valid order → trigger OrderConfirmed
                OnOrderConfirmed(EventArgs.Empty);
            }
        }

        // Display order info subscriber
        private void DisplayOrderInfo(object sender, ShipEventArgs e)
        {
            MessageBox.Show(
                $"Order Details:\nCustomer: {_currentCustomer}\nProduct: {e.Product}\nExpress Shipping: {e.Express}",
                "Order Info"
            );
        }

        // Event invokers for chained events
        protected virtual void OnOrderRejected(EventArgs e)
        {
            OrderRejected?.Invoke(this, e);
        }

        protected virtual void OnOrderConfirmed(EventArgs e)
        {
            OrderConfirmed?.Invoke(this, e);
        }

        // Subscribers for chained events
        private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "Order Invalid – Please retry";
        }

        private void ShowConfirmation(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = $"Order Processed Successfully for {_currentCustomer}";
        }
    }

    // Custom EventArgs
    public class ShipEventArgs : EventArgs
    {
        public string Product { get; }
        public bool Express { get; }

        public ShipEventArgs(string p, bool ex)
        {
            Product = p;
            Express = ex;
        }
    }
}
