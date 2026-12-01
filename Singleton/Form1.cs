using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class frmMain : Form
    {
        // Усі три посилання вказують на ЄДИНІ екземпляри
        private readonly dbManager _db = dbManager.GetInstance();
        private readonly Logger _logger = Logger.GetInstance();
        private readonly DocumentSaver _saver = DocumentSaver.GetInstance();

        public frmMain()
        {
            InitializeComponent();

            Load += frmMain_Load;
            FormClosing += frmMain_FormClosing;
            btnConnect.Click += btnConnect_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnCalc.Click += btnCalc_Click;
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnExport.Click += btnExport_Click;
            btnCheck.Click += btnCheck_Click;
            btnOpenLog.Click += btnOpenLog_Click;
            btnOpenDocs.Click += btnOpenDocs_Click;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _logger.Log("frmMain", "Програму запущено");
            ShowInstanceIds();
            UpdateButtons();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_db.IsConnected) _db.Disconnect();
            _logger.Log("frmMain", "Програму закрито");
        }

        private void ShowInstanceIds()
        {
            lbDbId.Text = "dbManager: #" + _db.GetHashCode();
            lbLoggerId.Text = "Logger: #" + _logger.GetHashCode();
            lbSaverId.Text = "DocumentSaver: #" + _saver.GetHashCode();
        }

        private void UpdateButtons()
        {
            bool on = _db.IsConnected;
            btnConnect.Enabled = !on;
            btnDisconnect.Enabled = on;
            btnSave.Enabled = on;
            btnDelete.Enabled = on;
            btnExport.Enabled = on;
            lbDbState.Text = on ? "Стан: підключено" : "Стан: відключено";
        }

        private static void Warn(string text)
        {
            MessageBox.Show(text, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool TryReadInput(out CostRecord record)
        {
            record = new CostRecord();
            if (string.IsNullOrWhiteSpace(tboxProduct.Text))
            {
                Warn("Введіть назву виробу.");
                return false;
            }
            record.ProductName = tboxProduct.Text.Trim();
            record.Quantity = (int)nudQuantity.Value;
            record.Materials = nudMaterials.Value;
            record.Labor = nudLabor.Value;
            record.OverheadPercent = nudOverhead.Value;
            return true;
        }

        private void RefreshGrid()
        {
            dgvProducts.DataSource = null;
            if (!_db.IsConnected) return;

            dgvProducts.DataSource = _db.GetAllRecords();

            var headers = new Dictionary<string, string>
            {
                { "Id", "№" }, { "ProductName", "Виріб" }, { "Quantity", "К-сть" },
                { "Materials", "Матеріали" }, { "Labor", "Зарплата" },
                { "OverheadPercent", "Накладні, %" }, { "CreatedAt", "Дата" },
                { "Overhead", "Накладні" }, { "TotalCost", "Повна собівартість" },
                { "UnitCost", "Собівартість од." }
            };
            foreach (DataGridViewColumn col in dgvProducts.Columns)
            {
                string title;
                if (headers.TryGetValue(col.DataPropertyName, out title))
                    col.HeaderText = title;
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            _db.Connect();
            UpdateButtons();
            RefreshGrid();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _db.Disconnect();
            UpdateButtons();
            RefreshGrid();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            CostRecord rec;
            if (!TryReadInput(out rec)) return;

            lbTotalValue.Text = string.Format("{0:N2} грн", rec.TotalCost);
            lbUnitValue.Text = string.Format("{0:N2} грн", rec.UnitCost);
            _logger.Log("frmMain", string.Format("Розрахунок: {0}, повна = {1:N2}, одиниці = {2:N2}",
                rec.ProductName, rec.TotalCost, rec.UnitCost));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CostRecord rec;
            if (!TryReadInput(out rec)) return;
            try
            {
                _db.AddRecord(rec);
                RefreshGrid();
            }
            catch (InvalidOperationException ex)
            {
                Warn(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            CostRecord rec = dgvProducts.CurrentRow == null
                ? null
                : dgvProducts.CurrentRow.DataBoundItem as CostRecord;
            if (rec == null)
            {
                Warn("Виберіть запис у таблиці.");
                return;
            }
            _db.DeleteRecord(rec.Id);
            RefreshGrid();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var records = _db.GetAllRecords();
            if (records.Count == 0)
            {
                Warn("У базі немає записів для звіту.");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("ЗВІТ: розрахунок собівартості продукції");
            sb.AppendLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine(new string('-', 70));
            foreach (var r in records)
            {
                sb.AppendLine(string.Format("{0}. {1}: к-сть {2}, повна собівартість {3:N2} грн, одиниці {4:N2} грн",
                    r.Id, r.ProductName, r.Quantity, r.TotalCost, r.UnitCost));
            }

            string fileName = "report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            string path = _saver.SaveDocument(fileName, sb.ToString());
            _logger.Log("frmMain", "Збережено звіт: " + fileName);
            MessageBox.Show("Звіт збережено:\n" + path, "Готово");
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            var db1 = dbManager.GetInstance();
            var db2 = dbManager.GetInstance();
            var lg1 = Logger.GetInstance();
            var lg2 = Logger.GetInstance();
            var ds1 = DocumentSaver.GetInstance();
            var ds2 = DocumentSaver.GetInstance();

            string msg =
                string.Format("dbManager: {0} (#{1} / #{2})\n", ReferenceEquals(db1, db2), db1.GetHashCode(), db2.GetHashCode()) +
                string.Format("Logger: {0} (#{1} / #{2})\n", ReferenceEquals(lg1, lg2), lg1.GetHashCode(), lg2.GetHashCode()) +
                string.Format("DocumentSaver: {0} (#{1} / #{2})", ReferenceEquals(ds1, ds2), ds1.GetHashCode(), ds2.GetHashCode());

            _logger.Log("frmMain", "Перевірка Singleton: усі екземпляри однакові");
            MessageBox.Show(msg, "Один екземпляр? (True = так)");
        }

        private void btnOpenLog_Click(object sender, EventArgs e)
        {
            using (var f = new frmLog())
            {
                f.ShowDialog(this);
            }
        }

        private void btnOpenDocs_Click(object sender, EventArgs e)
        {
            using (var f = new frmDocuments())
            {
                f.ShowDialog(this);
            }
        }
    }
}