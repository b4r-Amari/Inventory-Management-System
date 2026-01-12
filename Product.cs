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
    public partial class Product : Form
    {
        // setting up sql connection
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        SqlDataReader dr;

        public Product()
        {
            InitializeComponent();

            cn.ConnectionString = dbconnect.myConnectionString();
            // Load Product data when the form is initialized
            loadProductData();
        }

        // Retrieve data from tblProduct and display it in a DataGridView
        public void loadProductData()
        {
            int i = 0;
            cn.Open();
            dgvProduct.Rows.Clear();
            cm = new SqlCommand("SELECT p.ProductCode,p.Barcode, p. Product_Description, b.Brand, c.Category, p.Re_Order FROM tblProduct AS p INNER JOIN tblBrand AS b ON b.id = p.Brand INNER JOIN tblCategory AS c ON c.id = c.id = p.Category", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dgvProduct.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
            }
            dr.Close();
            cn.Close();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PrductModule productmodule = new PrductModule(this);
            productmodule.ShowDialog();
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             // for update and delete buttons in datagridview
            string colName = dgvProduct.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                PrductModule product = new PrductModule(this);
                product.pcode = dgvProduct.Rows[e.RowIndex].Cells[1].ToString();
                product.desc = dgvProduct.Rows[e.RowIndex].Cells[2].ToString();
                product.barcode = dgvProduct.Rows[e.RowIndex].Cells[3].ToString();
                product.brand = dgvProduct.Rows[e.RowIndex].Cells[4].ToString();
                product.category = dgvProduct.Rows[e.RowIndex].Cells[5].ToString();
                product.price = dgvProduct.Rows[e.RowIndex].Cells[6].ToString();
                product.nudReOrder.Value = int.Parse(dgvProduct.Rows[e.RowIndex].Cells[7].ToString()); // i didnt know i can change the modifiers to public, i thought they were locked as private

                product.txtProductCode.Enabled = false;
                product.btnSave.Enabled = false;
                product.btnUpdate.Enabled = true;
                product.ShowDialog();


            }
            else if (colName == "Delete")
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this product?", "Deleting Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("DELETE FROM tblProduct WHERE ProductCode LIKE '" + dgvProduct[1, e.RowIndex].Value.ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();

                        MessageBox.Show("Product has been successfully deleted.", "POS", MessageBoxButtons.OK);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            loadProductData();
        }
    }
}
