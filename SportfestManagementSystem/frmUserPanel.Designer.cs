namespace SportfestManagementSystem
{
    partial class frmUserPanel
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
            this.btnViewEvents = new System.Windows.Forms.Button();
            this.btnMyProfile = new System.Windows.Forms.Button();
            this.btnViewParticipant = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnViewEvents
            // 
            this.btnViewEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewEvents.Location = new System.Drawing.Point(52, 29);
            this.btnViewEvents.Name = "btnViewEvents";
            this.btnViewEvents.Size = new System.Drawing.Size(335, 42);
            this.btnViewEvents.TabIndex = 0;
            this.btnViewEvents.Text = "VIEW EVENTS";
            this.btnViewEvents.UseVisualStyleBackColor = true;
            // 
            // btnMyProfile
            // 
            this.btnMyProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyProfile.Location = new System.Drawing.Point(414, 88);
            this.btnMyProfile.Name = "btnMyProfile";
            this.btnMyProfile.Size = new System.Drawing.Size(266, 89);
            this.btnMyProfile.TabIndex = 1;
            this.btnMyProfile.Text = "MY PROFILE";
            this.btnMyProfile.UseVisualStyleBackColor = true;
            // 
            // btnViewParticipant
            // 
            this.btnViewParticipant.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewParticipant.Location = new System.Drawing.Point(113, 152);
            this.btnViewParticipant.Name = "btnViewParticipant";
            this.btnViewParticipant.Size = new System.Drawing.Size(274, 88);
            this.btnViewParticipant.TabIndex = 2;
            this.btnViewParticipant.Text = "VIEW PARTICPANTS";
            this.btnViewParticipant.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(444, 255);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(205, 54);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // frmUserPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnViewParticipant);
            this.Controls.Add(this.btnMyProfile);
            this.Controls.Add(this.btnViewEvents);
            this.Name = "frmUserPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Panel - Sportfest Management System";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnViewEvents;
        private System.Windows.Forms.Button btnMyProfile;
        private System.Windows.Forms.Button btnViewParticipant;
        private System.Windows.Forms.Button btnLogout;
    }
}