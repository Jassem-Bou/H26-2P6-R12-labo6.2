namespace labo6._1B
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
            btm_plus = new Button();
            btm_moin = new Button();
            btm_multi = new Button();
            btm_div = new Button();
            txt_pré = new TextBox();
            txt1 = new TextBox();
            txt2 = new TextBox();
            lblegal = new Label();
            lblresultat = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btm_plus
            // 
            btm_plus.Location = new Point(146, 71);
            btm_plus.Name = "btm_plus";
            btm_plus.Size = new Size(24, 23);
            btm_plus.TabIndex = 0;
            btm_plus.Text = "+";
            btm_plus.UseVisualStyleBackColor = true;
            btm_plus.Click += btm_plus_Click;
            // 
            // btm_moin
            // 
            btm_moin.Location = new Point(190, 70);
            btm_moin.Name = "btm_moin";
            btm_moin.Size = new Size(23, 23);
            btm_moin.TabIndex = 1;
            btm_moin.Text = "-";
            btm_moin.UseVisualStyleBackColor = true;
            btm_moin.Click += btm_moin_Click;
            // 
            // btm_multi
            // 
            btm_multi.Location = new Point(232, 71);
            btm_multi.Name = "btm_multi";
            btm_multi.Size = new Size(27, 23);
            btm_multi.TabIndex = 2;
            btm_multi.Text = "x";
            btm_multi.UseVisualStyleBackColor = true;
            btm_multi.Click += btm_multi_Click;
            // 
            // btm_div
            // 
            btm_div.Location = new Point(278, 71);
            btm_div.Name = "btm_div";
            btm_div.Size = new Size(24, 22);
            btm_div.TabIndex = 3;
            btm_div.Text = "/";
            btm_div.UseVisualStyleBackColor = true;
            btm_div.Click += btm_div_Click;
            // 
            // txt_pré
            // 
            txt_pré.Location = new Point(132, 18);
            txt_pré.Name = "txt_pré";
            txt_pré.Size = new Size(100, 23);
            txt_pré.TabIndex = 4;
            txt_pré.Text = "0";
            // 
            // txt1
            // 
            txt1.Location = new Point(20, 71);
            txt1.Name = "txt1";
            txt1.Size = new Size(100, 23);
            txt1.TabIndex = 5;
            txt1.Text = "0";
            // 
            // txt2
            // 
            txt2.Location = new Point(353, 70);
            txt2.Name = "txt2";
            txt2.Size = new Size(100, 23);
            txt2.TabIndex = 6;
            txt2.Text = "0";
            // 
            // lblegal
            // 
            lblegal.AutoSize = true;
            lblegal.Location = new Point(483, 75);
            lblegal.Name = "lblegal";
            lblegal.Size = new Size(15, 15);
            lblegal.TabIndex = 7;
            lblegal.Text = "=";
            // 
            // lblresultat
            // 
            lblresultat.AutoSize = true;
            lblresultat.Location = new Point(518, 75);
            lblresultat.Name = "lblresultat";
            lblresultat.Size = new Size(13, 15);
            lblresultat.TabIndex = 8;
            lblresultat.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 21);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 9;
            label3.Text = "Précision :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 156);
            Controls.Add(label3);
            Controls.Add(lblresultat);
            Controls.Add(lblegal);
            Controls.Add(txt2);
            Controls.Add(txt1);
            Controls.Add(txt_pré);
            Controls.Add(btm_div);
            Controls.Add(btm_multi);
            Controls.Add(btm_moin);
            Controls.Add(btm_plus);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btm_plus;
        private Button btm_moin;
        private Button btm_multi;
        private Button btm_div;
        private TextBox txt_pré;
        private TextBox txt1;
        private TextBox txt2;
        private Label lblegal;
        private Label lblresultat;
        private Label label3;
    }
}
