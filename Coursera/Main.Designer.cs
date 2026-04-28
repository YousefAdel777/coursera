
namespace Coursera
{
    partial class Main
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.coursesReportBtn = new System.Windows.Forms.Button();
            this.enrollmentReportBtn = new System.Windows.Forms.Button();
            this.manageEnrollmentBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.coursesReportBtn);
            this.panel1.Controls.Add(this.enrollmentReportBtn);
            this.panel1.Controls.Add(this.manageEnrollmentBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(581, 281);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 40);
            this.button1.TabIndex = 4;
            this.button1.Text = "Manage Users (Disconnected Mode)";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // coursesReportBtn
            // 
            this.coursesReportBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.coursesReportBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.coursesReportBtn.ForeColor = System.Drawing.Color.White;
            this.coursesReportBtn.Location = new System.Drawing.Point(438, 281);
            this.coursesReportBtn.Name = "coursesReportBtn";
            this.coursesReportBtn.Size = new System.Drawing.Size(123, 40);
            this.coursesReportBtn.TabIndex = 3;
            this.coursesReportBtn.Text = "Courses Report";
            this.coursesReportBtn.UseVisualStyleBackColor = true;
            this.coursesReportBtn.Click += new System.EventHandler(this.coursesReportBtn_Click);
            // 
            // enrollmentReportBtn
            // 
            this.enrollmentReportBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.enrollmentReportBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.enrollmentReportBtn.ForeColor = System.Drawing.Color.White;
            this.enrollmentReportBtn.Location = new System.Drawing.Point(288, 281);
            this.enrollmentReportBtn.Name = "enrollmentReportBtn";
            this.enrollmentReportBtn.Size = new System.Drawing.Size(123, 40);
            this.enrollmentReportBtn.TabIndex = 2;
            this.enrollmentReportBtn.Text = "Enrollment Report";
            this.enrollmentReportBtn.UseVisualStyleBackColor = true;
            this.enrollmentReportBtn.Click += new System.EventHandler(this.enrollmentReportBtn_Click);
            // 
            // manageEnrollmentBtn
            // 
            this.manageEnrollmentBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.manageEnrollmentBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.manageEnrollmentBtn.ForeColor = System.Drawing.Color.White;
            this.manageEnrollmentBtn.Location = new System.Drawing.Point(102, 281);
            this.manageEnrollmentBtn.Name = "manageEnrollmentBtn";
            this.manageEnrollmentBtn.Size = new System.Drawing.Size(160, 40);
            this.manageEnrollmentBtn.TabIndex = 1;
            this.manageEnrollmentBtn.Text = "Manage Courses and Enrollment (Connected Mode)";
            this.manageEnrollmentBtn.UseVisualStyleBackColor = true;
            this.manageEnrollmentBtn.Click += new System.EventHandler(this.manageEnrollmentBtn_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(329, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 37);
            this.label1.TabIndex = 5;
            this.label1.Text = "Coursera";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "Main";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button coursesReportBtn;
        private System.Windows.Forms.Button enrollmentReportBtn;
        private System.Windows.Forms.Button manageEnrollmentBtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
    }
}