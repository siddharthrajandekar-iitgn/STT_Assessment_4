using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrderPipeline
{
    public partial class Form1 : Form
    {
        // Delegates for all events
        public delegate void OrderCreatedEventHandler(object sender, OrderEventArgs e);
        public delegate void OrderRejectedEventHandler(object sender, EventArgs e);
        public delegate void OrderConfirmedEventHandler(object sender, EventArgs e);
        public delegate void OrderShippedEventHandler(object sender, ShipEventArgs e);

        // Events
        public event OrderCreatedEventHandler OrderCreated;
        public event OrderRejectedEventHandler OrderRejected;
        public event OrderConfirmedEventHandler OrderConfirmed;
        public event OrderShippedEventHandler OrderShipped;

        // Track current order state
        private int _currentQuantity;
        private string _currentCustomer = "";
        private string _currentProduct = "";
        private bool _orderConfirmed = false;

        public Form1()
        {
            InitializeComponent();

            // Subscribe fixed event handlers
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            OrderRejected += ShowRejection;
            OrderConfirmed += ShowConfirmation;

            // New ShipOrder subscribers (added dynamically)
            OrderShipped += ShowDispatch; // Always subscribed

            comboBox1.SelectedIndex = 0;
        }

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
            bool express = chkExpress.Checked;

            _currentCustomer = customer;
            _currentProduct = product;
            _currentQuantity = quantity;

            OrderEventArgs args = new OrderEventArgs(product, quantity, express);
            OnOrderCreated(args);
        }

        protected virtual void OnOrderCreated(OrderEventArgs e)
        {
            lblStatus.Text = "Order Created...";
            OrderCreated?.Invoke(this, e);
        }

        private void ValidateOrder(object sender, OrderEventArgs e)
        {
            if (e.Quantity <= 0)
            {
                lblStatus.Text = "Validation Failed";
                _orderConfirmed = false;
                OnOrderRejected(EventArgs.Empty);
            }
            else
            {
                lblStatus.Text = "Validated";
                _orderConfirmed = true;
                OnOrderConfirmed(EventArgs.Empty);
            }
        }

        private void DisplayOrderInfo(object sender, OrderEventArgs e)
        {
            MessageBox.Show(
                $"Order Details:\nCustomer: {_currentCustomer}\nProduct: {e.Product}\nQuantity: {e.Quantity}\nExpress: {e.Express}",
                "Order Info"
            );
        }

        protected virtual void OnOrderRejected(EventArgs e)
        {
            OrderRejected?.Invoke(this, e);
        }

        protected virtual void OnOrderConfirmed(EventArgs e)
        {
            OrderConfirmed?.Invoke(this, e);
        }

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

        private void btnShipOrder_Click(object sender, EventArgs e)
        {
            if (!_orderConfirmed)
            {
                MessageBox.Show("Cannot ship: Order not confirmed yet!");
                return;
            }

            bool express = chkExpress.Checked;

            // Event filtering: dynamically add/remove NotifyCourier
            if (express)
            {
                if (!IsHandlerAttached(OrderShipped, NotifyCourier))
                    OrderShipped += NotifyCourier;
            }
            else
            {
                if (IsHandlerAttached(OrderShipped, NotifyCourier))
                    OrderShipped -= NotifyCourier;
            }

            ShipEventArgs shipArgs = new ShipEventArgs(_currentProduct, express);
            OnOrderShipped(shipArgs);
        }

        protected virtual void OnOrderShipped(ShipEventArgs e)
        {
            lblStatus.ForeColor = Color.DarkBlue;
            lblStatus.Text = "Preparing shipment...";
            OrderShipped?.Invoke(this, e);
        }

        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.ForeColor = Color.Purple;
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
                MessageBox.Show("Express delivery initiated!", "Courier Notification");
        }

        // Utility: check if handler already attached
        private bool IsHandlerAttached(Delegate del, Delegate handler)
        {
            if (del == null) return false;
            foreach (Delegate existing in del.GetInvocationList())
            {
                if (existing == handler) return true;
            }
            return false;
        }

        // Unused designer handler
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }

    // Order event args (includes product, quantity, express)
    public class OrderEventArgs : EventArgs
    {
        public string Product { get; }
        public int Quantity { get; }
        public bool Express { get; }

        public OrderEventArgs(string p, int q, bool ex)
        {
            Product = p;
            Quantity = q;
            Express = ex;
        }
    }

    // Shipping event args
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
