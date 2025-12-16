namespace AirlineTicketsApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnLoadTxt;
        private System.Windows.Forms.Label lblTxtInfo;
        private System.Windows.Forms.GroupBox gbTxtExample;
        private System.Windows.Forms.TextBox txtExampleTxt;

        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.Label lblJsonInfo;
        private System.Windows.Forms.GroupBox gbJsonExample;
        private System.Windows.Forms.TextBox txtExampleJson;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.ListBox listBoxPassengers;
        private System.Windows.Forms.GroupBox gbDetails;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox comboFlights;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTxt;
        private System.Windows.Forms.TabPage tabJson;
        private System.Windows.Forms.TabPage tabDisplay;

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabTxt = new System.Windows.Forms.TabPage();
            this.tabJson = new System.Windows.Forms.TabPage();
            this.tabDisplay = new System.Windows.Forms.TabPage();

            this.btnLoadTxt = new System.Windows.Forms.Button();
            this.lblTxtInfo = new System.Windows.Forms.Label();
            this.gbTxtExample = new System.Windows.Forms.GroupBox();
            this.txtExampleTxt = new System.Windows.Forms.TextBox();

            this.btnLoadJson = new System.Windows.Forms.Button();
            this.lblJsonInfo = new System.Windows.Forms.Label();
            this.gbJsonExample = new System.Windows.Forms.GroupBox();
            this.txtExampleJson = new System.Windows.Forms.TextBox();

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.listBoxPassengers = new System.Windows.Forms.ListBox();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            this.txtDetails = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblFilter = new System.Windows.Forms.Label();
            this.comboFlights = new System.Windows.Forms.ComboBox();

            this.tabControl1.SuspendLayout();
            this.tabTxt.SuspendLayout();
            this.tabJson.SuspendLayout();
            this.tabDisplay.SuspendLayout();
            this.gbTxtExample.SuspendLayout();
            this.gbJsonExample.SuspendLayout();
            this.gbDetails.SuspendLayout();
            this.SuspendLayout();

            this.tabControl1.Controls.Add(this.tabTxt);
            this.tabControl1.Controls.Add(this.tabJson);
            this.tabControl1.Controls.Add(this.tabDisplay);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(784, 561);
            this.tabControl1.TabIndex = 0;


            this.tabTxt.Controls.Add(this.btnLoadTxt);
            this.tabTxt.Controls.Add(this.lblTxtInfo);
            this.tabTxt.Controls.Add(this.gbTxtExample);
            this.tabTxt.Location = new System.Drawing.Point(4, 22);
            this.tabTxt.Name = "tabTxt";
            this.tabTxt.Padding = new System.Windows.Forms.Padding(3);
            this.tabTxt.Size = new System.Drawing.Size(776, 535);
            this.tabTxt.TabIndex = 0;
            this.tabTxt.Text = "Чтение из TXT";
            this.tabTxt.UseVisualStyleBackColor = true;

            this.btnLoadTxt.Location = new System.Drawing.Point(20, 20);
            this.btnLoadTxt.Name = "btnLoadTxt";
            this.btnLoadTxt.Size = new System.Drawing.Size(250, 40);
            this.btnLoadTxt.TabIndex = 0;
            this.btnLoadTxt.Text = "Загрузить данные из TXT файла";
            this.btnLoadTxt.UseVisualStyleBackColor = true;

            this.lblTxtInfo.AutoSize = true;
            this.lblTxtInfo.Location = new System.Drawing.Point(20, 80);
            this.lblTxtInfo.Name = "lblTxtInfo";
            this.lblTxtInfo.Size = new System.Drawing.Size(0, 13);
            this.lblTxtInfo.TabIndex = 1;


            this.gbTxtExample.Controls.Add(this.txtExampleTxt);
            this.gbTxtExample.Location = new System.Drawing.Point(20, 120);
            this.gbTxtExample.Name = "gbTxtExample";
            this.gbTxtExample.Size = new System.Drawing.Size(500, 150);
            this.gbTxtExample.TabIndex = 2;
            this.gbTxtExample.TabStop = false;
            this.gbTxtExample.Text = "Формат TXT файла:";

            this.txtExampleTxt.Location = new System.Drawing.Point(10, 20);
            this.txtExampleTxt.Multiline = true;
            this.txtExampleTxt.Name = "txtExampleTxt";
            this.txtExampleTxt.ReadOnly = true;
            this.txtExampleTxt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExampleTxt.Size = new System.Drawing.Size(480, 120);
            this.txtExampleTxt.TabIndex = 0;

            this.tabJson.Controls.Add(this.btnLoadJson);
            this.tabJson.Controls.Add(this.lblJsonInfo);
            this.tabJson.Controls.Add(this.gbJsonExample);
            this.tabJson.Location = new System.Drawing.Point(4, 22);
            this.tabJson.Name = "tabJson";
            this.tabJson.Padding = new System.Windows.Forms.Padding(3);
            this.tabJson.Size = new System.Drawing.Size(776, 535);
            this.tabJson.TabIndex = 1;
            this.tabJson.Text = "Чтение из JSON";
            this.tabJson.UseVisualStyleBackColor = true;

            this.btnLoadJson.Location = new System.Drawing.Point(20, 20);
            this.btnLoadJson.Name = "btnLoadJson";
            this.btnLoadJson.Size = new System.Drawing.Size(250, 40);
            this.btnLoadJson.TabIndex = 0;
            this.btnLoadJson.Text = "Загрузить данные из JSON файла";
            this.btnLoadJson.UseVisualStyleBackColor = true;


            this.lblJsonInfo.AutoSize = true;
            this.lblJsonInfo.Location = new System.Drawing.Point(20, 80);
            this.lblJsonInfo.Name = "lblJsonInfo";
            this.lblJsonInfo.Size = new System.Drawing.Size(0, 13);
            this.lblJsonInfo.TabIndex = 1;


            this.gbJsonExample.Controls.Add(this.txtExampleJson);
            this.gbJsonExample.Location = new System.Drawing.Point(20, 120);
            this.gbJsonExample.Name = "gbJsonExample";
            this.gbJsonExample.Size = new System.Drawing.Size(500, 150);
            this.gbJsonExample.TabIndex = 2;
            this.gbJsonExample.TabStop = false;
            this.gbJsonExample.Text = "Формат JSON файла:";


            this.txtExampleJson.Location = new System.Drawing.Point(10, 20);
            this.txtExampleJson.Multiline = true;
            this.txtExampleJson.Name = "txtExampleJson";
            this.txtExampleJson.ReadOnly = true;
            this.txtExampleJson.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExampleJson.Size = new System.Drawing.Size(480, 120);
            this.txtExampleJson.TabIndex = 0;


            this.tabDisplay.Controls.Add(this.lblTitle);
            this.tabDisplay.Controls.Add(this.lblStats);
            this.tabDisplay.Controls.Add(this.listBoxPassengers);
            this.tabDisplay.Controls.Add(this.gbDetails);
            this.tabDisplay.Controls.Add(this.btnClear);
            this.tabDisplay.Controls.Add(this.lblFilter);
            this.tabDisplay.Controls.Add(this.comboFlights);
            this.tabDisplay.Location = new System.Drawing.Point(4, 22);
            this.tabDisplay.Name = "tabDisplay";
            this.tabDisplay.Size = new System.Drawing.Size(776, 535);
            this.tabDisplay.TabIndex = 2;
            this.tabDisplay.Text = "Просмотр данных";
            this.tabDisplay.UseVisualStyleBackColor = true;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(221, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Информация о пассажирах и рейсах";

            this.lblStats.AutoSize = true;
            this.lblStats.Location = new System.Drawing.Point(20, 50);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(0, 13);
            this.lblStats.TabIndex = 1;

            this.listBoxPassengers.FormattingEnabled = true;
            this.listBoxPassengers.Location = new System.Drawing.Point(20, 80);
            this.listBoxPassengers.Name = "listBoxPassengers";
            this.listBoxPassengers.Size = new System.Drawing.Size(500, 300);
            this.listBoxPassengers.TabIndex = 2;


            this.gbDetails.Controls.Add(this.txtDetails);
            this.gbDetails.Location = new System.Drawing.Point(20, 400);
            this.gbDetails.Name = "gbDetails";
            this.gbDetails.Size = new System.Drawing.Size(500, 120);
            this.gbDetails.TabIndex = 3;
            this.gbDetails.TabStop = false;
            this.gbDetails.Text = "Детальная информация о пассажире";

            this.txtDetails.Location = new System.Drawing.Point(10, 20);
            this.txtDetails.Multiline = true;
            this.txtDetails.Name = "txtDetails";
            this.txtDetails.ReadOnly = true;
            this.txtDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetails.Size = new System.Drawing.Size(480, 90);
            this.txtDetails.TabIndex = 0;


            this.btnClear.Location = new System.Drawing.Point(540, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить все данные";
            this.btnClear.UseVisualStyleBackColor = true;

            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(540, 80);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(89, 13);
            this.lblFilter.TabIndex = 5;
            this.lblFilter.Text = "Фильтр по рейсам:";

            this.comboFlights.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFlights.FormattingEnabled = true;
            this.comboFlights.Location = new System.Drawing.Point(540, 100);
            this.comboFlights.Name = "comboFlights";
            this.comboFlights.Size = new System.Drawing.Size(200, 21);
            this.comboFlights.TabIndex = 6;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "MainForm";

            this.tabControl1.ResumeLayout(false);
            this.tabTxt.ResumeLayout(false);
            this.tabTxt.PerformLayout();
            this.tabJson.ResumeLayout(false);
            this.tabJson.PerformLayout();
            this.tabDisplay.ResumeLayout(false);
            this.tabDisplay.PerformLayout();
            this.gbTxtExample.ResumeLayout(false);
            this.gbTxtExample.PerformLayout();
            this.gbJsonExample.ResumeLayout(false);
            this.gbJsonExample.PerformLayout();
            this.gbDetails.ResumeLayout(false);
            this.gbDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
