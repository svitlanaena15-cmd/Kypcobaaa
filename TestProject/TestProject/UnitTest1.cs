using DataAccess;
using LibraryLogic;
using NUnit.Framework;
using System.IO;
using System.Linq;

namespace TestProject
{
    [TestFixture]
    public class Tests
    {
        private LibraryManager _libraryManager;
        private string _userFile = "users_test.txt";
        private string _docFile = "documents_test.txt";

        [SetUp]
        public void Setup()
        {
            // очищаємо файли перед кожним тестом
            if (File.Exists(_userFile)) File.Delete(_userFile);
            if (File.Exists(_docFile)) File.Delete(_docFile);

            // функції для користувачів
            Func<string, User> parseUser = line =>
            {
                var parts = line.Split('|');
                return new User
                {
                    Id = int.Parse(parts[0]),
                    FirstName = parts[1],
                    LastName = parts[2],
                    Group = parts[3]
                };
            };
            Func<User, string> userToLine = user => $"{user.Id}|{user.FirstName}|{user.LastName}|{user.Group}";

            // функції для документів
            Func<string, Document> parseDoc = line =>
            {
                var parts = line.Split('|');
                return new Document
                {
                    Id = int.Parse(parts[0]),
                    Title = parts[1],
                    Author = parts[2],
                    IsIssued = bool.Parse(parts[3]),
                    IssuedToUserId = string.IsNullOrEmpty(parts[4]) ? (int?)null : int.Parse(parts[4])
                };
            };
            Func<Document, string> docToLine = doc => $"{doc.Id}|{doc.Title}|{doc.Author}|{doc.IsIssued}|{(doc.IssuedToUserId.HasValue ? doc.IssuedToUserId.Value.ToString() : "")}";

            var userRepo = new FileRepository<User>(_userFile, parseUser, userToLine);
            var docRepo = new FileRepository<Document>(_docFile, parseDoc, docToLine);

            _libraryManager = new LibraryManager(userRepo, docRepo);
        }

        [Test]
        public void AddDocument_ShouldAddDocument()
        {
            var doc = new Document { Title = "C# для початківців", Author = "Іван Петренко" };
            _libraryManager.AddDocument(doc);

            var docs = _libraryManager.GetDocumentsSortedBy("title");
            Assert.AreEqual(1, docs.Count());
            Assert.AreEqual("C# для початківців", docs.First().Title);
        }

        [Test]
        public void IssueDocument_ShouldSetIssued()
        {
            var user = new User { FirstName = "Олег", LastName = "Литвиненко", Group = "КН-103" };
            _libraryManager.AddUser(user);
            var doc = new Document { Title = "Алгоритми", Author = "Дмитро Коваль" };
            _libraryManager.AddDocument(doc);

            _libraryManager.IssueDocument(doc.Id, user.Id);
            var issuedDoc = _libraryManager.GetDocument(doc.Id);
            Assert.IsTrue(issuedDoc.IsIssued);
            Assert.AreEqual(user.Id, issuedDoc.IssuedToUserId);
        }

        [Test]
        public void ReturnDocument_ShouldSetAvailable()
        {
            var user = new User { FirstName = "Олег", LastName = "Литвиненко", Group = "КН-103" };
            _libraryManager.AddUser(user);
            var doc = new Document { Title = "Алгоритми", Author = "Дмитро Коваль" };
            _libraryManager.AddDocument(doc);

            _libraryManager.IssueDocument(doc.Id, user.Id);
            _libraryManager.ReturnDocument(doc.Id);

            var returnedDoc = _libraryManager.GetDocument(doc.Id);
            Assert.IsFalse(returnedDoc.IsIssued);
            Assert.IsNull(returnedDoc.IssuedToUserId);
        }

        [Test]
        public void UpdateUser_ShouldChangeData()
        {
            var user = new User { FirstName = "Ігор", LastName = "Сидоренко", Group = "КН-103" };
            _libraryManager.AddUser(user);

            user.FirstName = "Ігорій";
            _libraryManager.UpdateUser(user);

            var updatedUser = _libraryManager.GetUser(user.Id);
            Assert.AreEqual("Ігорій", updatedUser.FirstName);
        }

        [Test]
        public void SearchUser_ShouldReturnMatching()
        {
            _libraryManager.AddUser(new User { FirstName = "Світлана", LastName = "Бондаренко", Group = "КН-102" });
            _libraryManager.AddUser(new User { FirstName = "Віктор", LastName = "Мельник", Group = "КН-103" });

            var result = _libraryManager.SearchUsers("Світ");
            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Світлана", result.First().FirstName);
        }

        [Test]
        public void SortUsersByLastName_ShouldSortCorrectly()
        {
            _libraryManager.AddUser(new User { FirstName = "Іван", LastName = "Бондаренко", Group = "КН-101" });
            _libraryManager.AddUser(new User { FirstName = "Марія", LastName = "Андрієнко", Group = "КН-102" });

            var sorted = _libraryManager.GetUsersSortedBy("lastname").ToList();
            Assert.AreEqual("Андрієнко", sorted[0].LastName);
            Assert.AreEqual("Бондаренко", sorted[1].LastName);
        }

        [Test]
        public void SearchDocument_ShouldReturnMatching()
        {
            _libraryManager.AddDocument(new Document { Title = "Математика", Author = "Павло Гончаренко" });
            _libraryManager.AddDocument(new Document { Title = "Фізика", Author = "Віктор Мельник" });

            var result = _libraryManager.SearchDocuments("Матем");
            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Математика", result.First().Title);
        }

        [Test]
        public void SearchDocuments_PartialMatch_ShouldReturnAllMatching()
        {
            _libraryManager.AddDocument(new Document { Title = "Математика 101", Author = "Петро Іваненко" });
            _libraryManager.AddDocument(new Document { Title = "Математичні методи", Author = "Іван Петров" });
            _libraryManager.AddDocument(new Document { Title = "Фізика", Author = "Олег Коваль" });

            var results = _libraryManager.SearchDocuments("Матем");
            Assert.AreEqual(2, results.Count());
            Assert.IsTrue(results.Any(d => d.Title == "Математика 101"));
            Assert.IsTrue(results.Any(d => d.Title == "Математичні методи"));
        }
    }
}
