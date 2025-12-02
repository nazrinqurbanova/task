namespace task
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            isinbasligi = new DataGridViewTextBoxColumn();
            isintesviri = new DataGridViewTextBoxColumn();
            tarix = new DataGridViewTextBoxColumn();
            tamamlanmis = new DataGridViewTextBoxColumn();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(58, 45);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "İşin başlığı";
            textBox1.Size = new Size(697, 48);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(58, 127);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "İşin təsviri";
            textBox2.Size = new Size(697, 48);
            textBox2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(58, 223);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(697, 27);
            dateTimePicker1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(58, 302);
            button1.Name = "button1";
            button1.Size = new Size(697, 55);
            button1.TabIndex = 3;
            button1.Text = "Elave et";
            button1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { isinbasligi, isintesviri, tarix, tamamlanmis });
            dataGridView1.Location = new Point(58, 467);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(697, 160);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // isinbasligi
            // 
            isinbasligi.HeaderText = "İşin başlığı";
            isinbasligi.MinimumWidth = 6;
            isinbasligi.Name = "isinbasligi";
            isinbasligi.Width = 125;
            // 
            // isintesviri
            // 
            isintesviri.HeaderText = "İşin təsviri";
            isintesviri.MinimumWidth = 6;
            isintesviri.Name = "isintesviri";
            isintesviri.Width = 125;
            // 
            // tarix
            // 
            tarix.HeaderText = "Tarix";
            tarix.MinimumWidth = 6;
            tarix.Name = "tarix";
            tarix.Width = 125;
            // 
            // tamamlanmis
            // 
            tamamlanmis.HeaderText = "Tamamlanmış";
            tamamlanmis.MinimumWidth = 6;
            tamamlanmis.Name = "tamamlanmis";
            tamamlanmis.Width = 125;
            // 
            // button2
            // 
            button2.Location = new Point(58, 391);
            button2.Name = "button2";
            button2.Size = new Size(697, 55);
            button2.TabIndex = 4;
            button2.Text = "Secilmis setri sil";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 680);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn isinbasligi;
        private DataGridViewTextBoxColumn isintesviri;
        private DataGridViewTextBoxColumn tarix;
        private DataGridViewTextBoxColumn tamamlanmis;
        private Button button2;
    }
}
