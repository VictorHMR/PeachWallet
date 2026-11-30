using Firebase.Database;
using Firebase.Database.Query;
using Newtonsoft.Json.Linq;
using PeachWallet.Config;
using PeachWallet.Database.Models;
using PeachWallet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeachWallet.Services.Firebase
{
    public class NotesFirebase
    {
        public async Task<List<NotesDTO>> GetNotesFromFirebaseAsync()
        {
            FirebaseClient firebaseClient =
                new FirebaseClient(FirebaseConfig.DatabaseUrl);

            var firebaseData = await firebaseClient
                .Child("notes")
                .OnceAsync<NotasFirebaseDTO>();

            List<NotesDTO> firebaseDataList = firebaseData
                .Where(item => item.Object != null)
                .Select(item => new NotesDTO
                {
                    FirebaseId = item.Key,
                    IdNota = item.Object.id,
                    Title = item.Object.title,
                    Preview = item.Object.preview,
                    Document = item.Object.document?.ToString() ?? "",
                    CreatedAt = DateTimeOffset.FromUnixTimeMilliseconds(item.Object.created_at).LocalDateTime,
                    UpdatedAt = DateTimeOffset.FromUnixTimeMilliseconds(item.Object.updated_at).LocalDateTime
                })
                .ToList();

            return firebaseDataList;
        }

        public async Task<string> AddNoteAsync(NotesDTO note)
        {
            FirebaseClient firebaseClient =
                new FirebaseClient(FirebaseConfig.DatabaseUrl);

            var newNote = new NotasFirebaseDTO
            {
                id = note.IdNota,
                title = note.Title,
                preview = note.Preview,
                document = JObject.Parse(note.Document),
                created_at = new DateTimeOffset(note.CreatedAt).ToUnixTimeMilliseconds(),
                updated_at = new DateTimeOffset(note.UpdatedAt).ToUnixTimeMilliseconds()
            };

            var result = await firebaseClient
                .Child("notes")
                .PostAsync(newNote);

            return result.Key;
        }

        public async Task UpdateNoteAsync(NotesDTO note)
        {
            FirebaseClient firebaseClient =
                new FirebaseClient(FirebaseConfig.DatabaseUrl);
            var newNote = new NotasFirebaseDTO
            {
                title = note.Title,
                preview = note.Preview,
                document = JObject.Parse(note.Document),
                updated_at = new DateTimeOffset(note.UpdatedAt).ToUnixTimeMilliseconds()
            };
            await firebaseClient
                .Child("notes")
                .Child(note.FirebaseId)
                .PutAsync(newNote);
        }

        public async Task DeleteNoteAsync(string firebaseId)
        {
            if (string.IsNullOrWhiteSpace(firebaseId))
                throw new ArgumentException("FirebaseId inválido.", nameof(firebaseId));

            FirebaseClient firebaseClient =
                new FirebaseClient(FirebaseConfig.DatabaseUrl);

            await firebaseClient
                .Child("notes")
                .Child(firebaseId)
                .DeleteAsync();
        }
    }
    class NotasFirebaseDTO
    {
        public int id { get; set; }
        public string title { get; set; } = "";
        public JObject? document { get; set; }
        public string preview { get; set; } = "";
        public long created_at { get; set; }
        public long updated_at { get; set; }
    }
}
