namespace KeyLab
{
    partial class Form3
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
            this.countdownTimer = new System.Windows.Forms.Timer(this.components);
            this.labelCountdown = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.KeyInBox = new System.Windows.Forms.TextBox();
            this.NewSecText = new System.Windows.Forms.Label();
            this.SecBoxList = new System.Windows.Forms.TextBox();
            this.NewSecBTN = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.StopBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelCountdown
            // 
            this.labelCountdown.AutoSize = true;
            this.labelCountdown.Font = new System.Drawing.Font("新細明體", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelCountdown.Location = new System.Drawing.Point(183, 35);
            this.labelCountdown.Name = "labelCountdown";
            this.labelCountdown.Size = new System.Drawing.Size(63, 29);
            this.labelCountdown.TabIndex = 0;
            this.labelCountdown.Text = "0:00";
            // 
            // buttonStart
            // 
            this.buttonStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonStart.Location = new System.Drawing.Point(12, 21);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(155, 81);
            this.buttonStart.TabIndex = 1;
            this.buttonStart.Text = "開始";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(14, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label2.Location = new System.Drawing.Point(12, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "計時時間(秒):";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(170, 118);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(120, 37);
            this.comboBox1.TabIndex = 5;
            this.comboBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.element_KeyPress);
            // 
            // KeyInBox
            // 
            this.KeyInBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.KeyInBox.Location = new System.Drawing.Point(188, 67);
            this.KeyInBox.Name = "KeyInBox";
            this.KeyInBox.Size = new System.Drawing.Size(71, 35);
            this.KeyInBox.TabIndex = 6;
            this.KeyInBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            this.KeyInBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.element_KeyPress);
            // 
            // NewSecText
            // 
            this.NewSecText.AutoSize = true;
            this.NewSecText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.NewSecText.Location = new System.Drawing.Point(124, 242);
            this.NewSecText.Name = "NewSecText";
            this.NewSecText.Size = new System.Drawing.Size(77, 20);
            this.NewSecText.TabIndex = 7;
            this.NewSecText.Text = "新增秒數:";
            // 
            // SecBoxList
            // 
            this.SecBoxList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.SecBoxList.Location = new System.Drawing.Point(201, 234);
            this.SecBoxList.Name = "SecBoxList";
            this.SecBoxList.Size = new System.Drawing.Size(58, 26);
            this.SecBoxList.TabIndex = 8;
            this.SecBoxList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NewSecBox_KeyPress);
            // 
            // NewSecBTN
            // 
            this.NewSecBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.NewSecBTN.Location = new System.Drawing.Point(252, 229);
            this.NewSecBTN.Name = "NewSecBTN";
            this.NewSecBTN.Size = new System.Drawing.Size(51, 34);
            this.NewSecBTN.TabIndex = 10;
            this.NewSecBTN.Text = "新增";
            this.NewSecBTN.UseVisualStyleBackColor = true;
            this.NewSecBTN.Click += new System.EventHandler(this.NewSecBTN_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label3.Location = new System.Drawing.Point(14, 174);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "按鍵紀錄:";
            // 
            // StopBTN
            // 
            this.StopBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StopBTN.Location = new System.Drawing.Point(13, 226);
            this.StopBTN.Name = "StopBTN";
            this.StopBTN.Size = new System.Drawing.Size(77, 33);
            this.StopBTN.TabIndex = 12;
            this.StopBTN.Text = "STOP";
            this.StopBTN.UseVisualStyleBackColor = true;
            this.StopBTN.Click += new System.EventHandler(this.StopBTN_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(315, 263);
            this.Controls.Add(this.StopBTN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.NewSecBTN);
            this.Controls.Add(this.SecBoxList);
            this.Controls.Add(this.NewSecText);
            this.Controls.Add(this.KeyInBox);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.labelCountdown);
            this.Controls.Add(this.label2);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer countdownTimer;
        private System.Windows.Forms.Label labelCountdown;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox KeyInBox;
        private System.Windows.Forms.Label NewSecText;
        private System.Windows.Forms.TextBox SecBoxList;
        private System.Windows.Forms.Button NewSecBTN;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button StopBTN;
    }
}