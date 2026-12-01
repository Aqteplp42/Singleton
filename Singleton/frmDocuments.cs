using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class frmDocuments : Form
    {
        private readonly DocumentSaver _saver = DocumentSaver.GetInstance();
        private readonly Logger _logger = Logger.GetInstance();

        public frmDocuments()
        {
            InitializeComponent();

            Load += frmDocuments_Load;
            btnSaveDoc.Click += btnSaveDoc_Click;
            btnLoadDoc.Click += btnLoadDoc_Click;
            btnRefreshList.Click += btnRefreshList_Click;
            btnOpenFolder.Click += btnOpenFolder_Click;
            btnClose.Click += btnClose_Click;
        }

        private void frmDocuments_Load(object sender, EventArgs e)
        {
            lbSaverId.Text = "DocumentSaver: #" + _saver.GetHashCode();
            lbRepoPath.Text = "Папка: " + _saver.RepositoryPath;
            _logger.Log("frmDocuments", "Відкрито форму документів");
            RefreshList();
        }

        private void RefreshList()
        {
            lboxDocs.Items.Clear();
            foreach (string name in _saver.GetDocumentList())
                lboxDocs.Items.Add(name);
        }

        private void btnSaveDoc_Click(object sender, EventArgs e)
        {
            string name = tboxDocName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Введіть ім'я файлу.", "Увага");
                return;
            }
            if (!Path.HasExtension(name)) name += ".txt";

            _saver.SaveDocument(name, tboxDocText.Text);
            _logger.Log("frmDocuments", "Збережено документ: " + name);
            RefreshList();
        }

        private void btnLoadDoc_Click(object sender, EventArgs e)
        {
            string name = lboxDocs.SelectedItem as string;
            if (name == null)
            {
                MessageBox.Show("Виберіть документ у списку.", "Увага");
                return;
            }
            tboxDocName.Text = name;
            tboxDocText.Text = _saver.LoadDocument(name);
            _logger.Log("frmDocuments", "Відкрито документ: " + name);
        }

        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", _saver.RepositoryPath);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}