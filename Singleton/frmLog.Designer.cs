namespace Singleton
{
    partial class frmLog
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
            this.lbFilePath = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tboxLog = new System.Windows.Forms.TextBox();
            this.panStatus = new System.Windows.Forms.Panel();
            this.lbSaverId = new System.Windows.Forms.Label();
            this.lbLoggerId = new System.Windows.Forms.Label();
            this.panButtons = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panTop.SuspendLayout();
            this.panStatus.SuspendLayout();
            this.panButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panTop
            // 
            this.panTop.Controls.Add(this.lbFilePath);
            this.panTop.Controls.Add(this.label1);
            this.panTop.Location = new System.Drawing.Point(12, 12);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(720, 69);
            this.panTop.TabIndex = 0;
            // 
            // lbFilePath
            // 
            this.lbFilePath.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFilePath.Location = new System.Drawing.Point(12, 28);
            this.lbFilePath.Name = "lbFilePath";
            this.lbFilePath.Size = new System.Drawing.Size(190, 19);
            this.lbFilePath.TabIndex = 4;
            this.lbFilePath.Text = "Файл: ...\\Repository\\actions.log";
            this.lbFilePath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Журнал дій (Logger)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tboxLog
            // 
            this.tboxLog.Location = new System.Drawing.Point(12, 87);
            this.tboxLog.Multiline = true;
            this.tboxLog.Name = "tboxLog";
            this.tboxLog.ReadOnly = true;
            this.tboxLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tboxLog.Size = new System.Drawing.Size(720, 257);
            this.tboxLog.TabIndex = 1;
            this.tboxLog.WordWrap = false;
            // 
            // panStatus
            // 
            this.panStatus.Controls.Add(this.lbSaverId);
            this.panStatus.Controls.Add(this.lbLoggerId);
            this.panStatus.Location = new System.Drawing.Point(12, 407);
            this.panStatus.Name = "panStatus";
            this.panStatus.Size = new System.Drawing.Size(720, 51);
            this.panStatus.TabIndex = 2;
            // 
            // lbSaverId
            // 
            this.lbSaverId.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSaverId.Location = new System.Drawing.Point(12, 28);
            this.lbSaverId.Name = "lbSaverId";
            this.lbSaverId.Size = new System.Drawing.Size(190, 19);
            this.lbSaverId.TabIndex = 4;
            this.lbSaverId.Text = "DocumentSaver: #1037";
            this.lbSaverId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbLoggerId
            // 
            this.lbLoggerId.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLoggerId.Location = new System.Drawing.Point(12, 9);
            this.lbLoggerId.Name = "lbLoggerId";
            this.lbLoggerId.Size = new System.Drawing.Size(190, 19);
            this.lbLoggerId.TabIndex = 3;
            this.lbLoggerId.Text = "Logger: #8812";
            this.lbLoggerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panButtons
            // 
            this.panButtons.Controls.Add(this.btnClose);
            this.panButtons.Controls.Add(this.btnClear);
            this.panButtons.Controls.Add(this.btnRefresh);
            this.panButtons.Location = new System.Drawing.Point(12, 350);
            this.panButtons.Name = "panButtons";
            this.panButtons.Size = new System.Drawing.Size(720, 51);
            this.panButtons.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(219, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 23);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(114, 16);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(88, 23);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Очистити журнал";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(15, 16);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(88, 23);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // frmLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 461);
            this.Controls.Add(this.panButtons);
            this.Controls.Add(this.panStatus);
            this.Controls.Add(this.tboxLog);
            this.Controls.Add(this.panTop);
            this.Name = "frmLog";
            this.Text = "frmLog";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmLog_FormClosed);
            this.Load += new System.EventHandler(this.frmLog_Load);
            this.panTop.ResumeLayout(false);
            this.panStatus.ResumeLayout(false);
            this.panButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.Label lbFilePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tboxLog;
        private System.Windows.Forms.Panel panStatus;
        private System.Windows.Forms.Label lbSaverId;
        private System.Windows.Forms.Label lbLoggerId;
        private System.Windows.Forms.Panel panButtons;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
    }
}