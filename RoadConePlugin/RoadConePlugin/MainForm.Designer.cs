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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.mountingHoleDiameterTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.mountingHolesCheckBox = new System.Windows.Forms.CheckBox();
            this.baseShapeComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.conePreviewPictureBox)).BeginInit();
            this.warningsGroupBox.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buildButton
            // 
            this.buildButton.Location = new System.Drawing.Point(219, 222);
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
            this.baseWidthLabel.Location = new System.Drawing.Point(100, 7);
            this.baseWidthLabel.Name = "baseWidthLabel";
            this.baseWidthLabel.Size = new System.Drawing.Size(113, 13);
            this.baseWidthLabel.TabIndex = 1;
            this.baseWidthLabel.Text = "Ширина основания А";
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
            this.conePreviewPictureBox.Size = new System.Drawing.Size(394, 387);
            this.conePreviewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.conePreviewPictureBox.TabIndex = 19;
            this.conePreviewPictureBox.TabStop = false;
            // 
            // warningsGroupBox
            // 
            this.warningsGroupBox.Controls.Add(this.warningsLabel);
            this.warningsGroupBox.Location = new System.Drawing.Point(13, 242);
            this.warningsGroupBox.Name = "warningsGroupBox";
            this.warningsGroupBox.Size = new System.Drawing.Size(411, 149);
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.mountingHoleDiameterTextBox);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.mountingHolesCheckBox);
            this.groupBox1.Controls.Add(this.baseShapeComboBox);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(17, 132);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(405, 87);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Дополнительная функциональность";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(283, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "от 6 до 20 мм";
            // 
            // mountingHoleDiameterTextBox
            // 
            this.mountingHoleDiameterTextBox.Location = new System.Drawing.Point(202, 60);
            this.mountingHoleDiameterTextBox.Name = "mountingHoleDiameterTextBox";
            this.mountingHoleDiameterTextBox.Size = new System.Drawing.Size(75, 20);
            this.mountingHoleDiameterTextBox.TabIndex = 4;
            this.mountingHoleDiameterTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(76, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Диаметр отверстий d:";
            // 
            // mountingHolesCheckBox
            // 
            this.mountingHolesCheckBox.AutoSize = true;
            this.mountingHolesCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.mountingHolesCheckBox.Location = new System.Drawing.Point(36, 42);
            this.mountingHolesCheckBox.Name = "mountingHolesCheckBox";
            this.mountingHolesCheckBox.Size = new System.Drawing.Size(241, 17);
            this.mountingHolesCheckBox.TabIndex = 2;
            this.mountingHolesCheckBox.Text = "Крепёжные отверстия и скругление углов";
            this.mountingHolesCheckBox.UseVisualStyleBackColor = true;
            this.mountingHolesCheckBox.CheckedChanged += new System.EventHandler(this.MountingHolesCheckBox_CheckedChanged);
            // 
            // baseShapeComboBox
            // 
            this.baseShapeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.baseShapeComboBox.FormattingEnabled = true;
            this.baseShapeComboBox.Items.AddRange(new object[] {
            "квадратное",
            "восьмигранное",
            "круглое"});
            this.baseShapeComboBox.Location = new System.Drawing.Point(202, 18);
            this.baseShapeComboBox.Name = "baseShapeComboBox";
            this.baseShapeComboBox.Size = new System.Drawing.Size(157, 21);
            this.baseShapeComboBox.TabIndex = 1;
            this.baseShapeComboBox.SelectedIndexChanged += new System.EventHandler(this.BaseShapeComboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(95, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Форма основания";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(826, 403);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buildButton);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Дорожный конус";
            ((System.ComponentModel.ISupportInitialize)(this.conePreviewPictureBox)).EndInit();
            this.warningsGroupBox.ResumeLayout(false);
            this.warningsGroupBox.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox baseShapeComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox mountingHolesCheckBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox mountingHoleDiameterTextBox;
    }
}
