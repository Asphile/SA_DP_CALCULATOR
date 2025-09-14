namespace SA_DP_CALCULATOR
{
    partial class frmDpCalculator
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtstudNum = new System.Windows.Forms.TextBox();
            this.txtTest1 = new System.Windows.Forms.TextBox();
            this.grpProgramme = new System.Windows.Forms.GroupBox();
            this.radMain = new System.Windows.Forms.RadioButton();
            this.radFoundation = new System.Windows.Forms.RadioButton();
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.grpFoundation = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTest2 = new System.Windows.Forms.TextBox();
            this.txtSportTest2 = new System.Windows.Forms.TextBox();
            this.txtSportTest1 = new System.Windows.Forms.TextBox();
            this.txtProjectMark = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.grpOutPut = new System.Windows.Forms.GroupBox();
            this.lblOutPut = new System.Windows.Forms.Label();
            this.grpProgramme.SuspendLayout();
            this.grpMain.SuspendLayout();
            this.grpFoundation.SuspendLayout();
            this.grpOutPut.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(183, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Calculating APPDEV 1B DPs";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(346, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "enter test1 mark[/55]:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "enter student number:";
            // 
            // txtstudNum
            // 
            this.txtstudNum.Location = new System.Drawing.Point(188, 94);
            this.txtstudNum.Multiline = true;
            this.txtstudNum.Name = "txtstudNum";
            this.txtstudNum.Size = new System.Drawing.Size(139, 27);
            this.txtstudNum.TabIndex = 3;
            // 
            // txtTest1
            // 
            this.txtTest1.Location = new System.Drawing.Point(531, 91);
            this.txtTest1.Multiline = true;
            this.txtTest1.Name = "txtTest1";
            this.txtTest1.Size = new System.Drawing.Size(125, 27);
            this.txtTest1.TabIndex = 4;
            // 
            // grpProgramme
            // 
            this.grpProgramme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpProgramme.Controls.Add(this.radFoundation);
            this.grpProgramme.Controls.Add(this.radMain);
            this.grpProgramme.Location = new System.Drawing.Point(17, 167);
            this.grpProgramme.Name = "grpProgramme";
            this.grpProgramme.Size = new System.Drawing.Size(358, 72);
            this.grpProgramme.TabIndex = 5;
            this.grpProgramme.TabStop = false;
            this.grpProgramme.Text = "choose programme";
            // 
            // radMain
            // 
            this.radMain.AutoSize = true;
            this.radMain.Location = new System.Drawing.Point(6, 33);
            this.radMain.Name = "radMain";
            this.radMain.Size = new System.Drawing.Size(137, 31);
            this.radMain.TabIndex = 6;
            this.radMain.TabStop = true;
            this.radMain.Text = "Mainstream";
            this.radMain.UseVisualStyleBackColor = true;
            this.radMain.CheckedChanged += new System.EventHandler(this.radMain_CheckedChanged);
            // 
            // radFoundation
            // 
            this.radFoundation.AutoSize = true;
            this.radFoundation.Location = new System.Drawing.Point(182, 33);
            this.radFoundation.Name = "radFoundation";
            this.radFoundation.Size = new System.Drawing.Size(128, 31);
            this.radFoundation.TabIndex = 7;
            this.radFoundation.TabStop = true;
            this.radFoundation.Text = "Foundation";
            this.radFoundation.UseVisualStyleBackColor = true;
            this.radFoundation.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.txtProjectMark);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtTest2);
            this.grpMain.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMain.Location = new System.Drawing.Point(17, 255);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(246, 100);
            this.grpMain.TabIndex = 6;
            this.grpMain.TabStop = false;
            this.grpMain.Text = "Mainstream";
            this.grpMain.Visible = false;
            // 
            // grpFoundation
            // 
            this.grpFoundation.Controls.Add(this.txtSportTest2);
            this.grpFoundation.Controls.Add(this.txtSportTest1);
            this.grpFoundation.Controls.Add(this.label5);
            this.grpFoundation.Controls.Add(this.label4);
            this.grpFoundation.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFoundation.Location = new System.Drawing.Point(340, 254);
            this.grpFoundation.Name = "grpFoundation";
            this.grpFoundation.Size = new System.Drawing.Size(290, 101);
            this.grpFoundation.TabIndex = 7;
            this.grpFoundation.TabStop = false;
            this.grpFoundation.Text = "Foundation";
            this.grpFoundation.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 21);
            this.label4.TabIndex = 8;
            this.label4.Text = "sport test 1[/40]:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 21);
            this.label5.TabIndex = 9;
            this.label5.Text = "sport test 2[/60]:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 21);
            this.label6.TabIndex = 10;
            this.label6.Text = "project mark%";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 21);
            this.label7.TabIndex = 11;
            this.label7.Text = "Test 2%";
            // 
            // txtTest2
            // 
            this.txtTest2.Location = new System.Drawing.Point(128, 25);
            this.txtTest2.Multiline = true;
            this.txtTest2.Name = "txtTest2";
            this.txtTest2.Size = new System.Drawing.Size(101, 25);
            this.txtTest2.TabIndex = 8;
            this.txtTest2.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtSportTest2
            // 
            this.txtSportTest2.Location = new System.Drawing.Point(156, 58);
            this.txtSportTest2.Multiline = true;
            this.txtSportTest2.Name = "txtSportTest2";
            this.txtSportTest2.Size = new System.Drawing.Size(101, 25);
            this.txtSportTest2.TabIndex = 9;
            // 
            // txtSportTest1
            // 
            this.txtSportTest1.Location = new System.Drawing.Point(156, 26);
            this.txtSportTest1.Multiline = true;
            this.txtSportTest1.Name = "txtSportTest1";
            this.txtSportTest1.Size = new System.Drawing.Size(101, 25);
            this.txtSportTest1.TabIndex = 10;
            // 
            // txtProjectMark
            // 
            this.txtProjectMark.Location = new System.Drawing.Point(128, 57);
            this.txtProjectMark.Multiline = true;
            this.txtProjectMark.Name = "txtProjectMark";
            this.txtProjectMark.Size = new System.Drawing.Size(101, 25);
            this.txtProjectMark.TabIndex = 11;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(233, 381);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(141, 37);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "compute DP";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.button1_Click);
            // 
            // grpOutPut
            // 
            this.grpOutPut.Controls.Add(this.lblOutPut);
            this.grpOutPut.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOutPut.Location = new System.Drawing.Point(380, 381);
            this.grpOutPut.Name = "grpOutPut";
            this.grpOutPut.Size = new System.Drawing.Size(277, 113);
            this.grpOutPut.TabIndex = 9;
            this.grpOutPut.TabStop = false;
            // 
            // lblOutPut
            // 
            this.lblOutPut.AutoSize = true;
            this.lblOutPut.Location = new System.Drawing.Point(6, 30);
            this.lblOutPut.Name = "lblOutPut";
            this.lblOutPut.Size = new System.Drawing.Size(50, 21);
            this.lblOutPut.TabIndex = 0;
            this.lblOutPut.Text = "*****";
            // 
            // frmDpCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(669, 506);
            this.Controls.Add(this.grpOutPut);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.grpFoundation);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.grpProgramme);
            this.Controls.Add(this.txtTest1);
            this.Controls.Add(this.txtstudNum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "frmDpCalculator";
            this.Text = "DP CALCULATOR";
            this.grpProgramme.ResumeLayout(false);
            this.grpProgramme.PerformLayout();
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.grpFoundation.ResumeLayout(false);
            this.grpFoundation.PerformLayout();
            this.grpOutPut.ResumeLayout(false);
            this.grpOutPut.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtstudNum;
        private System.Windows.Forms.TextBox txtTest1;
        private System.Windows.Forms.GroupBox grpProgramme;
        private System.Windows.Forms.RadioButton radFoundation;
        private System.Windows.Forms.RadioButton radMain;
        private System.Windows.Forms.GroupBox grpMain;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox grpFoundation;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTest2;
        private System.Windows.Forms.TextBox txtSportTest2;
        private System.Windows.Forms.TextBox txtSportTest1;
        private System.Windows.Forms.TextBox txtProjectMark;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox grpOutPut;
        private System.Windows.Forms.Label lblOutPut;
    }
}

