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
    public partial class Mainpage : Form
    {
        public Mainpage()
        {
            InitializeComponent();           
        }
      
        public string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=thesis_tables;";
        public string tablename = "";

        private void Mainpage_Load(object sender, EventArgs e)
        {

        }

        private void Defterradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "defter_ve_ajanda";           
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From defter_ve_ajanda;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Dosyalamaradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "dosyalama_ve_arsivleme";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From dosyalama_ve_arsivleme;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Kagitradibtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "kagit_urunleri";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From kagit_urunleri;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Kalemradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "kalem_ve_yazi_gerecleri";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From kalem_ve_yazi_gerecleri;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Ofisradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "ofis_kirtasiye";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From ofis_kirtasiye;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Okulradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "okul_kirtasiye";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From okul_kirtasiye;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Sanatsalradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "sanatsal_malzemeler";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From sanatsal_malzemeler;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Yazitahtasiradiobtn_CheckedChanged(object sender, EventArgs e)
        {
            tablename = "yazi_tahtasi_ve_aksesuarlari";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From yazi_tahtasi_ve_aksesuarlari;", databaseConnection)
            {
                CommandTimeout = 60
            };
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
            sda.Update(databasedataset);
            DataGridViewColumn column = itemsdatagrid.Columns[2];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            Popupform popup = new Popupform();
            popup.decision.Text = "add";
            popup.tables.Text = tablename;
            DialogResult dialogResult = popup.ShowDialog();
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From " + tablename + ";", databaseConnection);
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
        }
       
        private void Editbtn_Click(object sender, EventArgs e)
        {           
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            Popupform popup = new Popupform();
            popup.decision.Text = "edit";

            var barcodetxt = itemsdatagrid.CurrentRow;
            popup.barcodetxtpopup.Text = barcodetxt.Cells[0].Value.ToString();
            var itemcodetxt = itemsdatagrid.CurrentRow;
            popup.itemcodetxtpopup.Text = itemcodetxt.Cells[1].Value.ToString();
            popup.primarykeyitemcode.Text = itemcodetxt.Cells[1].Value.ToString();
            var itemnametxt = itemsdatagrid.CurrentRow;
            popup.itemnametxtpopup.Text = itemnametxt.Cells[2].Value.ToString();
            var brandtxt = itemsdatagrid.CurrentRow;
            popup.brandtxtpopup.Text = brandtxt.Cells[3].Value.ToString();
            var pricetxt = itemsdatagrid.CurrentRow;
            popup.pricetxtpopup.Text = pricetxt.Cells[4].Value.ToString();
            var stocktxt = itemsdatagrid.CurrentRow;
            popup.stocktxtpopup.Text = stocktxt.Cells[5].Value.ToString();
            var taxestxt = itemsdatagrid.CurrentRow;
            popup.taxestxtpopup.Text = taxestxt.Cells[6].Value.ToString();
                      
            popup.tables.Text = tablename;
            DialogResult dialogResult = popup.ShowDialog();
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From " + tablename + ";", databaseConnection);
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            Popupform popup = new Popupform();
            popup.decision.Text = "delete";

            var barcodetxt = itemsdatagrid.CurrentRow;
            popup.barcodetxtpopup.Text = barcodetxt.Cells[0].Value.ToString();
            var itemcodetxt = itemsdatagrid.CurrentRow;
            popup.itemcodetxtpopup.Text = itemcodetxt.Cells[1].Value.ToString();
            popup.primarykeyitemcode.Text = itemcodetxt.Cells[1].Value.ToString();
            var itemnametxt = itemsdatagrid.CurrentRow;
            popup.itemnametxtpopup.Text = itemnametxt.Cells[2].Value.ToString();
            var brandtxt = itemsdatagrid.CurrentRow;
            popup.brandtxtpopup.Text = brandtxt.Cells[3].Value.ToString();
            var pricetxt = itemsdatagrid.CurrentRow;
            popup.pricetxtpopup.Text = pricetxt.Cells[4].Value.ToString();
            var stocktxt = itemsdatagrid.CurrentRow;
            popup.stocktxtpopup.Text = stocktxt.Cells[5].Value.ToString();
            var taxestxt = itemsdatagrid.CurrentRow;
            popup.taxestxtpopup.Text = taxestxt.Cells[6].Value.ToString();

            popup.tables.Text = tablename;
            DialogResult dialogResult = popup.ShowDialog();
            MySqlCommand commandDatabase = new MySqlCommand("Select barcode AS Barcode, item_code AS Code, item_name AS Item, brand AS Brand, price AS Price, stock_quantity AS Stock, taxes AS Taxes From " + tablename + ";", databaseConnection);
            MySqlDataAdapter sda = new MySqlDataAdapter
            {
                SelectCommand = commandDatabase
            };
            DataTable databasedataset = new DataTable();
            sda.Fill(databasedataset);
            BindingSource bSource = new BindingSource
            {
                DataSource = databasedataset
            };
            itemsdatagrid.DataSource = bSource;
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Succesfully logged out, Thank you for using Okulmix Database App!");
            System.Windows.Forms.Application.Exit();
        }
    }
}
