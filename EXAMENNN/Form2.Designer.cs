namespace EXAMENNN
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Textnota2 = new System.Windows.Forms.TextBox();
            this.Textnota3 = new System.Windows.Forms.TextBox();
            this.Textnota4 = new System.Windows.Forms.TextBox();
            this.Textnota1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(408, 91);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Textnota2
            // 
            this.Textnota2.Location = new System.Drawing.Point(587, 148);
            this.Textnota2.Name = "Textnota2";
            this.Textnota2.Size = new System.Drawing.Size(100, 22);
            this.Textnota2.TabIndex = 2;
            // 
            // Textnota3
            // 
            this.Textnota3.Location = new System.Drawing.Point(587, 230);
            this.Textnota3.Name = "Textnota3";
            this.Textnota3.Size = new System.Drawing.Size(100, 22);
            this.Textnota3.TabIndex = 3;
            // 
            // Textnota4
            // 
            this.Textnota4.Location = new System.Drawing.Point(608, 324);
            this.Textnota4.Name = "Textnota4";
            this.Textnota4.Size = new System.Drawing.Size(100, 22);
            this.Textnota4.TabIndex = 4;
            // 
            // Textnota1
            // 
            this.Textnota1.Location = new System.Drawing.Point(578, 91);
            this.Textnota1.Name = "Textnota1";
            this.Textnota1.Size = new System.Drawing.Size(100, 22);
            this.Textnota1.TabIndex = 5;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Textnota1);
            this.Controls.Add(this.Textnota4);
            this.Controls.Add(this.Textnota3);
            this.Controls.Add(this.Textnota2);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox Textnota2;
        private System.Windows.Forms.TextBox Textnota3;
        private System.Windows.Forms.TextBox Textnota4;
        private System.Windows.Forms.TextBox Textnota1;
    }
}