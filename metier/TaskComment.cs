using System;
using System.Text.Json.Serialization;

namespace metier
{
    public class TaskComment
    {
        public int Id { get; set; }

        // 🔗 Relation avec la tâche
        public int TaskItemId { get; set; }

        [JsonIgnore]
        public TaskItem? TaskItem { get; set; }

        // 🔗 Auteur du commentaire
        public int UserId { get; set; }

        public User? User { get; set; }

        // 💬 Contenu du message
        public string Message { get; set; } = "";

        // ⏰ Date d’envoi
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
