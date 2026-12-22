namespace Sube1.OkulApp
{
    partial class frmBul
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
            txtBul = new TextBox();
            label1 = new Label();
            btnBul = new Button();
            SuspendLayout();
            // 
            // txtBul
            // 
            txtBul.Location = new Point(336, 121);
            txtBul.Name = "txtBul";
            txtBul.Size = new Size(125, 27);
            txtBul.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(336, 63);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 1;
            label1.Text = "Öğrenci Numarası";
            // 
            // btnBul
            // 
            btnBul.Location = new Point(336, 174);
            btnBul.Name = "btnBul";
            btnBul.Size = new Size(125, 29);
            btnBul.TabIndex = 2;
            btnBul.Text = "Bul";
            btnBul.UseVisualStyleBackColor = true;
            btnBul.Click += btnBul_Click;
            // 
            // frmBul
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBul);
            Controls.Add(label1);
            Controls.Add(txtBul);
            Name = "frmBul";
            Text = "frmBul";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBul;
        private Label label1;
        private Button btnBul;
    }
}