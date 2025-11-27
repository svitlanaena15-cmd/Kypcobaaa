using System;

namespace DataAccess
{
    public class UserRepository : FileRepository<User>
    {
        public UserRepository(string filePath = "users.txt")
            : base(filePath, ParseLine, ToLine) { }

        private static User ParseLine(string line)
        {
            // формат: id|FirstName|LastName|Group
            var parts = line.Split('|');
            if (parts.Length < 4) return null;
            if (!int.TryParse(parts[0], out int id)) return null;
            return new User
            {
                Id = id,
                FirstName = parts[1],
                LastName = parts[2],
                Group = parts[3]
            };
        }

        private static string ToLine(User u)
        {
            // гарантуємо, що буде закінчуватись без дод. '|'
            return $"{u.Id}|{u.FirstName}|{u.LastName}|{u.Group}";
        }
    }
}
