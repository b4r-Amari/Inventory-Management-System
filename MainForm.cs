using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Inventory_Management_System
{
    public partial class MainForm : Form
    {
        // setting up sql connection
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbconnect = new DBConnect();
        public MainForm()
        {
            InitializeComponent();
            // When the program starts, the MainFormLoad method will be called
            MainFormLoad();


            // Create a new SQL connection object
            // Get the connection details
            // Open the connection to the SQL Server database
            cn.ConnectionString = dbconnect.myConnectionString();
            cn.Open();
            MessageBox.Show("Database Connected Successfully!");
        }

        // use region to create a collapsible section
        #region

        // Create a method to set the initiale state of the from
        private void MainFormLoad()
        {
            //Set the submenuse to be invisible when the form loads
            pnlSubProduct.Visible = false;
            pnlSubRecord.Visible = false;
            pnlSubSettings.Visible = false;
            pnlSubStock.Visible = false;
        }

        // Method that will only allow one submenu to be open at a time
        private void hideSubMenu()
        {
            if (pnlSubProduct.Visible == true) 
                pnlSubProduct.Visible = false;
            if (pnlSubRecord.Visible == true) 
                pnlSubRecord.Visible = false;
            if (pnlSubSettings.Visible == true) 
                pnlSubSettings.Visible = false;
            if (pnlSubStock.Visible == true) 
                pnlSubStock.Visible = false;
        }

        // Method to toggle the visibility of a submenu
        private void showSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            //if the menu is FormClosed, make sure all the rest are closed, then open the selected one
            //else, just close the selected one
            {
                hideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = true;
            }

        }

        #endregion

        private Form activateForm = null;
        public void openChildForm(Form childForm)
        {
            if (activateForm != null)
                activateForm.Close();

            activateForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(childForm);
            pnlMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlSubProduct);
        }

        private void btnProductList_Click(object sender, EventArgs e)
        {
            openChildForm(new Product());
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            openChildForm(new Category());
        }

        private void btnBrand_Click(object sender, EventArgs e)
        {
            openChildForm(new Brand());
        }

        private void btnInStock_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlSubStock);
        }

        private void btnStockEtn_Click(object sender, EventArgs e)
        {

        }

        private void btnStockAd_Click(object sender, EventArgs e)
        {

        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {

        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlSubRecord);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnPOSRec_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlSubSettings);
        }

        private void btnUser_Click(object sender, EventArgs e)
        {

        }

        private void btnStore_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }
    }
}
