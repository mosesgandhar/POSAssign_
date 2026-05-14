using CrystalDecisions.CrystalReports.Engine;
using POSAssign;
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

namespace POSAssign_
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            ReportDocument reportDocument = new ReportDocument();

            string sqlExe = "select * from OrdersView where voudate between @sDate and @eDate order by vouid";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlExe;
            cmd.CommandType = CommandType.Text;
            string sDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string eDate = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            cmd.Parameters.AddWithValue("@sDate", SqlDbType.NChar).Value = sDate;
            cmd.Parameters.AddWithValue("@eDate", SqlDbType.NChar).Value = eDate;

            using (POSCls pOS = new POSCls()) 
            {
                pOS.DBConnection();
                dt = pOS.ExecuteQry(cmd);
                pOS.Dispose();
            }

            if (dt.Rows.Count > 0) 
            {
                string appPath = "D:\\POSAssign\\POSAssign_\\POSAssign_\\";
                reportDocument.Load(appPath + "crystalreport1.rpt");
                reportDocument.SetDataSource(dt);
                crystalReportViewer1.ReportSource = reportDocument;
                crystalReportViewer1.Refresh();
            }
        }
    }
}
