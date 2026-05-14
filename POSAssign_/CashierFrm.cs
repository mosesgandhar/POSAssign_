using POSAssign;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Threading.Tasks;

namespace POSAssign_
{
    public partial class CashierFrm : Form
    {
        DataTable _ProdTable = null;
        DataGridViewRow FoundProdDr = null;
        DataTable _OrderDetTable = null;
        bool isPaid = false;

        public CashierFrm()
        {
            InitializeComponent();
        }

        private void LoadGrid()
        {
            DataTable dataTable = new DataTable();
            using (POSCls pOS = new POSCls())
            {
                var conn = pOS.DBConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = @"select prodid,prodname,sku,category,price,quantity,gstper from products";
                cmd.CommandType = CommandType.Text;
                dataTable = pOS.ExecuteQry(cmd);

                if (dataTable != null)
                {
                    _ProdTable = dataTable;
                }
                pOS.Dispose();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != null || string.IsNullOrEmpty(txtSearch.Text) == false)
            {
                if (_ProdTable != null)
                {
                    DataRow[] dataRow = null;
                    dataRow = _ProdTable.Select($"prodid LIKE '{txtSearch.Text}%'");
                    if (dataRow != null && dataRow.Length > 0)
                    {
                        DataTable dt = dataRow.CopyToDataTable();
                        dataGridView2.DataSource = dt;
                        dataGridView2.Visible = true;
                    }
                    else
                    {
                        dataGridView2.Visible = false;
                    }
                }
                else
                {
                    dataGridView2.DataSource = null;
                    dataGridView2.Visible = false;
                }
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                if (_ProdTable != null && _ProdTable.Rows.Count > 0)
                {
                    dataGridView2.Visible = false;
                    string pcode = dataGridView2.SelectedRows[0].Cells["prodid"].Value.ToString();
                    FoundProdDr = dataGridView2.SelectedRows[0];
                    txtSearch.Text = pcode;
                    txtQty.Focus();
                }
            }
        }

