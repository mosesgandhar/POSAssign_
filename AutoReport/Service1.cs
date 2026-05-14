using POSAssign;
using System;
using System.Data;
using System.Data.SqlClient;
using System.ServiceProcess;
using ClosedXML.Excel;
using System.Timers;

namespace AutoReport
{
    public partial class Service1 : ServiceBase
    {
        private Timer timer;

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            timer = new Timer();
            timer.Interval = 60000; // check every 1 minute
            timer.Elapsed += TimerElapsed;
            timer.Start();
        }

        protected override void OnStop()
        {
            timer.Stop();
            timer.Dispose();
        }

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            //Change time as per requirement
            if (DateTime.Now.Hour == 7 && DateTime.Now.Minute == 10)
            {
                GenReport();
            }
        }

        protected void GenReport()
        {
            DataTable dt = new DataTable();
            string sqlExe = "select * from ordersview where voudate = convert(varchar(10), GETDATE(), 120)";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText = sqlExe;

            using (POSCls pOS = new POSCls()) 
            {
                pOS.DBConnection();
                dt = pOS.ExecuteQry(cmd);
                pOS.Dispose();
            }

            if (dt != null) 
            {
                using (var workbook = new XLWorkbook())
                {
                    // Add DataTable to worksheet
                    var worksheet = workbook.Worksheets.Add(dt, "Sheet1");

                    // Save as Excel first
                    string filePath = "c:\\Temp\\" + DateTime.Now.Date.ToString("yyyyMMdd")  + ".xlsx";
                    string tempXlsx = filePath;
                    workbook.SaveAs(tempXlsx) ;                    
                }
            }
        }
    }
}
