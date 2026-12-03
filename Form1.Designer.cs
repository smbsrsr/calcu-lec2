namespace calcu_lec2
{
    partial class frm_calculator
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
            this.lbl_val1 = new System.Windows.Forms.Label();
            this.lbl_val2 = new System.Windows.Forms.Label();
            this.lbl_val3 = new System.Windows.Forms.Label();
            this.txt_v1 = new System.Windows.Forms.TextBox();
            this.txt_v2 = new System.Windows.Forms.TextBox();
            this.txt_result = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_sub = new System.Windows.Forms.Button();
            this.btn_mult = new System.Windows.Forms.Button();
            this.btn_divide = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_val1
            // 
            this.lbl_val1.AutoSize = true;
            this.lbl_val1.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_val1.Location = new System.Drawing.Point(82, 82);
            this.lbl_val1.Name = "lbl_val1";
            this.lbl_val1.Size = new System.Drawing.Size(36, 21);
            this.lbl_val1.TabIndex = 0;
            this.lbl_val1.Text = "val1";
            this.lbl_val1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbl_val1.UseCompatibleTextRendering = true;
            // 
            // lbl_val2
            // 
            this.lbl_val2.AutoSize = true;
            this.lbl_val2.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_val2.Location = new System.Drawing.Point(79, 141);
            this.lbl_val2.Name = "lbl_val2";
            this.lbl_val2.Size = new System.Drawing.Size(41, 17);
            this.lbl_val2.TabIndex = 1;
            this.lbl_val2.Text = "val2";
            this.lbl_val2.Click += new System.EventHandler(this.lbl_val2_Click);
            // 
            // lbl_val3
            // 
            this.lbl_val3.AutoSize = true;
            this.lbl_val3.Font = new System.Drawing.Font("Showcard Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_val3.Location = new System.Drawing.Point(81, 209);
            this.lbl_val3.Name = "lbl_val3";
            this.lbl_val3.Size = new System.Drawing.Size(63, 17);
            this.lbl_val3.TabIndex = 2;
            this.lbl_val3.Text = "Result";
            // 
            // txt_v1
            // 
            this.txt_v1.Location = new System.Drawing.Point(167, 80);
            this.txt_v1.Name = "txt_v1";
            this.txt_v1.Size = new System.Drawing.Size(182, 22);
            this.txt_v1.TabIndex = 3;
            this.txt_v1.TextChanged += new System.EventHandler(this.txt_v1_TextChanged);
            this.txt_v1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_v1_KeyPress);
            // 
            // txt_v2
            // 
            this.txt_v2.Location = new System.Drawing.Point(167, 139);
            this.txt_v2.Name = "txt_v2";
            this.txt_v2.Size = new System.Drawing.Size(182, 22);
            this.txt_v2.TabIndex = 4;
            this.txt_v2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_v2_KeyPress);
            // 
            // txt_result
            // 
            this.txt_result.Location = new System.Drawing.Point(167, 204);
            this.txt_result.Name = "txt_result";
            this.txt_result.ReadOnly = true;
            this.txt_result.Size = new System.Drawing.Size(182, 22);
            this.txt_result.TabIndex = 5;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(443, 67);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(75, 23);
            this.btn_add.TabIndex = 6;
            this.btn_add.Text = "+";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_sub
            // 
            this.btn_sub.Location = new System.Drawing.Point(443, 117);
            this.btn_sub.Name = "btn_sub";
            this.btn_sub.Size = new System.Drawing.Size(75, 23);
            this.btn_sub.TabIndex = 7;
            this.btn_sub.Text = "-";
            this.btn_sub.UseVisualStyleBackColor = true;
            this.btn_sub.Click += new System.EventHandler(this.btn_sub_Click);
            // 
            // btn_mult
            // 
            this.btn_mult.Location = new System.Drawing.Point(443, 156);
            this.btn_mult.Name = "btn_mult";
            this.btn_mult.Size = new System.Drawing.Size(75, 23);
            this.btn_mult.TabIndex = 8;
            this.btn_mult.Text = "*";
            this.btn_mult.UseVisualStyleBackColor = true;
            this.btn_mult.Click += new System.EventHandler(this.btn_mult_Click);
            // 
            // btn_divide
            // 
            this.btn_divide.Location = new System.Drawing.Point(443, 203);
            this.btn_divide.Name = "btn_divide";
            this.btn_divide.Size = new System.Drawing.Size(75, 23);
            this.btn_divide.TabIndex = 9;
            this.btn_divide.Text = "/";
            this.btn_divide.UseVisualStyleBackColor = true;
            this.btn_divide.Click += new System.EventHandler(this.btn_divide_Click);
            // 
            // frm_calculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_divide);
            this.Controls.Add(this.btn_mult);
            this.Controls.Add(this.btn_sub);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.txt_result);
            this.Controls.Add(this.txt_v2);
            this.Controls.Add(this.txt_v1);
            this.Controls.Add(this.lbl_val3);
            this.Controls.Add(this.lbl_val2);
            this.Controls.Add(this.lbl_val1);
            this.Name = "frm_calculator";
            this.Text = "calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_val1;
        private System.Windows.Forms.Label lbl_val2;
        private System.Windows.Forms.Label lbl_val3;
        private System.Windows.Forms.TextBox txt_v1;
        private System.Windows.Forms.TextBox txt_v2;
        private System.Windows.Forms.TextBox txt_result;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_sub;
        private System.Windows.Forms.Button btn_mult;
        private System.Windows.Forms.Button btn_divide;
    }
}

