namespace Nhap
{
    partial class Form2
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
            this.lb2 = new System.Windows.Forms.Label();
            this.lb1 = new System.Windows.Forms.Label();
            this.tx = new System.Windows.Forms.Label();
            this.txta = new System.Windows.Forms.TextBox();
            this.txtc = new System.Windows.Forms.TextBox();
            this.btnoke = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnend = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.lblkq = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lb2
            // 
            this.lb2.AutoSize = true;
            this.lb2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb2.Location = new System.Drawing.Point(68, 208);
            this.lb2.Name = "lb2";
            this.lb2.Size = new System.Drawing.Size(62, 44);
            this.lb2.TabIndex = 1;
            this.lb2.Text = "a=";
            this.lb2.Click += new System.EventHandler(this.label1_Click);
            // 
            // lb1
            // 
            this.lb1.AutoSize = true;
            this.lb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb1.Location = new System.Drawing.Point(347, 208);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(62, 44);
            this.lb1.TabIndex = 3;
            this.lb1.Text = "b=";
            this.lb1.Click += new System.EventHandler(this.label3_Click);
            // 
            // tx
            // 
            this.tx.AutoSize = true;
            this.tx.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tx.Location = new System.Drawing.Point(658, 208);
            this.tx.Name = "tx";
            this.tx.Size = new System.Drawing.Size(60, 44);
            this.tx.TabIndex = 4;
            this.tx.Text = "c=";
            // 
            // txta
            // 
            this.txta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txta.Location = new System.Drawing.Point(147, 205);
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(128, 50);
            this.txta.TabIndex = 5;
            this.txta.TextChanged += new System.EventHandler(this.txta_TextChanged);
            // 
            // txtc
            // 
            this.txtc.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtc.Location = new System.Drawing.Point(735, 205);
            this.txtc.Name = "txtc";
            this.txtc.Size = new System.Drawing.Size(170, 50);
            this.txtc.TabIndex = 7;
            // 
            // btnoke
            // 
            this.btnoke.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnoke.Location = new System.Drawing.Point(995, 205);
            this.btnoke.Name = "btnoke";
            this.btnoke.Size = new System.Drawing.Size(292, 50);
            this.btnoke.TabIndex = 8;
            this.btnoke.Text = "Giải phương trình";
            this.btnoke.UseVisualStyleBackColor = true;
            this.btnoke.Click += new System.EventHandler(this.btnoke_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(85, 333);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 44);
            this.label2.TabIndex = 9;
            this.label2.Text = "Kết quả:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnend
            // 
            this.btnend.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnend.Location = new System.Drawing.Point(1108, 763);
            this.btnend.Name = "btnend";
            this.btnend.Size = new System.Drawing.Size(166, 59);
            this.btnend.TabIndex = 10;
            this.btnend.Text = "Kết thúc";
            this.btnend.UseVisualStyleBackColor = true;
            this.btnend.Click += new System.EventHandler(this.btnend_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(72, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(280, 37);
            this.label5.TabIndex = 11;
            this.label5.Text = "Nhập giá trị a, b, c";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblkq
            // 
            this.lblkq.AutoSize = true;
            this.lblkq.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblkq.ForeColor = System.Drawing.Color.DeepPink;
            this.lblkq.Location = new System.Drawing.Point(170, 431);
            this.lblkq.Name = "lblkq";
            this.lblkq.Size = new System.Drawing.Size(77, 39);
            this.lblkq.TabIndex = 12;
            this.lblkq.Text = "KQ:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DeepPink;
            this.label1.Location = new System.Drawing.Point(387, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(578, 44);
            this.label1.TabIndex = 13;
            this.label1.Text = "GIẢI PHƯƠNG TRÌNH BẬC HAI";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(426, 205);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(128, 50);
            this.textBox1.TabIndex = 14;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1308, 863);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblkq);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnend);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnoke);
            this.Controls.Add(this.txtc);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.tx);
            this.Controls.Add(this.lb1);
            this.Controls.Add(this.lb2);
            this.Name = "Form2";
            this.Text = "PN";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lb2;
        private System.Windows.Forms.Label lb1;
        private System.Windows.Forms.Label tx;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.TextBox txtc;
        private System.Windows.Forms.Button btnoke;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnend;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblkq;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
    }
}