namespace Singleton
{
    partial class frmMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panTop = new System.Windows.Forms.Panel();
            this.lbTitle = new System.Windows.Forms.Label();
            this.panMiddle = new System.Windows.Forms.Panel();
            this.gboxDb = new System.Windows.Forms.GroupBox();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lbDbState = new System.Windows.Forms.Label();
            this.gboxResult = new System.Windows.Forms.GroupBox();
            this.lbUnitValue = new System.Windows.Forms.Label();
            this.lbUnitCaption = new System.Windows.Forms.Label();
            this.lbTotalValue = new System.Windows.Forms.Label();
            this.lbTotalCaption = new System.Windows.Forms.Label();
            this.gboxInput = new System.Windows.Forms.GroupBox();
            this.nudOverhead = new System.Windows.Forms.NumericUpDown();
            this.nudLabor = new System.Windows.Forms.NumericUpDown();
            this.nudMaterials = new System.Windows.Forms.NumericUpDown();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.tboxProduct = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOpenDocs = new System.Windows.Forms.Button();
            this.btnOpenLog = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCalc = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbSaverId = new System.Windows.Forms.Label();
            this.lbLoggerId = new System.Windows.Forms.Label();
            this.lbDbId = new System.Windows.Forms.Label();
            this.panTop.SuspendLayout();
            this.panMiddle.SuspendLayout();
            this.gboxDb.SuspendLayout();
            this.gboxResult.SuspendLayout();
            this.gboxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOverhead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaterials)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panTop
            // 
            this.panTop.Controls.Add(this.lbTitle);
            this.panTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTop.Location = new System.Drawing.Point(0, 0);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(884, 50);
            this.panTop.TabIndex = 0;
            // 
            // lbTitle
            // 
            this.lbTitle.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.Location = new System.Drawing.Point(12, 18);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(823, 19);
            this.lbTitle.TabIndex = 0;
            this.lbTitle.Text = "Розрахунок собівартості продукції";
            this.lbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panMiddle
            // 
            this.panMiddle.Controls.Add(this.gboxDb);
            this.panMiddle.Controls.Add(this.gboxResult);
            this.panMiddle.Controls.Add(this.gboxInput);
            this.panMiddle.Location = new System.Drawing.Point(0, 56);
            this.panMiddle.Name = "panMiddle";
            this.panMiddle.Size = new System.Drawing.Size(884, 218);
            this.panMiddle.TabIndex = 1;
            // 
            // gboxDb
            // 
            this.gboxDb.Controls.Add(this.btnDisconnect);
            this.gboxDb.Controls.Add(this.btnConnect);
            this.gboxDb.Controls.Add(this.lbDbState);
            this.gboxDb.Location = new System.Drawing.Point(499, 126);
            this.gboxDb.Name = "gboxDb";
            this.gboxDb.Size = new System.Drawing.Size(373, 89);
            this.gboxDb.TabIndex = 2;
            this.gboxDb.TabStop = false;
            this.gboxDb.Text = "Вхідні дані";
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(103, 19);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(88, 23);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "Відключитись";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(9, 19);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(88, 23);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Підключитись";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lbDbState
            // 
            this.lbDbState.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDbState.Location = new System.Drawing.Point(6, 67);
            this.lbDbState.Name = "lbDbState";
            this.lbDbState.Size = new System.Drawing.Size(169, 19);
            this.lbDbState.TabIndex = 2;
            this.lbDbState.Text = "Стан: підключено";
            this.lbDbState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gboxResult
            // 
            this.gboxResult.Controls.Add(this.lbUnitValue);
            this.gboxResult.Controls.Add(this.lbUnitCaption);
            this.gboxResult.Controls.Add(this.lbTotalValue);
            this.gboxResult.Controls.Add(this.lbTotalCaption);
            this.gboxResult.Location = new System.Drawing.Point(499, 3);
            this.gboxResult.Name = "gboxResult";
            this.gboxResult.Size = new System.Drawing.Size(373, 114);
            this.gboxResult.TabIndex = 1;
            this.gboxResult.TabStop = false;
            this.gboxResult.Text = "Вхідні дані";
            // 
            // lbUnitValue
            // 
            this.lbUnitValue.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUnitValue.Location = new System.Drawing.Point(204, 41);
            this.lbUnitValue.Name = "lbUnitValue";
            this.lbUnitValue.Size = new System.Drawing.Size(169, 19);
            this.lbUnitValue.TabIndex = 4;
            this.lbUnitValue.Text = "388,00 грн";
            this.lbUnitValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbUnitCaption
            // 
            this.lbUnitCaption.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUnitCaption.Location = new System.Drawing.Point(204, 16);
            this.lbUnitCaption.Name = "lbUnitCaption";
            this.lbUnitCaption.Size = new System.Drawing.Size(169, 19);
            this.lbUnitCaption.TabIndex = 3;
            this.lbUnitCaption.Text = "Собівартість одиниці:";
            this.lbUnitCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTotalValue
            // 
            this.lbTotalValue.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalValue.Location = new System.Drawing.Point(6, 44);
            this.lbTotalValue.Name = "lbTotalValue";
            this.lbTotalValue.Size = new System.Drawing.Size(169, 19);
            this.lbTotalValue.TabIndex = 2;
            this.lbTotalValue.Text = "38 800,00 грн";
            this.lbTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTotalCaption
            // 
            this.lbTotalCaption.Font = new System.Drawing.Font("Roboto", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalCaption.Location = new System.Drawing.Point(6, 16);
            this.lbTotalCaption.Name = "lbTotalCaption";
            this.lbTotalCaption.Size = new System.Drawing.Size(169, 19);
            this.lbTotalCaption.TabIndex = 1;
            this.lbTotalCaption.Text = "Повна собівартість:";
            this.lbTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gboxInput
            // 
            this.gboxInput.Controls.Add(this.nudOverhead);
            this.gboxInput.Controls.Add(this.nudLabor);
            this.gboxInput.Controls.Add(this.nudMaterials);
            this.gboxInput.Controls.Add(this.nudQuantity);
            this.gboxInput.Controls.Add(this.tboxProduct);
            this.gboxInput.Controls.Add(this.label5);
            this.gboxInput.Controls.Add(this.label4);
            this.gboxInput.Controls.Add(this.label3);
            this.gboxInput.Controls.Add(this.label2);
            this.gboxInput.Controls.Add(this.label1);
            this.gboxInput.Location = new System.Drawing.Point(3, 3);
            this.gboxInput.Name = "gboxInput";
            this.gboxInput.Size = new System.Drawing.Size(490, 212);
            this.gboxInput.TabIndex = 0;
            this.gboxInput.TabStop = false;
            this.gboxInput.Text = "Вхідні дані";
            // 
            // nudOverhead
            // 
            this.nudOverhead.Location = new System.Drawing.Point(213, 154);
            this.nudOverhead.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudOverhead.Name = "nudOverhead";
            this.nudOverhead.Size = new System.Drawing.Size(167, 20);
            this.nudOverhead.TabIndex = 10;
            // 
            // nudLabor
            // 
            this.nudLabor.Location = new System.Drawing.Point(213, 123);
            this.nudLabor.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudLabor.Name = "nudLabor";
            this.nudLabor.Size = new System.Drawing.Size(167, 20);
            this.nudLabor.TabIndex = 9;
            // 
            // nudMaterials
            // 
            this.nudMaterials.Location = new System.Drawing.Point(213, 94);
            this.nudMaterials.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudMaterials.Name = "nudMaterials";
            this.nudMaterials.Size = new System.Drawing.Size(167, 20);
            this.nudMaterials.TabIndex = 8;
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(213, 66);
            this.nudQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(167, 20);
            this.nudQuantity.TabIndex = 7;
            // 
            // tboxProduct
            // 
            this.tboxProduct.Location = new System.Drawing.Point(213, 37);
            this.tboxProduct.Name = "tboxProduct";
            this.tboxProduct.Size = new System.Drawing.Size(167, 20);
            this.tboxProduct.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 19);
            this.label5.TabIndex = 5;
            this.label5.Text = "Накладні, % від зарплати";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(190, 19);
            this.label4.TabIndex = 4;
            this.label4.Text = "Зарплата, грн";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "Матеріали, грн";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Кількість, шт";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Назва виробу";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(3, 277);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(881, 150);
            this.dgvProducts.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnOpenDocs);
            this.panel1.Controls.Add(this.btnOpenLog);
            this.panel1.Controls.Add(this.btnCheck);
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btnCalc);
            this.panel1.Location = new System.Drawing.Point(3, 433);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(881, 59);
            this.panel1.TabIndex = 3;
            // 
            // btnOpenDocs
            // 
            this.btnOpenDocs.Location = new System.Drawing.Point(642, 19);
            this.btnOpenDocs.Name = "btnOpenDocs";
            this.btnOpenDocs.Size = new System.Drawing.Size(88, 23);
            this.btnOpenDocs.TabIndex = 10;
            this.btnOpenDocs.Text = "Документи";
            this.btnOpenDocs.UseVisualStyleBackColor = true;
            this.btnOpenDocs.Click += new System.EventHandler(this.btnOpenDocs_Click);
            // 
            // btnOpenLog
            // 
            this.btnOpenLog.Location = new System.Drawing.Point(534, 19);
            this.btnOpenLog.Name = "btnOpenLog";
            this.btnOpenLog.Size = new System.Drawing.Size(88, 23);
            this.btnOpenLog.TabIndex = 9;
            this.btnOpenLog.Text = "Журнал";
            this.btnOpenLog.UseVisualStyleBackColor = true;
            this.btnOpenLog.Click += new System.EventHandler(this.btnOpenLog_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(429, 19);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(88, 23);
            this.btnCheck.TabIndex = 8;
            this.btnCheck.Text = "Перевірка Singleton";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(320, 19);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(88, 23);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Звіт у файл";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(213, 19);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Видалити вибраний";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(108, 19);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 23);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Зберегти в БД";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(9, 19);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(88, 23);
            this.btnCalc.TabIndex = 4;
            this.btnCalc.Text = "Розрахувати";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lbSaverId);
            this.panel2.Controls.Add(this.lbLoggerId);
            this.panel2.Controls.Add(this.lbDbId);
            this.panel2.Location = new System.Drawing.Point(3, 498);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(881, 60);
            this.panel2.TabIndex = 4;
            // 
            // lbSaverId
            // 
            this.lbSaverId.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSaverId.Location = new System.Drawing.Point(453, 35);
            this.lbSaverId.Name = "lbSaverId";
            this.lbSaverId.Size = new System.Drawing.Size(169, 19);
            this.lbSaverId.TabIndex = 5;
            this.lbSaverId.Text = "DocumentSaver: #1037";
            this.lbSaverId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbLoggerId
            // 
            this.lbLoggerId.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLoggerId.Location = new System.Drawing.Point(210, 35);
            this.lbLoggerId.Name = "lbLoggerId";
            this.lbLoggerId.Size = new System.Drawing.Size(169, 19);
            this.lbLoggerId.TabIndex = 4;
            this.lbLoggerId.Text = "Logger: #8812";
            this.lbLoggerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbDbId
            // 
            this.lbDbId.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDbId.Location = new System.Drawing.Point(6, 35);
            this.lbDbId.Name = "lbDbId";
            this.lbDbId.Size = new System.Drawing.Size(169, 19);
            this.lbDbId.TabIndex = 3;
            this.lbDbId.Text = "dbManager: #4521";
            this.lbDbId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.panMiddle);
            this.Controls.Add(this.panTop);
            this.Name = "frmMain";
            this.Text = "Розрахунок собівартості продукції";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.panTop.ResumeLayout(false);
            this.panMiddle.ResumeLayout(false);
            this.gboxDb.ResumeLayout(false);
            this.gboxResult.ResumeLayout(false);
            this.gboxInput.ResumeLayout(false);
            this.gboxInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOverhead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaterials)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Panel panMiddle;
        private System.Windows.Forms.GroupBox gboxInput;
        private System.Windows.Forms.TextBox tboxProduct;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudOverhead;
        private System.Windows.Forms.NumericUpDown nudLabor;
        private System.Windows.Forms.NumericUpDown nudMaterials;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lbUnitValue;
        private System.Windows.Forms.GroupBox gboxResult;
        private System.Windows.Forms.Label lbUnitCaption;
        private System.Windows.Forms.Label lbTotalValue;
        private System.Windows.Forms.Label lbTotalCaption;
        private System.Windows.Forms.GroupBox gboxDb;
        private System.Windows.Forms.Label lbDbState;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOpenDocs;
        private System.Windows.Forms.Button btnOpenLog;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbSaverId;
        private System.Windows.Forms.Label lbLoggerId;
        private System.Windows.Forms.Label lbDbId;
    }
}

