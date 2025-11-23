namespace OrderPipeline
{
    public class ShipEventArgs : EventArgs
    {
        public string Product { get; }
        public bool Express { get; }

        public ShipEventArgs(string p, bool ex)
            => (Product, Express) = (p, ex);
    }

    public partial class MainForm : Form
    {
        public event EventHandler<ShipEventArgs> OrderCreated;
        public event EventHandler OrderRejected;
        public event EventHandler OrderConfirmed;
        public event EventHandler<ShipEventArgs> OrderShipped;

        // Track confirmation
        private bool _orderConfirmed = false;

        public MainForm()
        {
            InitializeComponent();
            WireSubscriptions();
        }

        private void WireSubscriptions()
        {
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            OrderRejected += ShowRejection;

            OrderConfirmed += ShowConfirmation;

            OrderShipped += ShowDispatch;
        }

        private void ValidateOrder(object sender, ShipEventArgs e)
        {
            if (numQuantity.Value <= 0)
            {
                lblStatus.Text = "Order validation failed";
                OrderRejected?.Invoke(this, EventArgs.Empty);
                _orderConfirmed = false;
                return;
            }

            lblStatus.Text = "Validated";
            OrderConfirmed?.Invoke(this, EventArgs.Empty);
        }

        private void DisplayOrderInfo(object sender, ShipEventArgs e)
        {
            string customer = txtCustomer.Text.Trim();
            MessageBox.Show(
                $"Customer: {customer}\nProduct: {e.Product}\nQty: {numQuantity.Value}\nExpress: {e.Express}",
                "Order Summary"
            );
        }

        private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.Text = "Order Invalid - Please retry";
        }

        private void ShowConfirmation(object sender, EventArgs e)
        {
            lblStatus.Text = $"Order Processed Successfully for {txtCustomer.Text}";
            _orderConfirmed = true;
        }

        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
                MessageBox.Show("Express delivery initiated!");
        }


        private void BtnProcessOrder_Click(object sender, EventArgs e)
        {
            _orderConfirmed = false;

            var args = new ShipEventArgs(
                cmbProduct.SelectedItem.ToString(),
                chkExpress.Checked
            );

            OrderCreated?.Invoke(this, args);
        }

        private void BtnShipOrder_Click(object sender, EventArgs e)
        {
            if (!_orderConfirmed)
            {
                MessageBox.Show("Order not confirmed. Process order first.");
                return;
            }

            var args = new ShipEventArgs(
                cmbProduct.SelectedItem.ToString(),
                chkExpress.Checked
            );

            // Dynamic subscription
            OrderShipped -= NotifyCourier;
            if (chkExpress.Checked)
                OrderShipped += NotifyCourier;

            OrderShipped?.Invoke(this, args);

            OrderShipped -= NotifyCourier;
        }
    }
}
