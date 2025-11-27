using System;

namespace DataAccess
{
    public class DocumentRepository : FileRepository<Document>
    {
        public DocumentRepository(string filePath = "documents.txt")
            : base(filePath, ParseLine, ToLine) { }

        private static Document ParseLine(string line)
        {
            // формат: id|Title|Author|IsIssued|UserIdIfIssued
            // якщо вільно — останній елемент пустий, тобто рядок закінчується '|'
            var parts = line.Split('|');
            if (parts.Length < 5) return null;
            if (!int.TryParse(parts[0], out int id)) return null;
            if (!bool.TryParse(parts[3], out bool isIssued)) return null;

            int? uid = null;
            if (!string.IsNullOrWhiteSpace(parts[4]))
            {
                if (int.TryParse(parts[4], out int parsedUid)) uid = parsedUid;
            }

            return new Document
            {
                Id = id,
                Title = parts[1],
                Author = parts[2],
                IsIssued = isIssued,
                IssuedToUserId = uid
            };
        }

        private static string ToLine(Document d)
        {
            // якщо IssuedToUserId null — ставимо порожнє поле (рядок кінчається '|')
            var uid = d.IssuedToUserId.HasValue ? d.IssuedToUserId.Value.ToString() : "";
            return $"{d.Id}|{d.Title}|{d.Author}|{d.IsIssued}|{uid}";
        }
    }
}
