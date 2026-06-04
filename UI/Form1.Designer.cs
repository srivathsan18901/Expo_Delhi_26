namespace Expo_2026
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            groupBox5 = new GroupBox();
            Result_PB = new PictureBox();
            groupBox4 = new GroupBox();
            Live_PB = new PictureBox();
            panel5 = new Panel();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            Z_TB = new RichTextBox();
            Y_TB = new RichTextBox();
            X_TB = new RichTextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel4 = new Panel();
            groupBox1 = new GroupBox();
            comboBox1 = new ComboBox();
            label2 = new Label();
            CamSts_lbl = new Label();
            Capture_Btn = new Button();
            Load_PB = new PictureBox();
            CnctCam_Btn = new Button();
            panel3 = new Panel();
            groupBox3 = new GroupBox();
            SavePLC_Btn = new Button();
            Load_Btn = new Button();
            groupBox6 = new GroupBox();
            Write_Btn = new Button();
            Read_Btn = new Button();
            ZVal_TB = new TextBox();
            YVal_TB = new TextBox();
            XVal_TB = new TextBox();
            CapVal_TB = new TextBox();
            Zplc_TB = new TextBox();
            Yplc_TB = new TextBox();
            Xplc_TB = new TextBox();
            CapPlc_TB = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            PLCStatus_Lbl = new Label();
            IP_TB = new TextBox();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Result_PB).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Live_PB).BeginInit();
            panel5.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Load_PB).BeginInit();
            panel3.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1238, 63);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(547, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(39, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(588, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(135, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(groupBox5);
            panel2.Controls.Add(groupBox4);
            panel2.Controls.Add(panel5);
            panel2.Location = new Point(3, 66);
            panel2.Name = "panel2";
            panel2.Size = new Size(833, 603);
            panel2.TabIndex = 1;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(Result_PB);
            groupBox5.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            groupBox5.ForeColor = SystemColors.HotTrack;
            groupBox5.Location = new Point(412, 3);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(416, 369);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Result Image";
            // 
            // Result_PB
            // 
            Result_PB.Image = (Image)resources.GetObject("Result_PB.Image");
            Result_PB.Location = new Point(6, 21);
            Result_PB.Name = "Result_PB";
            Result_PB.Size = new Size(407, 341);
            Result_PB.SizeMode = PictureBoxSizeMode.StretchImage;
            Result_PB.TabIndex = 0;
            Result_PB.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(Live_PB);
            groupBox4.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            groupBox4.ForeColor = Color.White;
            groupBox4.Location = new Point(0, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(406, 369);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Live Image";
            // 
            // Live_PB
            // 
            Live_PB.Image = (Image)resources.GetObject("Live_PB.Image");
            Live_PB.Location = new Point(4, 21);
            Live_PB.Name = "Live_PB";
            Live_PB.Size = new Size(396, 341);
            Live_PB.SizeMode = PictureBoxSizeMode.StretchImage;
            Live_PB.TabIndex = 1;
            Live_PB.TabStop = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(groupBox2);
            panel5.Location = new Point(3, 375);
            panel5.Name = "panel5";
            panel5.Size = new Size(826, 222);
            panel5.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(Z_TB);
            groupBox2.Controls.Add(Y_TB);
            groupBox2.Controls.Add(X_TB);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            groupBox2.ForeColor = SystemColors.ButtonHighlight;
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(819, 212);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Box Position";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(227, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(586, 161);
            dataGridView1.TabIndex = 6;
            // 
            // Z_TB
            // 
            Z_TB.BorderStyle = BorderStyle.None;
            Z_TB.Location = new Point(51, 168);
            Z_TB.Name = "Z_TB";
            Z_TB.ReadOnly = true;
            Z_TB.Size = new Size(133, 28);
            Z_TB.TabIndex = 5;
            Z_TB.Text = "";
            // 
            // Y_TB
            // 
            Y_TB.BorderStyle = BorderStyle.None;
            Y_TB.Location = new Point(51, 100);
            Y_TB.Name = "Y_TB";
            Y_TB.ReadOnly = true;
            Y_TB.Size = new Size(133, 28);
            Y_TB.TabIndex = 4;
            Y_TB.Text = "";
            // 
            // X_TB
            // 
            X_TB.BorderStyle = BorderStyle.None;
            X_TB.Location = new Point(51, 35);
            X_TB.Name = "X_TB";
            X_TB.ReadOnly = true;
            X_TB.Size = new Size(133, 28);
            X_TB.TabIndex = 3;
            X_TB.Text = "";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label5.Location = new Point(16, 168);
            label5.Name = "label5";
            label5.Size = new Size(20, 21);
            label5.TabIndex = 2;
            label5.Text = "Z";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(16, 104);
            label4.Name = "label4";
            label4.Size = new Size(20, 21);
            label4.TabIndex = 1;
            label4.Text = "Y";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(16, 37);
            label3.Name = "label3";
            label3.Size = new Size(20, 21);
            label3.TabIndex = 0;
            label3.Text = "X";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.Controls.Add(groupBox1);
            panel4.Location = new Point(842, 69);
            panel4.Name = "panel4";
            panel4.Size = new Size(395, 168);
            panel4.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(CamSts_lbl);
            groupBox1.Controls.Add(Capture_Btn);
            groupBox1.Controls.Add(Load_PB);
            groupBox1.Controls.Add(CnctCam_Btn);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.HotTrack;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(389, 161);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Controls";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(118, 68);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 25);
            comboBox1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 72);
            label2.Name = "label2";
            label2.Size = new Size(102, 17);
            label2.TabIndex = 5;
            label2.Text = "PICTURE MODE";
            // 
            // CamSts_lbl
            // 
            CamSts_lbl.AutoSize = true;
            CamSts_lbl.Location = new Point(152, 32);
            CamSts_lbl.Name = "CamSts_lbl";
            CamSts_lbl.Size = new Size(41, 17);
            CamSts_lbl.TabIndex = 4;
            CamSts_lbl.Text = "Status";
            // 
            // Capture_Btn
            // 
            Capture_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Capture_Btn.Location = new Point(10, 103);
            Capture_Btn.Name = "Capture_Btn";
            Capture_Btn.Size = new Size(105, 33);
            Capture_Btn.TabIndex = 3;
            Capture_Btn.Text = "CAPTURE";
            Capture_Btn.UseVisualStyleBackColor = true;
            Capture_Btn.Click += Capture_Btn_Click;
            // 
            // Load_PB
            // 
            Load_PB.BackgroundImageLayout = ImageLayout.None;
            Load_PB.Image = (Image)resources.GetObject("Load_PB.Image");
            Load_PB.Location = new Point(116, 26);
            Load_PB.Name = "Load_PB";
            Load_PB.Size = new Size(30, 29);
            Load_PB.SizeMode = PictureBoxSizeMode.StretchImage;
            Load_PB.TabIndex = 2;
            Load_PB.TabStop = false;
            // 
            // CnctCam_Btn
            // 
            CnctCam_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            CnctCam_Btn.Location = new Point(6, 24);
            CnctCam_Btn.Name = "CnctCam_Btn";
            CnctCam_Btn.Size = new Size(105, 33);
            CnctCam_Btn.TabIndex = 0;
            CnctCam_Btn.Text = "CONNECT";
            CnctCam_Btn.UseVisualStyleBackColor = true;
            CnctCam_Btn.Click += CnctCam_Btn_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Controls.Add(groupBox3);
            panel3.Location = new Point(842, 240);
            panel3.Name = "panel3";
            panel3.Size = new Size(396, 429);
            panel3.TabIndex = 2;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(SavePLC_Btn);
            groupBox3.Controls.Add(Load_Btn);
            groupBox3.Controls.Add(groupBox6);
            groupBox3.Controls.Add(PLCStatus_Lbl);
            groupBox3.Controls.Add(IP_TB);
            groupBox3.Controls.Add(label6);
            groupBox3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            groupBox3.ForeColor = SystemColors.HotTrack;
            groupBox3.Location = new Point(4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(385, 423);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "PLC Controls";
            // 
            // SavePLC_Btn
            // 
            SavePLC_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            SavePLC_Btn.Location = new Point(187, 365);
            SavePLC_Btn.Name = "SavePLC_Btn";
            SavePLC_Btn.Size = new Size(69, 33);
            SavePLC_Btn.TabIndex = 18;
            SavePLC_Btn.Text = "SAVE";
            SavePLC_Btn.UseVisualStyleBackColor = true;
            SavePLC_Btn.Click += SavePLC_Btn_Click;
            // 
            // Load_Btn
            // 
            Load_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Load_Btn.Location = new Point(112, 365);
            Load_Btn.Name = "Load_Btn";
            Load_Btn.Size = new Size(69, 33);
            Load_Btn.TabIndex = 17;
            Load_Btn.Text = "LOAD";
            Load_Btn.UseVisualStyleBackColor = true;
            Load_Btn.Click += Load_Btn_Click;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(Write_Btn);
            groupBox6.Controls.Add(Read_Btn);
            groupBox6.Controls.Add(ZVal_TB);
            groupBox6.Controls.Add(YVal_TB);
            groupBox6.Controls.Add(XVal_TB);
            groupBox6.Controls.Add(CapVal_TB);
            groupBox6.Controls.Add(Zplc_TB);
            groupBox6.Controls.Add(Yplc_TB);
            groupBox6.Controls.Add(Xplc_TB);
            groupBox6.Controls.Add(CapPlc_TB);
            groupBox6.Controls.Add(label11);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(label9);
            groupBox6.Controls.Add(label8);
            groupBox6.ForeColor = SystemColors.HotTrack;
            groupBox6.Location = new Point(6, 102);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(373, 246);
            groupBox6.TabIndex = 3;
            groupBox6.TabStop = false;
            groupBox6.Text = "Data Controls";
            // 
            // Write_Btn
            // 
            Write_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Write_Btn.Location = new Point(292, 195);
            Write_Btn.Name = "Write_Btn";
            Write_Btn.Size = new Size(69, 33);
            Write_Btn.TabIndex = 15;
            Write_Btn.Text = "WRITE";
            Write_Btn.UseVisualStyleBackColor = true;
            Write_Btn.Click += Write_Btn_Click;
            // 
            // Read_Btn
            // 
            Read_Btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Read_Btn.Location = new Point(217, 195);
            Read_Btn.Name = "Read_Btn";
            Read_Btn.Size = new Size(69, 33);
            Read_Btn.TabIndex = 7;
            Read_Btn.Text = "READ";
            Read_Btn.UseVisualStyleBackColor = true;
            Read_Btn.Click += Read_Btn_Click;
            // 
            // ZVal_TB
            // 
            ZVal_TB.BorderStyle = BorderStyle.FixedSingle;
            ZVal_TB.Location = new Point(269, 153);
            ZVal_TB.Name = "ZVal_TB";
            ZVal_TB.Size = new Size(92, 25);
            ZVal_TB.TabIndex = 14;
            // 
            // YVal_TB
            // 
            YVal_TB.BorderStyle = BorderStyle.FixedSingle;
            YVal_TB.Location = new Point(269, 117);
            YVal_TB.Name = "YVal_TB";
            YVal_TB.Size = new Size(92, 25);
            YVal_TB.TabIndex = 13;
            // 
            // XVal_TB
            // 
            XVal_TB.BorderStyle = BorderStyle.FixedSingle;
            XVal_TB.Location = new Point(269, 78);
            XVal_TB.Name = "XVal_TB";
            XVal_TB.Size = new Size(92, 25);
            XVal_TB.TabIndex = 12;
            // 
            // CapVal_TB
            // 
            CapVal_TB.BorderStyle = BorderStyle.FixedSingle;
            CapVal_TB.Location = new Point(269, 39);
            CapVal_TB.Name = "CapVal_TB";
            CapVal_TB.Size = new Size(92, 25);
            CapVal_TB.TabIndex = 11;
            // 
            // Zplc_TB
            // 
            Zplc_TB.BorderStyle = BorderStyle.FixedSingle;
            Zplc_TB.Location = new Point(86, 153);
            Zplc_TB.Name = "Zplc_TB";
            Zplc_TB.Size = new Size(172, 25);
            Zplc_TB.TabIndex = 10;
            // 
            // Yplc_TB
            // 
            Yplc_TB.BorderStyle = BorderStyle.FixedSingle;
            Yplc_TB.Location = new Point(86, 117);
            Yplc_TB.Name = "Yplc_TB";
            Yplc_TB.Size = new Size(172, 25);
            Yplc_TB.TabIndex = 9;
            // 
            // Xplc_TB
            // 
            Xplc_TB.BorderStyle = BorderStyle.FixedSingle;
            Xplc_TB.Location = new Point(86, 78);
            Xplc_TB.Name = "Xplc_TB";
            Xplc_TB.Size = new Size(172, 25);
            Xplc_TB.TabIndex = 8;
            // 
            // CapPlc_TB
            // 
            CapPlc_TB.BorderStyle = BorderStyle.FixedSingle;
            CapPlc_TB.Location = new Point(86, 39);
            CapPlc_TB.Name = "CapPlc_TB";
            CapPlc_TB.Size = new Size(172, 25);
            CapPlc_TB.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label11.Location = new Point(32, 159);
            label11.Name = "label11";
            label11.Size = new Size(16, 17);
            label11.TabIndex = 7;
            label11.Text = "Z";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label10.Location = new Point(32, 119);
            label10.Name = "label10";
            label10.Size = new Size(16, 17);
            label10.TabIndex = 6;
            label10.Text = "Y";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label9.Location = new Point(32, 80);
            label9.Name = "label9";
            label9.Size = new Size(17, 17);
            label9.TabIndex = 5;
            label9.Text = "X";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label8.Location = new Point(12, 41);
            label8.Name = "label8";
            label8.Size = new Size(57, 17);
            label8.TabIndex = 4;
            label8.Text = "Capture";
            // 
            // PLCStatus_Lbl
            // 
            PLCStatus_Lbl.AutoSize = true;
            PLCStatus_Lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            PLCStatus_Lbl.Location = new Point(153, 29);
            PLCStatus_Lbl.Name = "PLCStatus_Lbl";
            PLCStatus_Lbl.Size = new Size(47, 17);
            PLCStatus_Lbl.TabIndex = 2;
            PLCStatus_Lbl.Text = "Status";
            // 
            // IP_TB
            // 
            IP_TB.BorderStyle = BorderStyle.FixedSingle;
            IP_TB.Location = new Point(54, 63);
            IP_TB.Name = "IP_TB";
            IP_TB.Size = new Size(305, 25);
            IP_TB.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label6.Location = new Point(18, 67);
            label6.Name = "label6";
            label6.Size = new Size(24, 17);
            label6.TabIndex = 0;
            label6.Text = "IP ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1242, 670);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "Vision_UI";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Result_PB).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Live_PB).EndInit();
            panel5.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Load_PB).EndInit();
            panel3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private GroupBox groupBox1;
        private PictureBox Load_PB;
        private Button CnctCam_Btn;
        private Panel panel5;
        private GroupBox groupBox2;
        private Button Capture_Btn;
        private Label CamSts_lbl;
        private GroupBox groupBox3;
        private Label label2;
        private ComboBox comboBox1;
        private RichTextBox Z_TB;
        private RichTextBox Y_TB;
        private RichTextBox X_TB;
        private Label label5;
        private Label label4;
        private Label label3;
        private DataGridView dataGridView1;
        private GroupBox groupBox5;
        private GroupBox groupBox4;
        private PictureBox Result_PB;
        private PictureBox Live_PB;
        private TextBox IP_TB;
        private Label label6;
        private GroupBox groupBox6;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label PLCStatus_Lbl;
        private Button Write_Btn;
        private Button Read_Btn;
        private TextBox ZVal_TB;
        private TextBox YVal_TB;
        private TextBox XVal_TB;
        private TextBox CapVal_TB;
        private TextBox Zplc_TB;
        private TextBox Yplc_TB;
        private TextBox Xplc_TB;
        private TextBox CapPlc_TB;
        private Button Load_Btn;
        private Button SavePLC_Btn;
    }
}
