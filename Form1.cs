using System;
using System.Windows.Forms;

namespace NotesApp {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) {
            RefreshNotes();
        }

        private void btnNewNote_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(tbNewNote.Text)) {
                MessageBox.Show("Unesite naziv bilješke.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Notes.AddNote(new Note("", tbNewNote.Text.Trim()));
            tbNewNote.Clear();
            RefreshNotes();
        }

        private void RefreshNotes() {
            lbNotes.Items.Clear();
            var notes = Notes.GetNotes();
            foreach (var note in notes) {
                lbNotes.Items.Add(note);
            }
            tbNote.Clear();
            btnSave.Enabled   = false;
            btnDelete.Enabled = false;
        }

        private void lbNotes_MouseDoubleClick(object sender, MouseEventArgs e) {
            if (lbNotes.SelectedIndex < 0) return;

            var note = Notes.GetNote(((Note)lbNotes.Items[lbNotes.SelectedIndex]).Id);
            tbNote.Text = note.Content;

            btnSave.Enabled   = true;
            btnDelete.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e) {
            if (lbNotes.SelectedIndex < 0) return;

            bool result = Notes.UpdateNote(
                (Note)lbNotes.Items[lbNotes.SelectedIndex],
                tbNote.Text
            );

            if (!result) {
                MessageBox.Show("Greška prilikom pohrane.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            } else {
                MessageBox.Show("Bilješka pohranjena.", "Informacija",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e) {
            if (lbNotes.SelectedIndex < 0) return;

            var note = (Note)lbNotes.Items[lbNotes.SelectedIndex];

            var potvrda = MessageBox.Show(
                $"Jeste li sigurni da želite obrisati bilješku \"{note.Name}\"?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (potvrda == DialogResult.Yes) {
                bool result = Notes.DeleteNote(note.Id);
                if (!result) {
                    MessageBox.Show("Greška prilikom brisanja.", "Greška",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                } else {
                    RefreshNotes();
                }
            }
        }
    }
}
