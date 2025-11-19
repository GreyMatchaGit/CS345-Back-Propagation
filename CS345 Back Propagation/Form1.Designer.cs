namespace CS345_Back_Propagation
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
            this.iNeuron1 = new System.Windows.Forms.TextBox();
            this.iNeuron2 = new System.Windows.Forms.TextBox();
            this.iNeuron3 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.iNeuron4 = new System.Windows.Forms.TextBox();
            this.oNeuron = new System.Windows.Forms.TextBox();
            this.tbEpochCount = new System.Windows.Forms.TextBox();
            this.tbEpoch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // iNeuron1
            // 
            this.iNeuron1.Location = new System.Drawing.Point(162, 115);
            this.iNeuron1.Name = "iNeuron1";
            this.iNeuron1.Size = new System.Drawing.Size(150, 22);
            this.iNeuron1.TabIndex = 0;
            // 
            // iNeuron2
            // 
            this.iNeuron2.Location = new System.Drawing.Point(162, 161);
            this.iNeuron2.Name = "iNeuron2";
            this.iNeuron2.Size = new System.Drawing.Size(150, 22);
            this.iNeuron2.TabIndex = 1;
            // 
            // iNeuron3
            // 
            this.iNeuron3.Location = new System.Drawing.Point(162, 203);
            this.iNeuron3.Name = "iNeuron3";
            this.iNeuron3.Size = new System.Drawing.Size(150, 22);
            this.iNeuron3.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(43, 338);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(187, 36);
            this.button1.TabIndex = 3;
            this.button1.Text = "Create BPNN";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(294, 338);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(187, 36);
            this.button2.TabIndex = 4;
            this.button2.Text = "Train";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(565, 338);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(187, 36);
            this.button3.TabIndex = 5;
            this.button3.Text = "Test";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // iNeuron4
            // 
            this.iNeuron4.Location = new System.Drawing.Point(162, 249);
            this.iNeuron4.Name = "iNeuron4";
            this.iNeuron4.Size = new System.Drawing.Size(150, 22);
            this.iNeuron4.TabIndex = 7;
            // 
            // oNeuron
            // 
            this.oNeuron.Location = new System.Drawing.Point(469, 178);
            this.oNeuron.Name = "oNeuron";
            this.oNeuron.ReadOnly = true;
            this.oNeuron.Size = new System.Drawing.Size(150, 22);
            this.oNeuron.TabIndex = 6;
            // 
            // tbEpochCount
            // 
            this.tbEpochCount.Location = new System.Drawing.Point(42, 392);
            this.tbEpochCount.Name = "tbEpochCount";
            this.tbEpochCount.ReadOnly = true;
            this.tbEpochCount.Size = new System.Drawing.Size(150, 22);
            this.tbEpochCount.TabIndex = 8;
            this.tbEpochCount.Text = "Create Network First";
            // 
            // tbEpoch
            // 
            this.tbEpoch.Location = new System.Drawing.Point(224, 392);
            this.tbEpoch.Name = "tbEpoch";
            this.tbEpoch.Size = new System.Drawing.Size(150, 22);
            this.tbEpoch.TabIndex = 9;
            this.tbEpoch.Text = "1";
            this.tbEpoch.TextChanged += new System.EventHandler(this.tbEpoch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(221, 425);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Epochs per Train";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 425);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Epochs";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(159, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Inputs";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(466, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Output";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(402, 425);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "Hidden Neuron Count";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(405, 392);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(150, 22);
            this.textBox1.TabIndex = 14;
            this.textBox1.Text = "100";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(565, 380);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(187, 36);
            this.button4.TabIndex = 16;
            this.button4.Text = "Test All Inputs";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Location = new System.Drawing.Point(12, 9);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(0, 16);
            this.status.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.status);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbEpoch);
            this.Controls.Add(this.tbEpochCount);
            this.Controls.Add(this.iNeuron4);
            this.Controls.Add(this.oNeuron);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.iNeuron3);
            this.Controls.Add(this.iNeuron2);
            this.Controls.Add(this.iNeuron1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox iNeuron1;
        private System.Windows.Forms.TextBox iNeuron2;
        private System.Windows.Forms.TextBox iNeuron3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox iNeuron4;
        private System.Windows.Forms.TextBox oNeuron;
        private System.Windows.Forms.TextBox tbEpochCount;
        private System.Windows.Forms.TextBox tbEpoch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label status;
    }
}

