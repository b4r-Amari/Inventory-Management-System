using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class PrductModule : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        Product product;

        public string pcode
        {
            get { return txtProductCode.Text; }
            set {  txtProductCode.Text = value; }
        }

        public string desc
        {
            get { return txtDescription.Text; }
            set { txtDescription.Text = value; }
        }

        public string barcode
        {
            get { return txtBarcode.Text; }
            set { txtBarcode.Text = value.ToString(); }
        }

        public string price
        {
            get { return txtPrice.Text; }
            set { txtPrice.Text = value.ToString(); }
        }

        public string brand
        {
            get { return cmbBrand.Text; }
            set {  cmbBrand.Text = value; }
        }

        public string category
        {
            get { return cmbCategory.Text; }
            set { cmbCategory.Text = value; }
        }


        public PrductModule(Product pr)
        {
            InitializeComponent();

            cn.ConnectionString = dbconnect.myConnectionString();
            LoadBrand();
            LoadCategory();
            product = pr;
        }

        public void LoadCategory()
        {
            cmbCategory.Items.Clear();
            cmbCategory.DataSource = dbconnect.getTable("SELECT DISTINCT * FROM tblCategory");
            cmbCategory.DisplayMember = "Category";
            cmbCategory.ValueMember = "id";
        }

        public void LoadBrand()
        {
            cmbBrand.Items.Clear();
            cmbBrand.DataSource = dbconnect.getTable("SELECT DISTINCT * FROM tblBrand");
            cmbBrand.DisplayMember = "Brand";
            cmbBrand.ValueMember = "id";
        }

        private void pgClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // insert Product into database product table
                if (MessageBox.Show("Are you sure you want to add this Product", "Adding Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("INSERT INTO tblProduct(ProductCode, Barcode, Product_Description, Brand, Category, Re_Order) VALUES(@ProductCode, @Barcode, @Description, @Brand, @Category, @ReOrder", cn);
                    cm.Parameters.AddWithValue("@ProductCode", txtProductCode.Text);
                    cm.Parameters.AddWithValue("@Barcode", txtBarcode.Text);
                    cm.Parameters.AddWithValue("@Description", txtDescription.Text);
                    cm.Parameters.AddWithValue("@Brand", cmbBrand.SelectedValue);
                    cm.Parameters.AddWithValue("@Category", cmbCategory.SelectedValue);
                    cm.Parameters.AddWithValue("@Price", double.Parse(txtPrice.Text));
                    cm.Parameters.AddWithValue("@ReOrder", nudReOrder.Value);
                    cn.Open();
                    cm.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show($"{txtProductCode.Text} has been successfully saved.");
                    Clear();

                    product.loadProductData();
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                Console.WriteLine(ex);
            }


        }

        public void Clear()
        {
            txtProductCode.Clear();
            txtBarcode.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            cmbBrand.SelectedIndex = 1;
            cmbCategory.SelectedIndex = 1;
            nudReOrder.Value = 1;

            txtProductCode.Enabled = true;
            txtProductCode.Focus();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // update brand name in database brand table
            cm = new SqlCommand("UPDATE tblProduct SET Barcode = @Barcode, Product_Description =  @Description, Brand = @Brand, Category = @Category, Re_Order = @ReOrder WHERE ProductCode like @ProductCode", cn);
            cm.Parameters.AddWithValue("@ProductCode", txtProductCode.Text);
            cm.Parameters.AddWithValue("@Barcode", txtBarcode.Text);
            cm.Parameters.AddWithValue("@Description", txtDescription.Text);
            cm.Parameters.AddWithValue("@Brand", cmbBrand.SelectedValue);
            cm.Parameters.AddWithValue("@Category", cmbCategory.SelectedValue);
            cm.Parameters.AddWithValue("@Price", double.Parse(txtPrice.Text));
            cm.Parameters.AddWithValue("@ReOrder", nudReOrder.Value);
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show($"Product has been successfully updated.");
            Clear();
            this.Dispose();

            product.loadProductData();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
            this.Dispose();
        }
    }
}