        private void UpdateNCalc(DataGridViewRow dr)
        {
            try
            {
                Double _price = dr.Cells["price"].Value == null ? 0 : Convert.ToInt32(dr.Cells["price"].Value);
                int _qty = dr.Cells["quantity"].Value == null ? 0 : Convert.ToInt32(dr.Cells["quantity"].Value);
                Double _gst = dr.Cells["gstper"].Value == null ? 0 : Convert.ToInt32(dr.Cells["gstper"].Value);
                int saleQty = int.Parse(txtQty.Text);
                Double DiscPer = 0;

                if (saleQty <= _qty)
                {                                                          
                    Double GrossAmt = saleQty * _price;                    
                    Double GSTAmt = GrossAmt * _gst / 100;
                    Double TotAmt = GrossAmt + GSTAmt;
                    
                    var rw = _OrderDetTable.NewRow();
                    rw["vouid"] = 0;
                    rw["prodid"] = txtSearch.Text;
                    rw["qty"] = saleQty;
                    rw["price"] = _price;
                    rw["gstper"] = _gst;
                    rw["gstamt"] = GSTAmt;
                    rw["amount"] = TotAmt;
                    _OrderDetTable.Rows.Add(rw);

                    txtSearch.Text = "";
                    txtQty.Text = "";
                    dataGridView2.Visible = false;
                    txtSearch.Focus();
                }

                if (!string.IsNullOrEmpty(txtDiscPer.Text))
                {
                    DiscPer = double.Parse(txtDiscPer.Text);
                }

                var TotGstAmt = _OrderDetTable.Compute("SUM(gstamt)", "").ToString();
                var TotNetAmt = _OrderDetTable.Compute("SUM(amount)", "").ToString();
                var TotDiscAmt = ((double.Parse(TotNetAmt)-double.Parse(TotGstAmt)) * DiscPer / 100).ToString();
                
                txtGrossAmt.Text = (double.Parse(TotNetAmt)-double.Parse(TotGstAmt)).ToString();
                txtDiscAmt.Text = TotDiscAmt;
                txtGSTAmt.Text = TotGstAmt;
                var _TotAmt = ((double.Parse(txtGrossAmt.Text) - double.Parse(TotDiscAmt)) + double.Parse(TotGstAmt)).ToString();
                txtTotalAmt.Text = _TotAmt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CashierFrm_Load(object sender, EventArgs e)
        {
            LoadGrid();
            GenOrdDetTable();
            dataGridView2.Visible = false;
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                btnADD_Click(null, null);
            }
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            try
            {
                if (FoundProdDr != null && FoundProdDr.Cells[0].Value != null)
                {
                    UpdateNCalc(FoundProdDr);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GenOrdDetTable()
        {
            _OrderDetTable = new DataTable();
            var vid = _OrderDetTable.Columns.Add("vouid", typeof(int));
            vid.DefaultValue = 0;
            var pid = _OrderDetTable.Columns.Add("prodid", typeof(string));
            pid.Unique = true;
            _OrderDetTable.Columns.Add("qty", typeof(int));
            _OrderDetTable.Columns.Add("price", typeof(Double));
            _OrderDetTable.Columns.Add("gstper", typeof(double));
            _OrderDetTable.Columns.Add("gstamt", typeof(double));
            _OrderDetTable.Columns.Add("amount", typeof(double));
            var dper = _OrderDetTable.Columns.Add("discper", typeof(double));
            dper.DefaultValue = 0;
            var dmat = _OrderDetTable.Columns.Add("discamt", typeof(double));
            dmat.DefaultValue = 0;

            dataGridView1.DataSource = _OrderDetTable;
            dataGridView1.Columns.RemoveAt(0);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string pid = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            if (!string.IsNullOrEmpty(pid))
            {
                var dr = _OrderDetTable.Select($"prodid='{pid}'");
                dr[0].Delete();
            }

            try
            {
                double DiscPer = 0;
                if (!string.IsNullOrEmpty(txtDiscPer.Text))
                {
                    DiscPer = double.Parse(txtDiscPer.Text);
                }

                var TotGstAmt = _OrderDetTable.Compute("SUM(gstamt)", "").ToString();
                var TotNetAmt = _OrderDetTable.Compute("SUM(amount)", "").ToString();
                var TotDiscAmt = ((double.Parse(TotNetAmt) - double.Parse(TotGstAmt)) * DiscPer / 100).ToString();

                txtGrossAmt.Text = (double.Parse(TotNetAmt) - double.Parse(TotGstAmt)).ToString();
                txtDiscAmt.Text = TotDiscAmt;
                txtGSTAmt.Text = TotGstAmt;
                var _TotAmt = ((double.Parse(txtGrossAmt.Text) - double.Parse(TotDiscAmt)) + double.Parse(TotGstAmt)).ToString();
                txtTotalAmt.Text = _TotAmt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnGenBill_Click(object sender, EventArgs e)
        {
            try
            {
                //Test BillPay          
                bool isSuccess = await BillPay("2563854795686589", "02/28", "222",txtTotalAmt.Text);

                if (isSuccess)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "SalesEntry";
                    cmd.Parameters.AddWithValue("isPaid",SqlDbType.Bit).Value = true;
                    cmd.Parameters.AddWithValue("@CustNameMob", SqlDbType.NChar).Value = txtCustomer.Text;
                    cmd.Parameters.AddWithValue("@TotGstAmt", SqlDbType.Decimal).Value = double.Parse(txtGSTAmt.Text);
                    cmd.Parameters.AddWithValue("@TotAmt", SqlDbType.Decimal).Value = double.Parse(txtTotalAmt.Text);
                    cmd.Parameters.AddWithValue("@Discper", SqlDbType.Decimal).Value = double.Parse(txtDiscPer.Text);
                    cmd.Parameters.AddWithValue("@DiscAmt", SqlDbType.Decimal).Value = double.Parse(txtDiscAmt.Text);
                    cmd.Parameters.AddWithValue("@SalesDetails", SqlDbType.Structured).Value = _OrderDetTable;
                    using (POSCls pos = new POSCls())
                    {
                        pos.DBConnection();
                        pos.ExecuteQry(cmd);
                        pos.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task<bool> BillPay(string _CardNo, string _ExpDate, string _CVV, string Amount)
        {
            var request = new PaymentsModel.PaymentRequest
            {
                CardNumber = _CardNo,
                Expiry = _ExpDate,
                CVV = _CVV,
                Amount = decimal.Parse(Amount)
            };

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:44381/");
                var response = await client.PostAsJsonAsync("api/payment/send", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsAsync<PaymentsModel.PaymentResponse>();
                    MessageBox.Show($"Payment {result.Status}, Txn ID: {result.TransactionId}");
                    return result.Status == "Success";
                }
                else
                {
                    MessageBox.Show("Payment failed");
                    return false;
                }
            }
        }

    }
}
