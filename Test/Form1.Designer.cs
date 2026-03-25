namespace Test
{
    partial class Form1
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
            this.btnaddition = new System.Windows.Forms.Button();
            this.btnsubtraction = new System.Windows.Forms.Button();
            this.btnmultiplication = new System.Windows.Forms.Button();
            this.btndivision = new System.Windows.Forms.Button();
            this.btnsquareroot = new System.Windows.Forms.Button();
            this.lbladdition = new System.Windows.Forms.Label();
            this.lblsubtraction = new System.Windows.Forms.Label();
            this.lblmultiplication = new System.Windows.Forms.Label();
            this.lbldivision = new System.Windows.Forms.Label();
            this.lblsquareroot = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnaddition
            // 
            this.btnaddition.Location = new System.Drawing.Point(12, 35);
            this.btnaddition.Name = "btnaddition";
            this.btnaddition.Size = new System.Drawing.Size(89, 75);
            this.btnaddition.TabIndex = 0;
            this.btnaddition.Text = "+";
            this.btnaddition.UseVisualStyleBackColor = true;
            this.btnaddition.Click += new System.EventHandler(this.btnaddition_Click);
            // 
            // btnsubtraction
            // 
            this.btnsubtraction.Location = new System.Drawing.Point(12, 116);
            this.btnsubtraction.Name = "btnsubtraction";
            this.btnsubtraction.Size = new System.Drawing.Size(89, 75);
            this.btnsubtraction.TabIndex = 1;
            this.btnsubtraction.Text = "-";
            this.btnsubtraction.UseVisualStyleBackColor = true;
            this.btnsubtraction.Click += new System.EventHandler(this.btnsubtraction_Click);
            // 
            // btnmultiplication
            // 
            this.btnmultiplication.Location = new System.Drawing.Point(12, 197);
            this.btnmultiplication.Name = "btnmultiplication";
            this.btnmultiplication.Size = new System.Drawing.Size(89, 75);
            this.btnmultiplication.TabIndex = 2;
            this.btnmultiplication.Text = "X";
            this.btnmultiplication.UseVisualStyleBackColor = true;
            this.btnmultiplication.Click += new System.EventHandler(this.btnmultipy_Click);
            // 
            // btndivision
            // 
            this.btndivision.Location = new System.Drawing.Point(12, 278);
            this.btndivision.Name = "btndivision";
            this.btndivision.Size = new System.Drawing.Size(89, 75);
            this.btndivision.TabIndex = 3;
            this.btndivision.Text = "÷";
            this.btndivision.UseVisualStyleBackColor = true;
            this.btndivision.Click += new System.EventHandler(this.btndivision_Click);
            // 
            // btnsquareroot
            // 
            this.btnsquareroot.Location = new System.Drawing.Point(12, 359);
            this.btnsquareroot.Name = "btnsquareroot";
            this.btnsquareroot.Size = new System.Drawing.Size(89, 75);
            this.btnsquareroot.TabIndex = 4;
            this.btnsquareroot.Text = "√";
            this.btnsquareroot.UseVisualStyleBackColor = true;
            this.btnsquareroot.Click += new System.EventHandler(this.btnsquareroot_Click);
            // 
            // lbladdition
            // 
            this.lbladdition.AutoSize = true;
            this.lbladdition.Location = new System.Drawing.Point(119, 66);
            this.lbladdition.Name = "lbladdition";
            this.lbladdition.Size = new System.Drawing.Size(0, 13);
            this.lbladdition.TabIndex = 5;
            // 
            // lblsubtraction
            // 
            this.lblsubtraction.AutoSize = true;
            this.lblsubtraction.Location = new System.Drawing.Point(119, 147);
            this.lblsubtraction.Name = "lblsubtraction";
            this.lblsubtraction.Size = new System.Drawing.Size(0, 13);
            this.lblsubtraction.TabIndex = 6;
            // 
            // lblmultiplication
            // 
            this.lblmultiplication.AutoSize = true;
            this.lblmultiplication.Location = new System.Drawing.Point(119, 228);
            this.lblmultiplication.Name = "lblmultiplication";
            this.lblmultiplication.Size = new System.Drawing.Size(0, 13);
            this.lblmultiplication.TabIndex = 7;
            // 
            // lbldivision
            // 
            this.lbldivision.AutoSize = true;
            this.lbldivision.Location = new System.Drawing.Point(119, 309);
            this.lbldivision.Name = "lbldivision";
            this.lbldivision.Size = new System.Drawing.Size(0, 13);
            this.lbldivision.TabIndex = 8;
            // 
            // lblsquareroot
            // 
            this.lblsquareroot.AutoSize = true;
            this.lblsquareroot.Location = new System.Drawing.Point(119, 390);
            this.lblsquareroot.Name = "lblsquareroot";
            this.lblsquareroot.Size = new System.Drawing.Size(0, 13);
            this.lblsquareroot.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 465);
            this.Controls.Add(this.lblsquareroot);
            this.Controls.Add(this.lbldivision);
            this.Controls.Add(this.lblmultiplication);
            this.Controls.Add(this.lblsubtraction);
            this.Controls.Add(this.lbladdition);
            this.Controls.Add(this.btnsquareroot);
            this.Controls.Add(this.btndivision);
            this.Controls.Add(this.btnmultiplication);
            this.Controls.Add(this.btnsubtraction);
            this.Controls.Add(this.btnaddition);
            this.Name = "Form1";
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnaddition;
        private System.Windows.Forms.Button btnsubtraction;
        private System.Windows.Forms.Button btnmultiplication;
        private System.Windows.Forms.Button btndivision;
        private System.Windows.Forms.Button btnsquareroot;
        private System.Windows.Forms.Label lbladdition;
        private System.Windows.Forms.Label lblsubtraction;
        private System.Windows.Forms.Label lblmultiplication;
        private System.Windows.Forms.Label lbldivision;
        private System.Windows.Forms.Label lblsquareroot;
    }
}

