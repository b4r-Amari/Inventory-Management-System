using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class CategoryModule : Form
    {
        // setting up sql connection
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        Category category;

        // Add these public properties to BrandModule to control button states from outside
        public string CategoryId
        {
            get { return lblID.Text; }
            set { lblID.Text = value; }
        }

        public string CategoryName
        {
            get { return txtCategory.Text; }
            set { txtCategory.Text = value; }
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

        public CategoryModule( Category cat)
        {
            InitializeComponent();

            cn.ConnectionString = dbconnect.myConnectionString();
            category = cat;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // insert category name into database category table

            try
            {
                if (MessageBox.Show("Are you sure you want to save this category?", "Saving Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("INSERT INTO tblCategory(Category)VALUES(@Category)", cn);
                    cm.Parameters.AddWithValue("@Category", txtCategory.Text);
                    cn.Open();
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Category has been successfully saved.");
                    Clear();

                    category.loadCategoryData();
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
            txtCategory.Clear();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            txtCategory.Focus();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Update Category name in category table
            if(MessageBox.Show("Are you sure you want to update the Category?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cm = new SqlCommand("UPDATE tblCategory SET Brand=@Category WHERE id=@id\", cn");
                cm.Parameters.AddWithValue("@Brand", txtCategory.Text);
                cm.Parameters.AddWithValue("@id", lblID.Text);
                cn.Open();
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Brand has been successfully updated.");
                Clear();

                category.loadCategoryData();
                this.Dispose();
            }
        }

        private void pgClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
