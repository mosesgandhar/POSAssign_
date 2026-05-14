using POSAssign;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POSAssign_
{
    public partial class Products : Form
    {        
        bool _Add = false;
        bool _Edit = false;
        bool _Delete = false;
        string _pCode = string.Empty;

        public Products()
        {
            InitializeComponent();           
        }

        private void Products_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            DataTable dataTable = new DataTable();
            using (POSCls pOS = new POSCls())
            {
                var conn = pOS.DBConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select prodid,prodname,sku,category,price,quantity,gstper from products";
                cmd.CommandType = CommandType.Text;
                dataTable = pOS.ExecuteQry(cmd);

                if (dataTable != null)
                {
                    dataGridView1.DataSource = dataTable;
                }
                pOS.Dispose();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _Add = true;
            _Edit = false;
            _Delete = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string pCode = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            string sqlExe = "select * from products where prodid=@prodid";
            DataTable dataTable = new DataTable();

            using (POSCls pOS = new POSCls())
            {
                var conn = pOS.DBConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = sqlExe;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@prodid", SqlDbType.Char).Value = pCode;
                dataTable = pOS.ExecuteQry(cmd);
            }

            if(dataTable != null)
            {
                txtpCode.Text = dataTable.Rows[0]["prodid"].ToString();
                txtpName.Text = dataTable.Rows[0]["prodname"].ToString();
                txtSKU.Text = dataTable.Rows[0]["sku"].ToString();
                txtCategory.Text = dataTable.Rows[0]["sku"].ToString();
                txtPrice.Text = dataTable.Rows[0]["price"].ToString();
                txtQty.Text = dataTable.Rows[0]["quantity"].ToString();
                txtGST.Text = dataTable.Rows[0]["gstper"].ToString();
                _pCode = pCode;

                _Edit = true;
                _Add = false;
                _Delete = false;
            }
            else
            {
                MessageBox.Show("Unable to fetch data!");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            dataGridView1_CellContentClick(null,null);            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Add == true) 
            {
                string sqlExe = "insert into products(prodid,prodname,sku,category,price,quantity,gstper) values(@prodid,@prodname,@sku,@category,@price,@quantity,@gstper)";
                using (POSCls pOS = new POSCls())
                {
                    var conn = pOS.DBConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = sqlExe;
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@prodid", SqlDbType.Char).Value = txtpCode.Text;
                    cmd.Parameters.AddWithValue("@prodname", SqlDbType.Char).Value = txtpName.Text;
                    cmd.Parameters.AddWithValue("@sku", SqlDbType.Char).Value = txtSKU.Text;
                    cmd.Parameters.AddWithValue("@category", SqlDbType.Char).Value = txtCategory.Text;
                    cmd.Parameters.AddWithValue("@price", SqlDbType.Decimal).Value = double.Parse(txtPrice.Text);
                    cmd.Parameters.AddWithValue("@quantity", SqlDbType.Int).Value = int.Parse(txtQty.Text);
                    cmd.Parameters.AddWithValue("@gstper", SqlDbType.Decimal).Value = double.Parse(txtGST.Text);

                    pOS.ExecuteQry(cmd);
                    pOS.Dispose();

                    LoadGrid();
                }
            }

            if (_Edit == true)
            {
                string sqlExe = "update products set prodid=@prodid,prodname=@prodname,sku=@sku,category=@category,price=@price,quantity=@quantity,gstper=@gstper where prodid=@pid";
                using (POSCls pOS = new POSCls())
                {
                    var conn = pOS.DBConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = sqlExe;
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@prodid", SqlDbType.Char).Value = txtpCode.Text;
                    cmd.Parameters.AddWithValue("@prodname", SqlDbType.Char).Value = txtpName.Text;
                    cmd.Parameters.AddWithValue("@sku", SqlDbType.Char).Value = txtSKU.Text;
                    cmd.Parameters.AddWithValue("@category", SqlDbType.Char).Value = txtCategory.Text;
                    cmd.Parameters.AddWithValue("@price", SqlDbType.Decimal).Value = double.Parse(txtPrice.Text);
                    cmd.Parameters.AddWithValue("@quantity", SqlDbType.Int).Value = int.Parse(txtQty.Text);
                    cmd.Parameters.AddWithValue("@gstper", SqlDbType.Decimal).Value = double.Parse(txtGST.Text);
                    cmd.Parameters.AddWithValue("@pid", SqlDbType.Char).Value = _pCode;
                    pOS.ExecuteQry(cmd);
                    pOS.Dispose();

                    LoadGrid();
                }

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            _Delete = true;
            _Add = false;
            _Edit = false;
        }
    }
}
