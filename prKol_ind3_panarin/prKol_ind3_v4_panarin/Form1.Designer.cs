namespace prKol_ind3_v4_panarin
{
    partial class Form1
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
            cmbArrays = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtInput1 = new TextBox();
            txtInput2 = new TextBox();
            rtbOutput = new RichTextBox();
            label3 = new Label();
            btnCreate = new Button();
            btnGet = new Button();
            btnSet = new Button();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnResize = new Button();
            btnDelete = new Button();
            btnShow = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // cmbArrays
            // 
            cmbArrays.FormattingEnabled = true;
            cmbArrays.Location = new Point(556, 55);
            cmbArrays.Name = "cmbArrays";
            cmbArrays.Size = new Size(204, 23);
            cmbArrays.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(94, 21);
            label1.TabIndex = 1;
            label1.Text = "Параметр 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(264, 21);
            label2.Name = "label2";
            label2.Size = new Size(94, 21);
            label2.TabIndex = 2;
            label2.Text = "Параметр 2";
            // 
            // txtInput1
            // 
            txtInput1.Location = new Point(12, 55);
            txtInput1.Name = "txtInput1";
            txtInput1.Size = new Size(194, 23);
            txtInput1.TabIndex = 3;
            // 
            // txtInput2
            // 
            txtInput2.Location = new Point(264, 55);
            txtInput2.Name = "txtInput2";
            txtInput2.Size = new Size(194, 23);
            txtInput2.TabIndex = 4;
            // 
            // rtbOutput
            // 
            rtbOutput.Location = new Point(12, 136);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.Size = new Size(254, 137);
            rtbOutput.TabIndex = 5;
            rtbOutput.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(12, 102);
            label3.Name = "label3";
            label3.Size = new Size(56, 21);
            label3.TabIndex = 6;
            label3.Text = "Вывод";
            // 
            // btnCreate
            // 
            btnCreate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnCreate.Location = new Point(12, 292);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(102, 69);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Создать";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnGet
            // 
            btnGet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnGet.Location = new Point(12, 369);
            btnGet.Name = "btnGet";
            btnGet.Size = new Size(102, 69);
            btnGet.TabIndex = 8;
            btnGet.Text = "Получить";
            btnGet.UseVisualStyleBackColor = true;
            // 
            // btnSet
            // 
            btnSet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnSet.Location = new Point(133, 292);
            btnSet.Name = "btnSet";
            btnSet.Size = new Size(102, 69);
            btnSet.TabIndex = 9;
            btnSet.Text = "Задать";
            btnSet.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAdd.Location = new Point(133, 369);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(102, 69);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Сложить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            btnSubtract.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubtract.Location = new Point(256, 292);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(102, 69);
            btnSubtract.TabIndex = 11;
            btnSubtract.Text = "Вычесть";
            btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnMultiply.Location = new Point(256, 369);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(102, 69);
            btnMultiply.TabIndex = 12;
            btnMultiply.Text = "Умножить";
            btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnResize
            // 
            btnResize.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnResize.Location = new Point(374, 294);
            btnResize.Name = "btnResize";
            btnResize.Size = new Size(102, 69);
            btnResize.TabIndex = 13;
            btnResize.Text = "Размер";
            btnResize.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelete.Location = new Point(374, 369);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(102, 69);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnShow
            // 
            btnShow.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnShow.Location = new Point(501, 294);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(102, 69);
            btnShow.TabIndex = 15;
            btnShow.Text = "Показать";
            btnShow.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnExit.Location = new Point(501, 369);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(102, 69);
            btnExit.TabIndex = 16;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnShow);
            Controls.Add(btnDelete);
            Controls.Add(btnResize);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(btnSet);
            Controls.Add(btnGet);
            Controls.Add(btnCreate);
            Controls.Add(label3);
            Controls.Add(rtbOutput);
            Controls.Add(txtInput2);
            Controls.Add(txtInput1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbArrays);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbArrays;
        private Label label1;
        private Label label2;
        private TextBox txtInput1;
        private TextBox txtInput2;
        private RichTextBox rtbOutput;
        private Label label3;
        private Button btnCreate;
        private Button btnGet;
        private Button btnSet;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnResize;
        private Button btnDelete;
        private Button btnShow;
        private Button btnExit;
    }
}