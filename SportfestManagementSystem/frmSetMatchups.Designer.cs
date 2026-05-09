namespace SportfestManagementSystem
{
    partial class frmSetMatchups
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
            this.lstOpponent1 = new System.Windows.Forms.ListBox();
            this.lstOpponent2 = new System.Windows.Forms.ListBox();
            this.btnSetMatch = new System.Windows.Forms.Button();
            this.dgvMatchups = new System.Windows.Forms.DataGridView();
            this.btnDeleteMatchup = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtRound = new System.Windows.Forms.TextBox();
            this.btnAddOpp1 = new System.Windows.Forms.Button();
            this.btnRemoveOpp2 = new System.Windows.Forms.Button();
            this.btnRemoveOpp1 = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lstAvailable = new System.Windows.Forms.ListBox();
            this.lblOpponent2 = new System.Windows.Forms.Label();
            this.lblOpponent1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatchups)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbEvent
            // 
            this.cmbEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEvent.FormattingEnabled = true;
            this.cmbEvent.Location = new System.Drawing.Point(223, 92);
            this.cmbEvent.Name = "cmbEvent";
            this.cmbEvent.Size = new System.Drawing.Size(238, 37);
            this.cmbEvent.TabIndex = 0;
            this.cmbEvent.SelectedIndexChanged += new System.EventHandler(this.cmbEvent_SelectedIndexChanged);
            // 
            // lstOpponent1
            // 
            this.lstOpponent1.FormattingEnabled = true;
            this.lstOpponent1.ItemHeight = 20;
            this.lstOpponent1.Location = new System.Drawing.Point(421, 220);
            this.lstOpponent1.Name = "lstOpponent1";
            this.lstOpponent1.Size = new System.Drawing.Size(283, 164);
            this.lstOpponent1.TabIndex = 2;
            // 
            // lstOpponent2
            // 
            this.lstOpponent2.FormattingEnabled = true;
            this.lstOpponent2.ItemHeight = 20;
            this.lstOpponent2.Location = new System.Drawing.Point(950, 220);
            this.lstOpponent2.Name = "lstOpponent2";
            this.lstOpponent2.Size = new System.Drawing.Size(316, 164);
            this.lstOpponent2.TabIndex = 3;
            // 
            // btnSetMatch
            // 
            this.btnSetMatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetMatch.Location = new System.Drawing.Point(739, 282);
            this.btnSetMatch.Name = "btnSetMatch";
            this.btnSetMatch.Size = new System.Drawing.Size(184, 59);
            this.btnSetMatch.TabIndex = 4;
            this.btnSetMatch.Text = "Set Match";
            this.btnSetMatch.UseVisualStyleBackColor = true;
            this.btnSetMatch.Click += new System.EventHandler(this.btnSetMatch_Click);
            // 
            // dgvMatchups
            // 
            this.dgvMatchups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatchups.Location = new System.Drawing.Point(134, 482);
            this.dgvMatchups.Name = "dgvMatchups";
            this.dgvMatchups.RowHeadersWidth = 62;
            this.dgvMatchups.RowTemplate.Height = 28;
            this.dgvMatchups.Size = new System.Drawing.Size(1103, 276);
            this.dgvMatchups.TabIndex = 5;
            // 
            // btnDeleteMatchup
            // 
            this.btnDeleteMatchup.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteMatchup.Location = new System.Drawing.Point(281, 781);
            this.btnDeleteMatchup.Name = "btnDeleteMatchup";
            this.btnDeleteMatchup.Size = new System.Drawing.Size(229, 59);
            this.btnDeleteMatchup.TabIndex = 7;
            this.btnDeleteMatchup.Text = "DELETE";
            this.btnDeleteMatchup.UseVisualStyleBackColor = true;
            this.btnDeleteMatchup.Click += new System.EventHandler(this.btnDeleteMatchup_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(935, 781);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(184, 59);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtRound
            // 
            this.txtRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRound.Location = new System.Drawing.Point(707, 99);
            this.txtRound.Name = "txtRound";
            this.txtRound.Size = new System.Drawing.Size(199, 35);
            this.txtRound.TabIndex = 9;
            this.txtRound.Text = "Round 1";
            // 
            // btnAddOpp1
            // 
            this.btnAddOpp1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddOpp1.Location = new System.Drawing.Point(418, 403);
            this.btnAddOpp1.Name = "btnAddOpp1";
            this.btnAddOpp1.Size = new System.Drawing.Size(136, 46);
            this.btnAddOpp1.TabIndex = 10;
            this.btnAddOpp1.Text = "Add Opp 1";
            this.btnAddOpp1.UseVisualStyleBackColor = true;
            this.btnAddOpp1.Click += new System.EventHandler(this.btnAddOpp1_Click);
            // 
            // btnRemoveOpp2
            // 
            this.btnRemoveOpp2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveOpp2.Location = new System.Drawing.Point(950, 403);
            this.btnRemoveOpp2.Name = "btnRemoveOpp2";
            this.btnRemoveOpp2.Size = new System.Drawing.Size(136, 46);
            this.btnRemoveOpp2.TabIndex = 11;
            this.btnRemoveOpp2.Text = "Add Opp 2";
            this.btnRemoveOpp2.UseVisualStyleBackColor = true;
            this.btnRemoveOpp2.Click += new System.EventHandler(this.btnAddOpp2_Click);
            // 
            // btnRemoveOpp1
            // 
            this.btnRemoveOpp1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveOpp1.Location = new System.Drawing.Point(563, 403);
            this.btnRemoveOpp1.Name = "btnRemoveOpp1";
            this.btnRemoveOpp1.Size = new System.Drawing.Size(141, 46);
            this.btnRemoveOpp1.TabIndex = 12;
            this.btnRemoveOpp1.Text = "Remove Opp 1";
            this.btnRemoveOpp1.UseVisualStyleBackColor = true;
            this.btnRemoveOpp1.Click += new System.EventHandler(this.btnRemoveOpp1_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.Location = new System.Drawing.Point(1114, 403);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(152, 46);
            this.btnRemove.TabIndex = 13;
            this.btnRemove.Text = "Remove Opp 2";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailable.Location = new System.Drawing.Point(43, 158);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(163, 32);
            this.lblAvailable.TabIndex = 14;
            this.lblAvailable.Text = "Available: 0";
            // 
            // lstAvailable
            // 
            this.lstAvailable.FormattingEnabled = true;
            this.lstAvailable.ItemHeight = 20;
            this.lstAvailable.Location = new System.Drawing.Point(58, 220);
            this.lstAvailable.Name = "lstAvailable";
            this.lstAvailable.Size = new System.Drawing.Size(283, 164);
            this.lstAvailable.TabIndex = 15;
            // 
            // lblOpponent2
            // 
            this.lblOpponent2.AutoSize = true;
            this.lblOpponent2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpponent2.Location = new System.Drawing.Point(1048, 176);
            this.lblOpponent2.Name = "lblOpponent2";
            this.lblOpponent2.Size = new System.Drawing.Size(118, 32);
            this.lblOpponent2.TabIndex = 16;
            this.lblOpponent2.Text = "Player 2";
            // 
            // lblOpponent1
            // 
            this.lblOpponent1.AutoSize = true;
            this.lblOpponent1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpponent1.Location = new System.Drawing.Point(500, 176);
            this.lblOpponent1.Name = "lblOpponent1";
            this.lblOpponent1.Size = new System.Drawing.Size(118, 32);
            this.lblOpponent1.TabIndex = 17;
            this.lblOpponent1.Text = "Player 1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(80, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 32);
            this.label1.TabIndex = 18;
            this.label1.Text = "Game:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(571, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 32);
            this.label2.TabIndex = 19;
            this.label2.Text = "Round:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(499, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(311, 40);
            this.label3.TabIndex = 20;
            this.label3.Text = "SET MATCHUPS";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Olive;
            this.button1.Location = new System.Drawing.Point(563, 862);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 13);
            this.button1.TabIndex = 69;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // frmSetMatchups
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1328, 875);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblOpponent1);
            this.Controls.Add(this.lblOpponent2);
            this.Controls.Add(this.lstAvailable);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnRemoveOpp1);
            this.Controls.Add(this.btnRemoveOpp2);
            this.Controls.Add(this.btnAddOpp1);
            this.Controls.Add(this.txtRound);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDeleteMatchup);
            this.Controls.Add(this.dgvMatchups);
            this.Controls.Add(this.btnSetMatch);
            this.Controls.Add(this.lstOpponent2);
            this.Controls.Add(this.lstOpponent1);
            this.Controls.Add(this.cmbEvent);
            this.Name = "frmSetMatchups";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Set Matchups";
            this.Load += new System.EventHandler(this.frmSetMatchups_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatchups)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbEvent;
        private System.Windows.Forms.ListBox lstOpponent1;
        private System.Windows.Forms.ListBox lstOpponent2;
        private System.Windows.Forms.Button btnSetMatch;
        private System.Windows.Forms.DataGridView dgvMatchups;
        private System.Windows.Forms.Button btnDeleteMatchup;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtRound;
        private System.Windows.Forms.Button btnAddOpp1;
        private System.Windows.Forms.Button btnRemoveOpp2;
        private System.Windows.Forms.Button btnRemoveOpp1;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.ListBox lstAvailable;
        private System.Windows.Forms.Label lblOpponent2;
        private System.Windows.Forms.Label lblOpponent1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}