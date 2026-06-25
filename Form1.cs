using System;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace tes2
{
    public partial class Form1 : Form
    {
        private ReportDocument rpt;

        public Form1()
        {
            InitializeComponent();
            crystalReportViewer1.ReportSource = null;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "1.rpt");

                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("File report tidak ditemukan:\n" + reportPath);
                    return;
                }

                rpt = new ReportDocument();
                rpt.Load(reportPath);

                rpt.SetDatabaseLogon("root", "", "orcl", "orcl");

                ConnectionInfo connInfo = new ConnectionInfo();
                connInfo.ServerName = "orcl";      // nama DSN ODBC
                connInfo.DatabaseName = "orcl";    // nama database MySQL
                connInfo.UserID = "root";
                connInfo.Password = "";

                foreach (Table table in rpt.Database.Tables)
                {
                    TableLogOnInfo logonInfo = table.LogOnInfo;
                    logonInfo.ConnectionInfo = connInfo;
                    table.ApplyLogOnInfo(logonInfo);
                }

                rpt.Refresh();

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error membuka report:\n" + ex.Message);
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            // kosongkan saja
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (rpt != null)
            {
                rpt.Close();
                rpt.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}