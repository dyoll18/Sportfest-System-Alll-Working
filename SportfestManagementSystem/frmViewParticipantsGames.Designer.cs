namespace SportfestManagementSystem
{
    partial class frmViewParticipantsGames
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
            this.dgvViewParticipantsGames = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtSaecrh = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewParticipantsGames)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvViewParticipantsGames
            // 
            this.dgvViewParticipantsGames.AllowUserToAddRows = false;
            this.dgvViewParticipantsGames.AllowUserToDeleteRows = false;
            this.dgvViewParticipantsGames.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewParticipantsGames.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.dgvViewParticipantsGames.Location = new System.Drawing.Point(61, 126);
            this.dgvViewParticipantsGames.Name = "dgvViewParticipantsGames";
            this.dgvViewParticipantsGames.ReadOnly = true;
            this.dgvViewParticipantsGames.RowHeadersWidth = 62;
            this.dgvViewParticipantsGames.RowTemplate.Height = 28;
            this.dgvViewParticipantsGames.Size = new System.Drawing.Size(1078, 469);
            this.dgvViewParticipantsGames.TabIndex = 0;
            this.dgvViewParticipantsGames.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvViewGames_CellContentClick);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(257, 40);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(207, 53);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // txtSaecrh
            // 
            this.txtSaecrh.AutoSize = true;
            this.txtSaecrh.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSaecrh.Location = new System.Drawing.Point(53, 40);
            this.txtSaecrh.Name = "txtSaecrh";
            this.txtSaecrh.Size = new System.Drawing.Size(158, 46);
            this.txtSaecrh.TabIndex = 4;
            this.txtSaecrh.Text = "Search:";
            this.txtSaecrh.Click += new System.EventHandler(this.txtSaecrh_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(517, 40);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(198, 59);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Olive;
            this.button1.Location = new System.Drawing.Point(553, 635);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 13);
            this.button1.TabIndex = 69;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // frmViewParticipantsGames
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1185, 649);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.txtSaecrh);
            this.Controls.Add(this.dgvViewParticipantsGames);
            this.Name = "frmViewParticipantsGames";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Games";
            this.Load += new System.EventHandler(this.frmViewGames_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewParticipantsGames)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvViewParticipantsGames;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label txtSaecrh;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button button1;
    }
}