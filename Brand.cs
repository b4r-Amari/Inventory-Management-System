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
    public partial class Brand : Form
    {
        // setting up sql connection
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        SqlDataReader dr;

        public Brand()
        {
            InitializeComponent();
            cn.ConnectionString = dbconnect.myConnectionString();
            // Load brand data when the form is initialized
            loadBrandData();
        }

        // Retrieve data from tblBrand and display it in a DataGridView
        public void loadBrandData()
        {
            int i = 0;
            cn.Open();
            dgvBrand.Rows.Clear();
            cm = new SqlCommand("SELECT * FROM tblBrand", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dgvBrand.Rows.Add(i, dr["id"].ToString(), dr["Brand"].ToString());
            }
            dr.Close();
            cn.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BrandModule brandModule = new BrandModule(this);
            brandModule.ShowDialog();
        }

        private void dgvBrand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BrandModule brandModule = new BrandModule(this);
            // for update and delete buttons in datagridview
            string colName = dgvBrand.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                brandModule.BrandId = dgvBrand.Rows[e.RowIndex].Cells[1].Value.ToString();
                brandModule.BrandName = dgvBrand.Rows[e.RowIndex].Cells[2].Value.ToString();
                brandModule.SaveButton = false;
                brandModule.UpdateButton = true;
                brandModule.ShowDialog();
            }
            else if (colName == "Delete")
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this brand?", "Deleting Brand", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("DELETE FROM tblBrand WHERE id LIKE '" + dgvBrand[1, e.RowIndex].Value.ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();

                        MessageBox.Show("Brand has been successfully deleted.", "POS", MessageBoxButtons.OK);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            loadBrandData();
        }
    }
}
