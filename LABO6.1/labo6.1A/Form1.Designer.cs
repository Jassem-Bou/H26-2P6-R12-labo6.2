namespace labo6._1A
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
            lbltemp = new Label();
            lblUnit = new Label();
            btm_Aug = new Button();
            btm_dim = new Button();
            SuspendLayout();
            // 
            // lbltemp
            // 
            lbltemp.AutoSize = true;
            lbltemp.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbltemp.Location = new Point(169, 98);
            lbltemp.Name = "lbltemp";
            lbltemp.Size = new Size(40, 32);
            lbltemp.TabIndex = 0;
            lbltemp.Text = "20";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUnit.Location = new Point(211, 98);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(157, 32);
            lblUnit.TabIndex = 1;
            lblUnit.Text = "degré Celsius";
            // 
            // btm_Aug
            // 
            btm_Aug.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btm_Aug.Location = new Point(85, 183);
            btm_Aug.Name = "btm_Aug";
            btm_Aug.Size = new Size(115, 64);
            btm_Aug.TabIndex = 2;
            btm_Aug.Text = "+";
            btm_Aug.UseVisualStyleBackColor = true;
            btm_Aug.Click += btm_Aug_Click;
            // 
            // btm_dim
            // 
            btm_dim.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btm_dim.Location = new Point(338, 183);
            btm_dim.Name = "btm_dim";
            btm_dim.Size = new Size(109, 64);
            btm_dim.TabIndex = 3;
            btm_dim.Text = "-";
            btm_dim.UseVisualStyleBackColor = true;
            btm_dim.Click += btm_dim_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 277);
            Controls.Add(btm_dim);
            Controls.Add(btm_Aug);
            Controls.Add(lblUnit);
            Controls.Add(lbltemp);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltemp;
        private Label lblUnit;
        private Button btm_Aug;
        private Button btm_dim;
    }
}
