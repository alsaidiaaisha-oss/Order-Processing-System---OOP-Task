using System;
using System.Windows.Forms;

namespace project01
{
    public partial class CustomerForm : Form // تأكدي أن الاسم هنا يطابق اسم الفورم الجديد
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        // ========================
        // 👤 CREATE CUSTOMER
        // ========================
        private void btnCreateCustomer_Click(object sender, EventArgs e)
        {
            // 1. التحقق من الإدخال (كما فعلتِ تماماً - ممتاز)
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerEmail.Text))
            {
                MessageBox.Show("Please enter customer name and email");
                return;
            }

            // 2. تخزين البيانات في المخزن العام (GlobalData) لكي لا تضيع عند فتح فورم جديد
            GlobalData.CurrentCustomer = new Customer
            {
                Name = txtCustomerName.Text,
                Email = txtCustomerEmail.Text
            };

            MessageBox.Show($"Customer Created Successfully: {GlobalData.CurrentCustomer.Name}");

            // 3. الخطوة الجديدة: فتح فورم المنتجات وإخفاء فورم العميل
            ProductForm pForm = new ProductForm();
            pForm.Show();
            this.Hide(); 
        }
    }
}