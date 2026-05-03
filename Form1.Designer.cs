namespace NotesApp {
    partial class Form1 {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.lbNotes    = new System.Windows.Forms.ListBox();
            this.tbNewNote  = new System.Windows.Forms.TextBox();
            this.btnNewNote = new System.Windows.Forms.Button();
            this.tbNote     = new System.Windows.Forms.TextBox();
            this.btnSave    = new System.Windows.Forms.Button();
            this.btnDelete  = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lbNotes.FormattingEnabled = true;
            this.lbNotes.Location = new System.Drawing.Point(12, 12);
            this.lbNotes.Name = "lbNotes";
            this.lbNotes.Size = new System.Drawing.Size(180, 459);
            this.lbNotes.TabIndex = 0;
            this.lbNotes.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbNotes_MouseDoubleClick);

            this.tbNewNote.Location = new System.Drawing.Point(12, 478);
            this.tbNewNote.Name = "tbNewNote";
            this.tbNewNote.Size = new System.Drawing.Size(180, 20);
            this.tbNewNote.TabIndex = 1;

            this.btnNewNote.Location = new System.Drawing.Point(12, 504);
            this.btnNewNote.Name = "btnNewNote";
            this.btnNewNote.Size = new System.Drawing.Size(180, 34);
            this.btnNewNote.TabIndex = 2;
            this.btnNewNote.Text = "Nova bilješka";
            this.btnNewNote.UseVisualStyleBackColor = true;
            this.btnNewNote.Click += new System.EventHandler(this.btnNewNote_Click);

            this.tbNote.Location = new System.Drawing.Point(204, 12);
            this.tbNote.Multiline = true;
            this.tbNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbNote.Name = "tbNote";
            this.tbNote.Size = new System.Drawing.Size(631, 485);
            this.tbNote.TabIndex = 3;

            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(665, 504);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(170, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Pohrani";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(489, 504);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(170, 34);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Obriši bilješku";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 550);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbNote);
            this.Controls.Add(this.btnNewNote);
            this.Controls.Add(this.tbNewNote);
            this.Controls.Add(this.lbNotes);
            this.MinimumSize = new System.Drawing.Size(864, 589);
            this.Name = "Form1";
            this.Text = "NotesApp";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox lbNotes;
        private System.Windows.Forms.TextBox tbNewNote;
        private System.Windows.Forms.Button  btnNewNote;
        private System.Windows.Forms.TextBox tbNote;
        private System.Windows.Forms.Button  btnSave;
        private System.Windows.Forms.Button  btnDelete;
    }
}
