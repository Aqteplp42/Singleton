namespace Singleton
{
    partial class frmDocuments
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.gboxNew = new System.Windows.Forms.GroupBox();
            this.btnSaveDoc = new System.Windows.Forms.Button();
            this.tboxDocText = new System.Windows.Forms.TextBox();
            this.tboxDocName = new System.Windows.Forms.TextBox();
            this.lbDocText = new System.Windows.Forms.Label();
            this.lbDocName = new System.Windows.Forms.Label();
            this.gboxList = new System.Windows.Forms.GroupBox();
            this.btnRefreshList = new System.Windows.Forms.Button();
            this.btnLoadDoc = new System.Windows.Forms.Button();
            this.lboxDocs = new System.Windows.Forms.ListBox();
            this.panStatus = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.lbSaverId = new System.Windows.Forms.Label();
            this.lbRepoPath = new System.Windows.Forms.Label();
            this.panTop.SuspendLayout();
            this.gboxNew.SuspendLayout();
            this.gboxList.SuspendLayout();
            this.panStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panTop
            // 
            this.panTop.Controls.Add(this.label1);
            this.panTop.Location = new System.Drawing.Point(12, 12);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(720, 42);
            this.panTop.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Репозиторій документів (DocumentSaver)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gboxNew
            // 
            this.gboxNew.Controls.Add(this.btnSaveDoc);
            this.gboxNew.Controls.Add(this.tboxDocText);
            this.gboxNew.Controls.Add(this.tboxDocName);
            this.gboxNew.Controls.Add(this.lbDocText);
            this.gboxNew.Controls.Add(this.lbDocName);
            this.gboxNew.Location = new System.Drawing.Point(12, 60);
            this.gboxNew.Name = "gboxNew";
            this.gboxNew.Size = new System.Drawing.Size(412, 245);
            this.gboxNew.TabIndex = 2;
            this.gboxNew.TabStop = false;
            this.gboxNew.Text = "groupBox1";
            // 
            // btnSaveDoc
            // 
            this.btnSaveDoc.Location = new System.Drawing.Point(309, 19);
            this.btnSaveDoc.Name = "btnSaveDoc";
            this.btnSaveDoc.Size = new System.Drawing.Size(88, 23);
            this.btnSaveDoc.TabIndex = 9;
            this.btnSaveDoc.Text = "Зберегти документ";
            this.btnSaveDoc.UseVisualStyleBackColor = true;
            this.btnSaveDoc.Click += new System.EventHandler(this.btnSaveDoc_Click);
            // 
            // tboxDocText
            // 
            this.tboxDocText.Location = new System.Drawing.Point(15, 116);
            this.tboxDocText.Multiline = true;
            this.tboxDocText.Name = "tboxDocText";
            this.tboxDocText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tboxDocText.Size = new System.Drawing.Size(382, 123);
            this.tboxDocText.TabIndex = 8;
            // 
            // tboxDocName
            // 
            this.tboxDocName.Location = new System.Drawing.Point(15, 51);
            this.tboxDocName.Name = "tboxDocName";
            this.tboxDocName.Size = new System.Drawing.Size(382, 20);
            this.tboxDocName.TabIndex = 7;
            // 
            // lbDocText
            // 
            this.lbDocText.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDocText.Location = new System.Drawing.Point(12, 94);
            this.lbDocText.Name = "lbDocText";
            this.lbDocText.Size = new System.Drawing.Size(190, 19);
            this.lbDocText.TabIndex = 6;
            this.lbDocText.Text = "Текст";
            this.lbDocText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbDocName
            // 
            this.lbDocName.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDocName.Location = new System.Drawing.Point(12, 29);
            this.lbDocName.Name = "lbDocName";
            this.lbDocName.Size = new System.Drawing.Size(190, 19);
            this.lbDocName.TabIndex = 5;
            this.lbDocName.Text = "Ім\'я файлу";
            this.lbDocName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gboxList
            // 
            this.gboxList.Controls.Add(this.btnRefreshList);
            this.gboxList.Controls.Add(this.btnLoadDoc);
            this.gboxList.Controls.Add(this.lboxDocs);
            this.gboxList.Location = new System.Drawing.Point(442, 60);
            this.gboxList.Name = "gboxList";
            this.gboxList.Size = new System.Drawing.Size(290, 245);
            this.gboxList.TabIndex = 3;
            this.gboxList.TabStop = false;
            this.gboxList.Text = "groupBox1";
            // 
            // btnRefreshList
            // 
            this.btnRefreshList.Location = new System.Drawing.Point(150, 208);
            this.btnRefreshList.Name = "btnRefreshList";
            this.btnRefreshList.Size = new System.Drawing.Size(88, 23);
            this.btnRefreshList.TabIndex = 10;
            this.btnRefreshList.Text = "Оновити список";
            this.btnRefreshList.UseVisualStyleBackColor = true;
            this.btnRefreshList.Click += new System.EventHandler(this.btnRefreshList_Click);
            // 
            // btnLoadDoc
            // 
            this.btnLoadDoc.Location = new System.Drawing.Point(51, 208);
            this.btnLoadDoc.Name = "btnLoadDoc";
            this.btnLoadDoc.Size = new System.Drawing.Size(88, 23);
            this.btnLoadDoc.TabIndex = 9;
            this.btnLoadDoc.Text = "Відкрити вибраний";
            this.btnLoadDoc.UseVisualStyleBackColor = true;
            this.btnLoadDoc.Click += new System.EventHandler(this.btnLoadDoc_Click);
            // 
            // lboxDocs
            // 
            this.lboxDocs.FormattingEnabled = true;
            this.lboxDocs.Location = new System.Drawing.Point(6, 29);
            this.lboxDocs.Name = "lboxDocs";
            this.lboxDocs.Size = new System.Drawing.Size(278, 173);
            this.lboxDocs.TabIndex = 0;
            // 
            // panStatus
            // 
            this.panStatus.Controls.Add(this.btnClose);
            this.panStatus.Controls.Add(this.btnOpenFolder);
            this.panStatus.Controls.Add(this.lbSaverId);
            this.panStatus.Controls.Add(this.lbRepoPath);
            this.panStatus.Location = new System.Drawing.Point(12, 325);
            this.panStatus.Name = "panStatus";
            this.panStatus.Size = new System.Drawing.Size(720, 84);
            this.panStatus.TabIndex = 4;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(122, 58);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 23);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.Location = new System.Drawing.Point(15, 58);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(101, 23);
            this.btnOpenFolder.TabIndex = 11;
            this.btnOpenFolder.Text = "Відкрити папку";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // lbSaverId
            // 
            this.lbSaverId.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSaverId.Location = new System.Drawing.Point(12, 28);
            this.lbSaverId.Name = "lbSaverId";
            this.lbSaverId.Size = new System.Drawing.Size(190, 19);
            this.lbSaverId.TabIndex = 4;
            this.lbSaverId.Text = "label2";
            this.lbSaverId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbRepoPath
            // 
            this.lbRepoPath.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRepoPath.Location = new System.Drawing.Point(12, 9);
            this.lbRepoPath.Name = "lbRepoPath";
            this.lbRepoPath.Size = new System.Drawing.Size(190, 19);
            this.lbRepoPath.TabIndex = 3;
            this.lbRepoPath.Text = "lbTitle";
            this.lbRepoPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmDocuments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 415);
            this.Controls.Add(this.panStatus);
            this.Controls.Add(this.gboxList);
            this.Controls.Add(this.gboxNew);
            this.Controls.Add(this.panTop);
            this.Name = "frmDocuments";
            this.Text = "frmDocuments";
            this.Load += new System.EventHandler(this.frmDocuments_Load);
            this.panTop.ResumeLayout(false);
            this.gboxNew.ResumeLayout(false);
            this.gboxNew.PerformLayout();
            this.gboxList.ResumeLayout(false);
            this.panStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gboxNew;
        private System.Windows.Forms.Label lbDocText;
        private System.Windows.Forms.Label lbDocName;
        private System.Windows.Forms.TextBox tboxDocText;
        private System.Windows.Forms.TextBox tboxDocName;
        private System.Windows.Forms.Button btnSaveDoc;
        private System.Windows.Forms.GroupBox gboxList;
        private System.Windows.Forms.ListBox lboxDocs;
        private System.Windows.Forms.Button btnRefreshList;
        private System.Windows.Forms.Button btnLoadDoc;
        private System.Windows.Forms.Panel panStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Label lbSaverId;
        private System.Windows.Forms.Label lbRepoPath;
    }
}