namespace Приложение
{
    partial class AddForm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CloseBln = new System.Windows.Forms.Button();
            this.AddBln = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.Genre = new System.Windows.Forms.TextBox();
            this.Age = new System.Windows.Forms.TextBox();
            this.Duration = new System.Windows.Forms.TextBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.CloseBln);
            this.groupBox1.Controls.Add(this.AddBln);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Label1);
            this.groupBox1.Controls.Add(this.Genre);
            this.groupBox1.Controls.Add(this.Age);
            this.groupBox1.Controls.Add(this.Duration);
            this.groupBox1.Controls.Add(this.tbName);
            this.groupBox1.Location = new System.Drawing.Point(10, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(311, 185);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Добавление записи";
            // 
            // CloseBln
            // 
            this.CloseBln.BackColor = System.Drawing.Color.Red;
            this.CloseBln.Location = new System.Drawing.Point(230, 154);
            this.CloseBln.Name = "CloseBln";
            this.CloseBln.Size = new System.Drawing.Size(75, 23);
            this.CloseBln.TabIndex = 9;
            this.CloseBln.Text = "Закрыть";
            this.CloseBln.UseVisualStyleBackColor = false;
            this.CloseBln.Click += new System.EventHandler(this.CloseBln_Click);
            // 
            // AddBln
            // 
            this.AddBln.BackColor = System.Drawing.Color.PaleGreen;
            this.AddBln.Location = new System.Drawing.Point(6, 154);
            this.AddBln.Name = "AddBln";
            this.AddBln.Size = new System.Drawing.Size(75, 23);
            this.AddBln.TabIndex = 8;
            this.AddBln.Text = "Добавить";
            this.AddBln.UseVisualStyleBackColor = false;
            this.AddBln.Click += new System.EventHandler(this.AddBln_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Genre";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Age";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Duration";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(33, 22);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(35, 13);
            this.Label1.TabIndex = 4;
            this.Label1.Text = "Name";
            // 
            // Genre
            // 
            this.Genre.Location = new System.Drawing.Point(104, 100);
            this.Genre.Name = "Genre";
            this.Genre.Size = new System.Drawing.Size(199, 20);
            this.Genre.TabIndex = 3;
            // 
            // Age
            // 
            this.Age.Location = new System.Drawing.Point(104, 73);
            this.Age.Name = "Age";
            this.Age.Size = new System.Drawing.Size(199, 20);
            this.Age.TabIndex = 2;
            // 
            // Duration
            // 
            this.Duration.Location = new System.Drawing.Point(104, 46);
            this.Duration.Name = "Duration";
            this.Duration.Size = new System.Drawing.Size(200, 20);
            this.Duration.TabIndex = 1;
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(104, 19);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(201, 20);
            this.tbName.TabIndex = 0;
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 210);
            this.Controls.Add(this.groupBox1);
            this.Name = "AddForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавление фильма";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox Duration;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox Genre;
        private System.Windows.Forms.TextBox Age;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Button CloseBln;
        private System.Windows.Forms.Button AddBln;
    }
}