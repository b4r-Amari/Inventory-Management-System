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
    public partial class BrandModule : Form
    {
        // setting up sql connection
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        Brand brand;

        // Add these public properties to BrandModule to control button states from outside
        public string BrandId
        {
            get { return lblID.Text; }
            set { lblID.Text = value; }
        }

        public string BrandName
        {
            get { return txtBrand.Text; }
            set { txtBrand.Text = value; }
        }

        public bool SaveButton
        {
            get { return btnSave.Enabled; }
            set { btnSave.Enabled = value; }
        }

        public bool UpdateButton
        {
            get { return btnUpdate.Enabled; }
            set { btnUpdate.Enabled = value; }
        }

        public BrandModule(Brand br)
        {
            InitializeComponent();

            cn.ConnectionString = dbconnect.myConnectionString();
            brand = br;
        }

        private void pgClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // insert brand name into database brand table

            try
            {
                if (MessageBox.Show("Are you sure you want to save this brand?", "Saving Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("INSERT INTO tblBrand(Brand)VALUES(@Brand)", cn);
                    cm.Parameters.AddWithValue("@Brand", txtBrand.Text);
                    cm.Parameters.AddWithValue("@id", lblID.Text);
                    cn.Open();
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Brand has been successfully saved.");
                    Clear();
                    
                    brand.loadBrandData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
            this.Dispose();
        }

        public void Clear()
        {
            txtBrand.Clear();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            txtBrand.Focus();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // update brand name in database brand table
            if(MessageBox.Show("Are you sure you want to update this brand?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cm = new SqlCommand("UPDATE tblBrand SET Brand=@Brand WHERE id=@id", cn);
                cm.Parameters.AddWithValue("@Brand", txtBrand.Text);
                cm.Parameters.AddWithValue("@id", lblID.Text);
                cn.Open();
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Brand has been successfully updated.");
                Clear();
                
                brand.loadBrandData();
                this.Dispose();
            }
        }
    }
}
