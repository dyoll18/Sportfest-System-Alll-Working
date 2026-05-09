namespace SportfestManagementSystem
{
    partial class frmAwardMedals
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
            this.cmbEvent = new System.Windows.Forms.ComboBox();
            this.dgvAwards = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDeleteAward = new System.Windows.Forms.Button();
            this.cmbParticipant = new System.Windows.Forms.ComboBox();
            this.cmbRanking = new System.Windows.Forms.ComboBox();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblEvent = new System.Windows.Forms.Label();
            this.lblParticipant = new System.Windows.Forms.Label();
            this.lblRanking = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAward = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAwards)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbEvent
            // 
            this.cmbEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEvent.FormattingEnabled = true;
            this.cmbEvent.Location = new System.Drawing.Point(210, 242);
            this.cmbEvent.Name = "cmbEvent";
            this.cmbEvent.Size = new System.Drawing.Size(222, 37);
            this.cmbEvent.TabIndex = 0;
            this.cmbEvent.SelectedIndexChanged += new System.EventHandler(this.cmbEvent_SelectedIndexChanged);
            // 
            // dgvAwards
            // 
            this.dgvAwards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAwards.Location = new System.Drawing.Point(134, 369);
            this.dgvAwards.Name = "dgvAwards";
            this.dgvAwards.RowHeadersWidth = 62;
            this.dgvAwards.RowTemplate.Height = 28;
            this.dgvAwards.Size = new System.Drawing.Size(1069, 323);
            this.dgvAwards.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(715, 746);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(208, 59);
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnDeleteAward
            // 
            this.btnDeleteAward.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteAward.Location = new System.Drawing.Point(417, 746);
            this.btnDeleteAward.Name = "btnDeleteAward";
            this.btnDeleteAward.Size = new System.Drawing.Size(214, 59);
            this.btnDeleteAward.TabIndex = 10;
            this.btnDeleteAward.Text = "Remove Award";
            this.btnDeleteAward.UseVisualStyleBackColor = true;
            this.btnDeleteAward.Click += new System.EventHandler(this.btnDeleteAward_Click);
            // 
            // cmbParticipant
            // 
            this.cmbParticipant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParticipant.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbParticipant.FormattingEnabled = true;
            this.cmbParticipant.Location = new System.Drawing.Point(707, 242);
            this.cmbParticipant.Name = "cmbParticipant";
            this.cmbParticipant.Size = new System.Drawing.Size(222, 37);
            this.cmbParticipant.TabIndex = 12;
            // 
            // cmbRanking
            // 
            this.cmbRanking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRanking.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRanking.FormattingEnabled = true;
            this.cmbRanking.Location = new System.Drawing.Point(1066, 242);
            this.cmbRanking.Name = "cmbRanking";
            this.cmbRanking.Size = new System.Drawing.Size(188, 37);
            this.cmbRanking.TabIndex = 13;
            // 
            // txtScore
            // 
            this.txtScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScore.Location = new System.Drawing.Point(210, 299);
            this.txtScore.Name = "txtScore";
            this.txtScore.Size = new System.Drawing.Size(183, 35);
            this.txtScore.TabIndex = 14;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(998, 746);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(205, 59);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblEvent
            // 
            this.lblEvent.AutoSize = true;
            this.lblEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEvent.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEvent.Location = new System.Drawing.Point(12, 242);
            this.lblEvent.Name = "lblEvent";
            this.lblEvent.Size = new System.Drawing.Size(186, 32);
            this.lblEvent.TabIndex = 16;
            this.lblEvent.Text = "Select Game:";
            // 
            // lblParticipant
            // 
            this.lblParticipant.AutoSize = true;
            this.lblParticipant.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParticipant.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblParticipant.Location = new System.Drawing.Point(463, 242);
            this.lblParticipant.Name = "lblParticipant";
            this.lblParticipant.Size = new System.Drawing.Size(238, 32);
            this.lblParticipant.TabIndex = 17;
            this.lblParticipant.Text = "Participant/Team:";
            // 
            // lblRanking
            // 
            this.lblRanking.AutoSize = true;
            this.lblRanking.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRanking.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblRanking.Location = new System.Drawing.Point(948, 242);
            this.lblRanking.Name = "lblRanking";
            this.lblRanking.Size = new System.Drawing.Size(100, 32);
            this.lblRanking.TabIndex = 18;
            this.lblRanking.Text = "Medal:";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblScore.Location = new System.Drawing.Point(99, 299);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(96, 32);
            this.lblScore.TabIndex = 19;
            this.lblScore.Text = "Score:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(495, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(321, 40);
            this.label1.TabIndex = 20;
            this.label1.Text = "AWARD MEDALS";
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::SportfestManagementSystem.Properties.Resources.final_bg_crop_removebg_preview;
            this.pictureBox6.Location = new System.Drawing.Point(-6, -2);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(1291, 196);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 67;
            this.pictureBox6.TabStop = false;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(529, 825);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(214, 16);
            this.button1.TabIndex = 68;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnAward
            // 
            this.btnAward.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAward.FlatAppearance.BorderColor = System.Drawing.Color.Goldenrod;
            this.btnAward.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAward.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAward.ForeColor = System.Drawing.Color.Olive;
            this.btnAward.Location = new System.Drawing.Point(134, 746);
            this.btnAward.Name = "btnAward";
            this.btnAward.Size = new System.Drawing.Size(217, 59);
            this.btnAward.TabIndex = 69;
            this.btnAward.Text = "Award Medal";
            this.btnAward.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Olive;
            this.button2.Location = new System.Drawing.Point(568, 829);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(151, 13);
            this.button2.TabIndex = 70;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // frmAwardMedals
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1284, 846);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnAward);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblRanking);
            this.Controls.Add(this.lblParticipant);
            this.Controls.Add(this.lblEvent);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.cmbRanking);
            this.Controls.Add(this.cmbParticipant);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDeleteAward);
            this.Controls.Add(this.dgvAwards);
            this.Controls.Add(this.cmbEvent);
            this.Controls.Add(this.pictureBox6);
            this.Name = "frmAwardMedals";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Award Medals";
            this.Load += new System.EventHandler(this.frmAwardMedals_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAwards)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbEvent;
        private System.Windows.Forms.DataGridView dgvAwards;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDeleteAward;
        private System.Windows.Forms.ComboBox cmbParticipant;
        private System.Windows.Forms.ComboBox cmbRanking;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.Label lblParticipant;
        private System.Windows.Forms.Label lblRanking;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnAward;
        private System.Windows.Forms.Button button2;
    }
}