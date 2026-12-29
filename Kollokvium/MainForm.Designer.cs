namespace Kollokvium
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewLessons = new DataGridView();
            comboBoxDay = new ComboBox();
            textBoxLabel = new TextBox();
            textBoxNumber = new TextBox();
            textBoxGroup = new TextBox();
            buttonAdd = new Button();
            buttonSave = new Button();
            buttonLoad = new Button();
            buttonQuery1 = new Button();
            buttonQuery2 = new Button();
            buttonQuery3 = new Button();
            textBoxWeek = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLessons).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewLessons
            // 
            dataGridViewLessons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLessons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLessons.Location = new Point(208, 107);
            dataGridViewLessons.Name = "dataGridViewLessons";
            dataGridViewLessons.Size = new Size(401, 193);
            dataGridViewLessons.TabIndex = 0;
            // 
            // comboBoxDay
            // 
            comboBoxDay.FormattingEnabled = true;
            comboBoxDay.Location = new Point(12, 219);
            comboBoxDay.Name = "comboBoxDay";
            comboBoxDay.Size = new Size(121, 23);
            comboBoxDay.TabIndex = 1;
            // 
            // textBoxLabel
            // 
            textBoxLabel.Location = new Point(25, 36);
            textBoxLabel.Name = "textBoxLabel";
            textBoxLabel.Size = new Size(100, 23);
            textBoxLabel.TabIndex = 3;
            // 
            // textBoxNumber
            // 
            textBoxNumber.Location = new Point(25, 80);
            textBoxNumber.Name = "textBoxNumber";
            textBoxNumber.Size = new Size(100, 23);
            textBoxNumber.TabIndex = 4;
            // 
            // textBoxGroup
            // 
            textBoxGroup.Location = new Point(25, 166);
            textBoxGroup.Name = "textBoxGroup";
            textBoxGroup.Size = new Size(100, 23);
            textBoxGroup.TabIndex = 5;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(208, 36);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(108, 55);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Добавить пару";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(352, 36);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(108, 55);
            buttonSave.TabIndex = 7;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonLoad
            // 
            buttonLoad.Location = new Point(492, 36);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(117, 55);
            buttonLoad.TabIndex = 8;
            buttonLoad.Text = "Загрузить";
            buttonLoad.UseVisualStyleBackColor = true;
            // 
            // buttonQuery1
            // 
            buttonQuery1.Location = new Point(208, 327);
            buttonQuery1.Name = "buttonQuery1";
            buttonQuery1.Size = new Size(108, 48);
            buttonQuery1.TabIndex = 9;
            buttonQuery1.Text = "1. Пары на день";
            buttonQuery1.UseVisualStyleBackColor = true;
            // 
            // buttonQuery2
            // 
            buttonQuery2.Location = new Point(352, 327);
            buttonQuery2.Name = "buttonQuery2";
            buttonQuery2.Size = new Size(108, 48);
            buttonQuery2.TabIndex = 10;
            buttonQuery2.Text = "2. По группам";
            buttonQuery2.UseVisualStyleBackColor = true;
            // 
            // buttonQuery3
            // 
            buttonQuery3.Location = new Point(497, 324);
            buttonQuery3.Name = "buttonQuery3";
            buttonQuery3.Size = new Size(112, 51);
            buttonQuery3.TabIndex = 11;
            buttonQuery3.Text = "3. По предметам";
            buttonQuery3.UseVisualStyleBackColor = true;
            // 
            // textBoxWeek
            // 
            textBoxWeek.Location = new Point(25, 122);
            textBoxWeek.Name = "textBoxWeek";
            textBoxWeek.Size = new Size(100, 23);
            textBoxWeek.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(199, 399);
            label1.Name = "label1";
            label1.Size = new Size(117, 39);
            label1.TabIndex = 13;
            label1.Text = "Показывает пары,\r\nзапланированные\r\nна выбранный день";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(25, 18);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(58, 15);
            label2.TabIndex = 14;
            label2.Text = "Предмет";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(25, 62);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(52, 15);
            label3.TabIndex = 15;
            label3.Text = "Номера";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(25, 107);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(96, 15);
            label4.TabIndex = 16;
            label4.Text = "Неделя  (0/1/2)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(25, 148);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(45, 15);
            label5.TabIndex = 17;
            label5.Text = "Группа";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(12, 201);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(83, 15);
            label6.TabIndex = 18;
            label6.Text = "День недели";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(352, 399);
            label7.Name = "label7";
            label7.Size = new Size(106, 39);
            label7.TabIndex = 19;
            label7.Text = "Показывает пары,\r\nдля выбранной \r\nгруппы";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(497, 399);
            label8.Name = "label8";
            label8.Size = new Size(106, 39);
            label8.TabIndex = 20;
            label8.Text = "Показывает пары,\r\nдля выбранного \r\nпредмета";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 513);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxWeek);
            Controls.Add(buttonQuery3);
            Controls.Add(buttonQuery2);
            Controls.Add(buttonQuery1);
            Controls.Add(buttonLoad);
            Controls.Add(buttonSave);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxGroup);
            Controls.Add(textBoxNumber);
            Controls.Add(textBoxLabel);
            Controls.Add(comboBoxDay);
            Controls.Add(dataGridViewLessons);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewLessons).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewLessons;
        private ComboBox comboBoxDay;
        private TextBox textBoxLabel;
        private TextBox textBoxNumber;
        private TextBox textBoxGroup;
        private Button buttonAdd;
        private Button buttonSave;
        private Button buttonLoad;
        private Button buttonQuery1;
        private Button buttonQuery2;
        private Button buttonQuery3;
        private TextBox textBoxWeek;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
