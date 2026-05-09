namespace SportfestManagementSystem
{
    partial class frmTeamMatchups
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
            this.cmbEvent = new System.Windows.Forms.ComboBox();
            this.txtRound = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lstTeam1 = new System.Windows.Forms.ListBox();
            this.lstTeam2 = new System.Windows.Forms.ListBox();
            this.btnCreateMatchup = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvMatchups = new System.Windows.Forms.DataGridView();
            this.btnSetWinner = new System.Windows.Forms.Button();
            this.btnDeleteMatchup = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatchups)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(45, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Game:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(553, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Round:";
            // 
            // cmbEvent
            // 
            this.cmbEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEvent.FormattingEnabled = true;
            this.cmbEvent.Location = new System.Drawing.Point(159, 119);
            this.cmbEvent.Name = "cmbEvent";
            this.cmbEvent.Size = new System.Drawing.Size(214, 40);
            this.cmbEvent.TabIndex = 2;
            this.cmbEvent.SelectedIndexChanged += new System.EventHandler(this.cmbEvent_SelectedIndexChanged);
            // 
            // txtRound
            // 
            this.txtRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRound.Location = new System.Drawing.Point(694, 122);
            this.txtRound.Name = "txtRound";
            this.txtRound.Size = new System.Drawing.Size(214, 39);
            this.txtRound.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(153, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(196, 32);
            this.label3.TabIndex = 4;
            this.label3.Text = "Select Team 1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(688, 203);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(196, 32);
            this.label4.TabIndex = 5;
            this.label4.Text = "Select Team 2";
            // 
            // lstTeam1
            // 
            this.lstTeam1.FormattingEnabled = true;
            this.lstTeam1.ItemHeight = 20;
            this.lstTeam1.Location = new System.Drawing.Point(120, 252);
            this.lstTeam1.Name = "lstTeam1";
            this.lstTeam1.Size = new System.Drawing.Size(253, 144);
            this.lstTeam1.TabIndex = 6;
            // 
            // lstTeam2
            // 
            this.lstTeam2.FormattingEnabled = true;
            this.lstTeam2.ItemHeight = 20;
            this.lstTeam2.Location = new System.Drawing.Point(659, 252);
            this.lstTeam2.Name = "lstTeam2";
            this.lstTeam2.Size = new System.Drawing.Size(274, 144);
            this.lstTeam2.TabIndex = 7;
            // 
            // btnCreateMatchup
            // 
            this.btnCreateMatchup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateMatchup.Location = new System.Drawing.Point(411, 290);
            this.btnCreateMatchup.Name = "btnCreateMatchup";
            this.btnCreateMatchup.Size = new System.Drawing.Size(220, 61);
            this.btnCreateMatchup.TabIndex = 8;
            this.btnCreateMatchup.Text = "CREATE MATCUP";
            this.btnCreateMatchup.UseVisualStyleBackColor = true;
            this.btnCreateMatchup.Click += new System.EventHandler(this.btnCreateMatchup_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(105, 433);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(245, 32);
            this.label5.TabIndex = 9;
            this.label5.Text = "Existing Matchups";
            // 
            // dgvMatchups
            // 
            this.dgvMatchups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatchups.Location = new System.Drawing.Point(107, 495);
            this.dgvMatchups.Name = "dgvMatchups";
            this.dgvMatchups.RowHeadersWidth = 62;
            this.dgvMatchups.RowTemplate.Height = 28;
            this.dgvMatchups.Size = new System.Drawing.Size(835, 231);
            this.dgvMatchups.TabIndex = 10;
            // 
            // btnSetWinner
            // 
            this.btnSetWinner.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetWinner.Location = new System.Drawing.Point(35, 15);
            this.btnSetWinner.Name = "btnSetWinner";
            this.btnSetWinner.Size = new System.Drawing.Size(188, 61);
            this.btnSetWinner.TabIndex = 11;
            this.btnSetWinner.Text = "SET WINNER";
            this.btnSetWinner.UseVisualStyleBackColor = true;
            this.btnSetWinner.Visible = false;
            
            // 
            // btnDeleteMatchup
            // 
            this.btnDeleteMatchup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteMatchup.Location = new System.Drawing.Point(148, 753);
            this.btnDeleteMatchup.Name = "btnDeleteMatchup";
            this.btnDeleteMatchup.Size = new System.Drawing.Size(181, 61);
            this.btnDeleteMatchup.TabIndex = 12;
            this.btnDeleteMatchup.Text = "DELETE";
            this.btnDeleteMatchup.UseVisualStyleBackColor = true;
            this.btnDeleteMatchup.Click += new System.EventHandler(this.btnDeleteMatchup_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(718, 753);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(181, 61);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(431, 753);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(181, 61);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(419, 433);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(256, 32);
            this.lblStatus.TabIndex = 15;
            this.lblStatus.Text = "Available Teams: 0";
            this.lblStatus.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(333, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(342, 40);
            this.label6.TabIndex = 16;
            this.label6.Text = "TEAM MATCHUPS";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Olive;
            this.button1.Location = new System.Drawing.Point(431, 828);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 13);
            this.button1.TabIndex = 69;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // frmTeamMatchups
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1037, 844);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDeleteMatchup);
            this.Controls.Add(this.btnSetWinner);
            this.Controls.Add(this.dgvMatchups);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnCreateMatchup);
            this.Controls.Add(this.lstTeam2);
            this.Controls.Add(this.lstTeam1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtRound);
            this.Controls.Add(this.cmbEvent);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmTeamMatchups";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Team Matchups";
            this.Load += new System.EventHandler(this.frmTeamMatchups_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatchups)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEvent;
        private System.Windows.Forms.TextBox txtRound;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox lstTeam1;
        private System.Windows.Forms.ListBox lstTeam2;
        private System.Windows.Forms.Button btnCreateMatchup;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvMatchups;
        private System.Windows.Forms.Button btnSetWinner;
        private System.Windows.Forms.Button btnDeleteMatchup;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
    }
}