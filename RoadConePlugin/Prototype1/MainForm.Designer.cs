namespace RoadConePlugin
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.buildButton = new System.Windows.Forms.Button();
            this.baseWidthLabel = new System.Windows.Forms.Label();
            this.coneDiameterLabel = new System.Windows.Forms.Label();
            this.baseThicknessLabel = new System.Windows.Forms.Label();
            this.coneHeightLabel = new System.Windows.Forms.Label();
            this.slopeAngleLabel = new System.Windows.Forms.Label();
            this.wallThicknessLabel = new System.Windows.Forms.Label();
            this.baseWidthRangeLabel = new System.Windows.Forms.Label();
            this.coneDiameterRangeLabel = new System.Windows.Forms.Label();
            this.baseThicknessRangeLabel = new System.Windows.Forms.Label();
            this.coneHeightRangeLabel = new System.Windows.Forms.Label();
            this.baseWidthTextBox = new System.Windows.Forms.TextBox();
            this.coneDiameterTextBox = new System.Windows.Forms.TextBox();
            this.baseThicknessTextBox = new System.Windows.Forms.TextBox();
            this.coneHeightTextBox = new System.Windows.Forms.TextBox();
            this.slopeAngleTextBox = new System.Windows.Forms.TextBox();
            this.wallThicknessTextBox = new System.Windows.Forms.TextBox();
            this.slopeAngleRangeLabel = new System.Windows.Forms.Label();
            this.wallThicknessRangeLabel = new System.Windows.Forms.Label();
            this.conePreviewPictureBox = new System.Windows.Forms.PictureBox();
            this.warningsGroupBox = new System.Windows.Forms.GroupBox();
            this.warningsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.conePreviewPictureBox)).BeginInit();
            this.warningsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // buildButton
            // 
            this.buildButton.Location = new System.Drawing.Point(219, 135);
            this.buildButton.Name = "buildButton";
            this.buildButton.Size = new System.Drawing.Size(75, 23);
            this.buildButton.TabIndex = 0;
            this.buildButton.Text = "Построить";
            this.buildButton.UseVisualStyleBackColor = true;
            this.buildButton.Click += new System.EventHandler(this.BuildButton_Click);
            // 
            // baseWidthLabel
            // 
            this.baseWidthLabel.AutoSize = true;
            this.baseWidthLabel.Location = new System.Drawing.Point(33, 7);
            this.baseWidthLabel.Name = "baseWidthLabel";
            this.baseWidthLabel.Size = new System.Drawing.Size(180, 13);
            this.baseWidthLabel.TabIndex = 1;
            this.baseWidthLabel.Text = "Ширина квадратного основания А";
            // 
            // coneDiameterLabel
            // 
            this.coneDiameterLabel.AutoSize = true;
            this.coneDiameterLabel.Location = new System.Drawing.Point(8, 28);
            this.coneDiameterLabel.Name = "coneDiameterLabel";
            this.coneDiameterLabel.Size = new System.Drawing.Size(205, 13);
            this.coneDiameterLabel.TabIndex = 2;
            this.coneDiameterLabel.Text = "Диаметр нижнего основания конуса D";
            // 
            // baseThicknessLabel
            // 
            this.baseThicknessLabel.AutoSize = true;
            this.baseThicknessLabel.Location = new System.Drawing.Point(93, 49);
            this.baseThicknessLabel.Name = "baseThicknessLabel";
            this.baseThicknessLabel.Size = new System.Drawing.Size(120, 13);
            this.baseThicknessLabel.TabIndex = 3;
            this.baseThicknessLabel.Text = "Толщина основания T";
            // 
            // coneHeightLabel
            // 
            this.coneHeightLabel.AutoSize = true;
            this.coneHeightLabel.Location = new System.Drawing.Point(119, 70);
            this.coneHeightLabel.Name = "coneHeightLabel";
            this.coneHeightLabel.Size = new System.Drawing.Size(94, 13);
            this.coneHeightLabel.TabIndex = 4;
            this.coneHeightLabel.Text = "Высота конуса H";
            // 
            // slopeAngleLabel
            // 
            this.slopeAngleLabel.AutoSize = true;
            this.slopeAngleLabel.Location = new System.Drawing.Point(75, 91);
            this.slopeAngleLabel.Name = "slopeAngleLabel";
            this.slopeAngleLabel.Size = new System.Drawing.Size(138, 13);
            this.slopeAngleLabel.TabIndex = 5;
            this.slopeAngleLabel.Text = "Угол уклона конуса Alpha";
            // 
            // wallThicknessLabel
            // 
            this.wallThicknessLabel.AutoSize = true;
            this.wallThicknessLabel.Location = new System.Drawing.Point(112, 112);
            this.wallThicknessLabel.Name = "wallThicknessLabel";
            this.wallThicknessLabel.Size = new System.Drawing.Size(101, 13);
            this.wallThicknessLabel.TabIndex = 6;
            this.wallThicknessLabel.Text = "Толщина стенки S";
            // 
            // baseWidthRangeLabel
            // 
            this.baseWidthRangeLabel.AutoSize = true;
            this.baseWidthRangeLabel.Location = new System.Drawing.Point(300, 7);
            this.baseWidthRangeLabel.Name = "baseWidthRangeLabel";
            this.baseWidthRangeLabel.Size = new System.Drawing.Size(94, 13);
            this.baseWidthRangeLabel.TabIndex = 7;
            this.baseWidthRangeLabel.Text = "от 200 до 600 мм";
            // 
            // coneDiameterRangeLabel
            // 
            this.coneDiameterRangeLabel.AutoSize = true;
            this.coneDiameterRangeLabel.Location = new System.Drawing.Point(300, 28);
            this.coneDiameterRangeLabel.Name = "coneDiameterRangeLabel";
            this.coneDiameterRangeLabel.Size = new System.Drawing.Size(94, 13);
            this.coneDiameterRangeLabel.TabIndex = 8;
            this.coneDiameterRangeLabel.Text = "от 150 до 400 мм";
            // 
            // baseThicknessRangeLabel
            // 
            this.baseThicknessRangeLabel.AutoSize = true;
            this.baseThicknessRangeLabel.Location = new System.Drawing.Point(300, 49);
            this.baseThicknessRangeLabel.Name = "baseThicknessRangeLabel";
            this.baseThicknessRangeLabel.Size = new System.Drawing.Size(82, 13);
            this.baseThicknessRangeLabel.TabIndex = 9;
            this.baseThicknessRangeLabel.Text = "от 10 до 50 мм";
            // 
            // coneHeightRangeLabel
            // 
            this.coneHeightRangeLabel.AutoSize = true;
            this.coneHeightRangeLabel.Location = new System.Drawing.Point(300, 70);
            this.coneHeightRangeLabel.Name = "coneHeightRangeLabel";
            this.coneHeightRangeLabel.Size = new System.Drawing.Size(94, 13);
            this.coneHeightRangeLabel.TabIndex = 10;
            this.coneHeightRangeLabel.Text = "от 300 до 800 мм";
            // 
            // baseWidthTextBox
            // 
            this.baseWidthTextBox.Location = new System.Drawing.Point(219, 4);
            this.baseWidthTextBox.Name = "baseWidthTextBox";
            this.baseWidthTextBox.Size = new System.Drawing.Size(75, 20);
            this.baseWidthTextBox.TabIndex = 11;
            this.baseWidthTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            // 
            // coneDiameterTextBox
            // 
            this.coneDiameterTextBox.BackColor = System.Drawing.Color.White;
            this.coneDiameterTextBox.Location = new System.Drawing.Point(219, 25);
            this.coneDiameterTextBox.Name = "coneDiameterTextBox";
            this.coneDiameterTextBox.Size = new System.Drawing.Size(75, 20);
            this.coneDiameterTextBox.TabIndex = 12;
            this.coneDiameterTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            // 
            // baseThicknessTextBox
            // 
            this.baseThicknessTextBox.Location = new System.Drawing.Point(219, 46);
            this.baseThicknessTextBox.Name = "baseThicknessTextBox";
            this.baseThicknessTextBox.Size = new System.Drawing.Size(75, 20);
            this.baseThicknessTextBox.TabIndex = 13;
            this.baseThicknessTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            // 
            // coneHeightTextBox
            // 
            this.coneHeightTextBox.BackColor = System.Drawing.Color.White;
            this.coneHeightTextBox.Location = new System.Drawing.Point(219, 67);
            this.coneHeightTextBox.Name = "coneHeightTextBox";
            this.coneHeightTextBox.Size = new System.Drawing.Size(75, 20);
            this.coneHeightTextBox.TabIndex = 14;
            this.coneHeightTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            // 
            // slopeAngleTextBox
            //
            this.slopeAngleTextBox.Location = new System.Drawing.Point(219, 88);
            this.slopeAngleTextBox.Name = "slopeAngleTextBox";
            this.slopeAngleTextBox.Size = new System.Drawing.Size(75, 20);
            this.slopeAngleTextBox.TabIndex = 15;
            this.slopeAngleTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // wallThicknessTextBox
            //
            this.wallThicknessTextBox.Location = new System.Drawing.Point(219, 109);
            this.wallThicknessTextBox.Name = "wallThicknessTextBox";
            this.wallThicknessTextBox.Size = new System.Drawing.Size(75, 20);
            this.wallThicknessTextBox.TabIndex = 16;
            this.wallThicknessTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // slopeAngleRangeLabel
            //
            this.slopeAngleRangeLabel.AutoSize = true;
            this.slopeAngleRangeLabel.Location = new System.Drawing.Point(300, 91);
            this.slopeAngleRangeLabel.Name = "slopeAngleRangeLabel";
            this.slopeAngleRangeLabel.Size = new System.Drawing.Size(124, 13);
            this.slopeAngleRangeLabel.TabIndex = 17;
            this.slopeAngleRangeLabel.Text = "от 7,5 до 12,5 градусов";
            //
            // wallThicknessRangeLabel
            //
            this.wallThicknessRangeLabel.AutoSize = true;
            this.wallThicknessRangeLabel.Location = new System.Drawing.Point(300, 112);
            this.wallThicknessRangeLabel.Name = "wallThicknessRangeLabel";
            this.wallThicknessRangeLabel.Size = new System.Drawing.Size(76, 13);
            this.wallThicknessRangeLabel.TabIndex = 18;
            this.wallThicknessRangeLabel.Text = "от 2 до 10 мм";
            //
            // conePreviewPictureBox
            //
            this.conePreviewPictureBox.Image = global::RoadConePlugin.Properties.Resources.модель_дорожного_конуса;
            this.conePreviewPictureBox.Location = new System.Drawing.Point(430, 4);
            this.conePreviewPictureBox.Name = "conePreviewPictureBox";
            this.conePreviewPictureBox.Size = new System.Drawing.Size(319, 310);
            this.conePreviewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.conePreviewPictureBox.TabIndex = 19;
            this.conePreviewPictureBox.TabStop = false;
            //
            // warningsGroupBox
            //
            this.warningsGroupBox.Controls.Add(this.warningsLabel);
            this.warningsGroupBox.Location = new System.Drawing.Point(13, 174);
            this.warningsGroupBox.Name = "warningsGroupBox";
            this.warningsGroupBox.Size = new System.Drawing.Size(411, 140);
            this.warningsGroupBox.TabIndex = 20;
            this.warningsGroupBox.TabStop = false;
            this.warningsGroupBox.Text = "Предупреждения";
            //
            // warningsLabel
            //
            this.warningsLabel.AutoSize = true;
            this.warningsLabel.ForeColor = System.Drawing.Color.DarkRed;
            this.warningsLabel.Location = new System.Drawing.Point(6, 16);
            this.warningsLabel.MaximumSize = new System.Drawing.Size(398, 120);
            this.warningsLabel.Name = "warningsLabel";
            this.warningsLabel.Size = new System.Drawing.Size(0, 13);
            this.warningsLabel.TabIndex = 0;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(756, 323);
            this.Controls.Add(this.warningsGroupBox);
            this.Controls.Add(this.conePreviewPictureBox);
            this.Controls.Add(this.wallThicknessRangeLabel);
            this.Controls.Add(this.slopeAngleRangeLabel);
            this.Controls.Add(this.wallThicknessTextBox);
            this.Controls.Add(this.slopeAngleTextBox);
            this.Controls.Add(this.coneHeightTextBox);
            this.Controls.Add(this.baseThicknessTextBox);
            this.Controls.Add(this.coneDiameterTextBox);
            this.Controls.Add(this.baseWidthTextBox);
            this.Controls.Add(this.coneHeightRangeLabel);
            this.Controls.Add(this.baseThicknessRangeLabel);
            this.Controls.Add(this.coneDiameterRangeLabel);
            this.Controls.Add(this.baseWidthRangeLabel);
            this.Controls.Add(this.wallThicknessLabel);
            this.Controls.Add(this.slopeAngleLabel);
            this.Controls.Add(this.coneHeightLabel);
            this.Controls.Add(this.baseThicknessLabel);
            this.Controls.Add(this.coneDiameterLabel);
            this.Controls.Add(this.baseWidthLabel);
            this.Controls.Add(this.buildButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Дорожный конус";
            ((System.ComponentModel.ISupportInitialize)(this.conePreviewPictureBox)).EndInit();
            this.warningsGroupBox.ResumeLayout(false);
            this.warningsGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button buildButton;
        private System.Windows.Forms.Label baseWidthLabel;
        private System.Windows.Forms.Label coneDiameterLabel;
        private System.Windows.Forms.Label baseThicknessLabel;
        private System.Windows.Forms.Label coneHeightLabel;
        private System.Windows.Forms.Label slopeAngleLabel;
        private System.Windows.Forms.Label wallThicknessLabel;
        private System.Windows.Forms.Label baseWidthRangeLabel;
        private System.Windows.Forms.Label coneDiameterRangeLabel;
        private System.Windows.Forms.Label baseThicknessRangeLabel;
        private System.Windows.Forms.Label coneHeightRangeLabel;
        private System.Windows.Forms.TextBox baseWidthTextBox;
        private System.Windows.Forms.TextBox coneDiameterTextBox;
        private System.Windows.Forms.TextBox baseThicknessTextBox;
        private System.Windows.Forms.TextBox coneHeightTextBox;
        private System.Windows.Forms.TextBox slopeAngleTextBox;
        private System.Windows.Forms.TextBox wallThicknessTextBox;
        private System.Windows.Forms.Label slopeAngleRangeLabel;
        private System.Windows.Forms.Label wallThicknessRangeLabel;
        private System.Windows.Forms.PictureBox conePreviewPictureBox;
        private System.Windows.Forms.GroupBox warningsGroupBox;
        private System.Windows.Forms.Label warningsLabel;
    }
}
