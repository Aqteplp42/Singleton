using System;
using System.IO;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class frmLog : Form
    {
        private readonly Logger _logger = Logger.GetInstance();
        private readonly DocumentSaver _saver = DocumentSaver.GetInstance();

        public frmLog()
        {
            InitializeComponent();

            Load += frmLog_Load;
            FormClosed += frmLog_FormClosed;
            btnRefresh.Click += btnRefresh_Click;
            btnClear.Click += btnClear_Click;
            btnClose.Click += btnClose_Click;
        }

        private void frmLog_Load(object sender, EventArgs e)
        {
            lbLoggerId.Text = "Logger: #" + _logger.GetHashCode();
            lbSaverId.Text = "DocumentSaver: #" + _saver.GetHashCode();
            lbFilePath.Text = "Файл: " + Path.Combine(_saver.RepositoryPath, Logger.LogFileName);

            _logger.Log("frmLog", "Відкрито форму журналу");
            LoadLog();
            _logger.LineLogged += OnLineLogged;
        }

        private void frmLog_FormClosed(object sender, FormClosedEventArgs e)
        {
            _logger.LineLogged -= OnLineLogged;
            _logger.Log("frmLog", "Закрито форму журналу");
        }

        private void OnLineLogged(string line)
        {
            tboxLog.AppendText(line + Environment.NewLine);
        }

        private void LoadLog()
        {
            tboxLog.Text = _logger.ReadLog();
            tboxLog.SelectionStart = tboxLog.TextLength;
            tboxLog.ScrollToCaret();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLog();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _logger.Clear();
            tboxLog.Clear();
            _logger.Log("frmLog", "Журнал очищено");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}