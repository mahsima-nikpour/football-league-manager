namespace FinalProject2
{
    partial class MatchesFrm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WeekNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HomeTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AwayTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MatchDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HomeGoals = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AwayGoals = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnInsertScores = new System.Windows.Forms.Button();
            this.btnInsertDate = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.WeekNumber,
            this.HomeTeam,
            this.AwayTeam,
            this.MatchDate,
            this.HomeGoals,
            this.AwayGoals});
            this.dataGridView1.Location = new System.Drawing.Point(4, 35);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(903, 317);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "MatchId";
            this.Column1.HeaderText = "MatchId";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Visible = false;
            // 
            // WeekNumber
            // 
            this.WeekNumber.DataPropertyName = "WeekNumber";
            this.WeekNumber.HeaderText = "شمارهء هفته";
            this.WeekNumber.Name = "WeekNumber";
            this.WeekNumber.ReadOnly = true;
            // 
            // HomeTeam
            // 
            this.HomeTeam.DataPropertyName = "HomeTeamName";
            this.HomeTeam.HeaderText = "تیم میزبان";
            this.HomeTeam.Name = "HomeTeam";
            this.HomeTeam.ReadOnly = true;
            // 
            // AwayTeam
            // 
            this.AwayTeam.DataPropertyName = "AwayTeamName";
            this.AwayTeam.HeaderText = "تیم مهمان";
            this.AwayTeam.Name = "AwayTeam";
            this.AwayTeam.ReadOnly = true;
            // 
            // MatchDate
            // 
            this.MatchDate.DataPropertyName = "MatchDate";
            this.MatchDate.HeaderText = "تاریخ و ساعت بازی";
            this.MatchDate.Name = "MatchDate";
            this.MatchDate.ReadOnly = true;
            // 
            // HomeGoals
            // 
            this.HomeGoals.DataPropertyName = "HomeGoals";
            this.HomeGoals.HeaderText = "گل های میزبان";
            this.HomeGoals.Name = "HomeGoals";
            this.HomeGoals.ReadOnly = true;
            // 
            // AwayGoals
            // 
            this.AwayGoals.DataPropertyName = "AwayGoals";
            this.AwayGoals.HeaderText = "گل های مهمان";
            this.AwayGoals.Name = "AwayGoals";
            this.AwayGoals.ReadOnly = true;
            // 
            // btnInsertScores
            // 
            this.btnInsertScores.BackColor = System.Drawing.Color.White;
            this.btnInsertScores.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnInsertScores.Location = new System.Drawing.Point(709, 5);
            this.btnInsertScores.Name = "btnInsertScores";
            this.btnInsertScores.Size = new System.Drawing.Size(91, 23);
            this.btnInsertScores.TabIndex = 3;
            this.btnInsertScores.Text = "ثبت نتایج بازی";
            this.btnInsertScores.UseVisualStyleBackColor = false;
            this.btnInsertScores.Click += new System.EventHandler(this.btnInsertScores_Click);
            // 
            // btnInsertDate
            // 
            this.btnInsertDate.BackColor = System.Drawing.Color.White;
            this.btnInsertDate.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnInsertDate.Location = new System.Drawing.Point(806, 5);
            this.btnInsertDate.Name = "btnInsertDate";
            this.btnInsertDate.Size = new System.Drawing.Size(101, 23);
            this.btnInsertDate.TabIndex = 4;
            this.btnInsertDate.Text = "ثبت تاریخ بازی";
            this.btnInsertDate.UseVisualStyleBackColor = false;
            this.btnInsertDate.Click += new System.EventHandler(this.btnInsertScors_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnExit.Location = new System.Drawing.Point(850, 369);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(57, 23);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "خروج";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MatchesFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.ClientSize = new System.Drawing.Size(913, 400);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnInsertDate);
            this.Controls.Add(this.btnInsertScores);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "MatchesFrm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "جدول مسابقات";
            this.Load += new System.EventHandler(this.MatchesFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnInsertScores;
        private System.Windows.Forms.Button btnInsertDate;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn WeekNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomeTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn AwayTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn MatchDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomeGoals;
        private System.Windows.Forms.DataGridViewTextBoxColumn AwayGoals;
    }
}