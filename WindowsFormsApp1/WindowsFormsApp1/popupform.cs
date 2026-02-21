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
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace WindowsFormsApp1
{
    public partial class Popupform : Form
    {
        public Popupform()
        {
            InitializeComponent();
        }
      
        private void Enterbtn_Click(object sender, EventArgs e)
        {
            if(decision.Text == "add")
            {               
                string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=thesis_tables;";
                string query = "Insert Into " + tables.Text +  "(barcode, item_code, item_name, brand, price, stock_quantity, taxes) Values (" + "'" + this.barcodetxtpopup.Text + "'" + "," + "'" + this.itemcodetxtpopup.Text + "'" +  "," + "'" + this.itemnametxtpopup.Text + "'" + "," + "'" + this.brandtxtpopup.Text + "'" + "," + "'" + this.pricetxtpopup.Text + "'" + "," + "'" + this.stocktxtpopup.Text + "'" + "," + "'" + this.taxestxtpopup.Text + "')";                
                MySqlConnection databaseConnection = new MySqlConnection(connectionString);
                MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
                MySqlDataReader myreader;
                databaseConnection.Open();
                myreader = commandDatabase.ExecuteReader();                  
                while (myreader.Read())
                {
                }                               
                databaseConnection.Close();
                this.Close();
            }
            else if (decision.Text == "edit")
            {               
                string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=thesis_tables;";
                string query = "Update `" + tables.Text + "` SET `barcode`=" + "'" + this.barcodetxtpopup.Text + "'" + "," + "`item_code`=" + "'" + this.itemcodetxtpopup.Text + "'" + "," + "`item_name`=" + "'" + this.itemnametxtpopup.Text + "'" + "," + " `brand`=" + "'" + this.brandtxtpopup.Text + "'" + "," + "`price`=" + "'" + this.pricetxtpopup.Text + "'" + "," + "`stock_quantity`= " + "'" + this.stocktxtpopup.Text + "'" + "," + "`taxes`=" + "'" + this.taxestxtpopup.Text + "'" + " WHERE item_code =" + "'" + this.primarykeyitemcode.Text + "';";
                MySqlConnection databaseConnection = new MySqlConnection(connectionString);
                MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
                MySqlDataReader myreader;
                databaseConnection.Open();
                myreader = commandDatabase.ExecuteReader();
                while (myreader.Read())
                {
                }
                databaseConnection.Close();
                this.Close();
            }
            else if (decision.Text == "delete")
            {
                string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=thesis_tables;";
                string query = "Delete From " + "`" + tables.Text + "`" + "WHERE item_code =" + "'" + this.primarykeyitemcode.Text +"'" + ";";
                MySqlConnection databaseConnection = new MySqlConnection(connectionString);
                MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
                MySqlDataReader myreader;
                databaseConnection.Open();
                myreader = commandDatabase.ExecuteReader();
                while (myreader.Read())
                {
                }
                databaseConnection.Close();
                this.Close();
            }
        }
        
        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
