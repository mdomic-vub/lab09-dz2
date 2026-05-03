using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NotesApp {
    class Notes {

        public static List<Note> GetNotes() {
            List<Note> notes = new List<Note>();
            string query = "SELECT * FROM Notes ORDER BY Name";

            using (SqlConnection sqlConnection = new SqlConnection(Baza.KonekcijskiString())) {
                SqlDataAdapter adapter = new SqlDataAdapter(query, sqlConnection);
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                foreach (DataRow redak in ds.Tables[0].Rows) {
                    notes.Add(new Note(
                        redak["Id"],
                        redak["Content"],
                        redak["Name"]
                    ));
                }
            }
            return notes;
        }

        public static bool AddNote(Note note) {
            string query = "INSERT INTO Notes (Name, Content) VALUES (@Name, @Content)";

            using (SqlConnection sqlConnection = new SqlConnection(Baza.KonekcijskiString())) {
                using (SqlCommand command = new SqlCommand(query, sqlConnection)) {
                    command.Parameters.AddWithValue("@Name",    note.Name);
                    command.Parameters.AddWithValue("@Content", note.Content);

                    sqlConnection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static Note GetNote(int id) {
            Note note = new Note();
            string query = "SELECT Id, Name, Content FROM Notes WHERE Id = @Id";

            using (SqlConnection sqlConnection = new SqlConnection(Baza.KonekcijskiString())) {
                using (SqlCommand command = new SqlCommand(query, sqlConnection)) {
                    command.Parameters.AddWithValue("@Id", id);

                    sqlConnection.Open();
                    using (SqlDataReader reader = command.ExecuteReader()) {
                        if (reader.Read()) {
                            note = new Note(
                                reader["Id"],
                                reader["Content"],
                                reader["Name"]
                            );
                        }
                    }
                }
            }
            return note;
        }

        public static bool UpdateNote(Note note, string newContent) {
            string query = "UPDATE Notes SET Content = @Content WHERE Id = @Id";

            using (SqlConnection sqlConnection = new SqlConnection(Baza.KonekcijskiString())) {
                using (SqlCommand command = new SqlCommand(query, sqlConnection)) {
                    command.Parameters.AddWithValue("@Content", newContent);
                    command.Parameters.AddWithValue("@Id",      note.Id);

                    sqlConnection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteNote(int id) {
            string query = "DELETE FROM Notes WHERE Id = @Id";

            using (SqlConnection sqlConnection = new SqlConnection(Baza.KonekcijskiString())) {
                using (SqlCommand command = new SqlCommand(query, sqlConnection)) {
                    command.Parameters.AddWithValue("@Id", id);

                    sqlConnection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
