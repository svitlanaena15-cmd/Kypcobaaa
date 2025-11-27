/*// DataAccess.dll
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DataAccess
{

    public static class UserRepository
    {
        private static string filePath = "users.txt";

        public static List<User> GetAll()
        {
            var users = new List<User>();
            if (!File.Exists(filePath)) return users;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    users.Add(new User
                    {
                        Id = int.Parse(parts[0]),
                        FirstName = parts[1],
                        LastName = parts[2],
                        Group = parts[3]
                    });
                }
            }
            return users;
        }

        public static void SaveAll(List<User> users)
        {
            var lines = users.Select(u => $"{u.Id}|{u.FirstName}|{u.LastName}|{u.Group}");
            File.WriteAllLines(filePath, lines);
        }
    }

    public static class DocumentRepository
    {
        private static string filePath = "documents.txt";

        public static List<Document> GetAll()
        {
            var docs = new List<Document>();
            if (!File.Exists(filePath)) return docs;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split('|');
                if (parts.Length == 5)
                {
                    docs.Add(new Document
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        IsIssued = bool.Parse(parts[3]),
                        IssuedToUserId = string.IsNullOrEmpty(parts[4]) ? (int?)null : int.Parse(parts[4])

                    });
                }
            }
            return docs;
        }

        public static void SaveAll(List<Document> docs)
        {
            var lines = docs.Select(d => $"{d.Id}|{d.Title}|{d.Author}|{d.IsIssued}|{d.IssuedToUserId}");
            File.WriteAllLines(filePath, lines);
        }
    }
}
*/