using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryLogic
{
    // НЕ статичний менеджер — використовує абстракції репозиторіїв з DataAccess
    public class LibraryManager
    {
        private readonly DataAccess.IRepository<DataAccess.User> _userRepo;
        private readonly DataAccess.IRepository<DataAccess.Document> _docRepo;
        private const int MaxDocumentsPerUser = 5;

        public LibraryManager(DataAccess.IRepository<DataAccess.User> userRepo,
                              DataAccess.IRepository<DataAccess.Document> docRepo)
        {
            _userRepo = userRepo;
            _docRepo = docRepo;
        }

        // ========== USERS ==========
        public void AddUser(DataAccess.User user)
        {
            var users = _userRepo.GetAll();
            user.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            _userRepo.SaveAll(users);
        }

        public void RemoveUser(int userId)
        {
            var users = _userRepo.GetAll();
            users.RemoveAll(u => u.Id == userId);
            _userRepo.SaveAll(users);
        }

        public void UpdateUser(DataAccess.User user)
        {
            var users = _userRepo.GetAll();
            var idx = users.FindIndex(u => u.Id == user.Id);
            if (idx != -1)
            {
                users[idx] = user;
                _userRepo.SaveAll(users);
            }
        }

        public DataAccess.User? GetUser(int userId)
        {
            return _userRepo.GetAll().FirstOrDefault(u => u.Id == userId);
        }

        public List<DataAccess.User> GetUsersSortedBy(string criteria)
        {
            var users = _userRepo.GetAll();
            criteria = (criteria ?? "").ToLower();
            switch (criteria)
            {
                case "firstname": return users.OrderBy(u => u.FirstName).ToList();
                case "lastname": return users.OrderBy(u => u.LastName).ToList();
                case "group": return users.OrderBy(u => u.Group).ToList();
                default: return users;
            }
        }

        public List<DataAccess.User> SearchUsers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _userRepo.GetAll();
            var k = keyword.ToLower();
            return _userRepo.GetAll()
                .Where(u => (u.FirstName ?? "").ToLower().Contains(k) ||
                            (u.LastName ?? "").ToLower().Contains(k) ||
                            (u.Group ?? "").ToLower().Contains(k))
                .ToList();
        }

        // ========== DOCUMENTS ==========
        public void AddDocument(DataAccess.Document doc)
        {
            var docs = _docRepo.GetAll();
            doc.Id = docs.Any() ? docs.Max(d => d.Id) + 1 : 1;
            docs.Add(doc);
            _docRepo.SaveAll(docs);
        }

        public void RemoveDocument(int docId)
        {
            var docs = _docRepo.GetAll();
            docs.RemoveAll(d => d.Id == docId);
            _docRepo.SaveAll(docs);
        }

        public void UpdateDocument(DataAccess.Document doc)
        {
            var docs = _docRepo.GetAll();
            var idx = docs.FindIndex(d => d.Id == doc.Id);
            if (idx != -1)
            {
                docs[idx] = doc;
                _docRepo.SaveAll(docs);
            }
        }

        public DataAccess.Document? GetDocument(int docId)
        {
            return _docRepo.GetAll().FirstOrDefault(d => d.Id == docId);
        }

        public List<DataAccess.Document> GetDocumentsSortedBy(string criteria)
        {
            var docs = _docRepo.GetAll();
            criteria = (criteria ?? "").ToLower();
            switch (criteria)
            {
                case "title": return docs.OrderBy(d => d.Title).ToList();
                case "author": return docs.OrderBy(d => d.Author).ToList();
                default: return docs;
            }
        }

        public List<DataAccess.Document> SearchDocuments(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _docRepo.GetAll();
            var k = keyword.ToLower();
            return _docRepo.GetAll()
                .Where(d => (d.Title ?? "").ToLower().Contains(k) ||
                            (d.Author ?? "").ToLower().Contains(k))
                .ToList();
        }

        // ========== ISSUE / RETURN ==========
        public void IssueDocument(int docId, int userId)
        {
            var docs = _docRepo.GetAll();
            var doc = docs.FirstOrDefault(d => d.Id == docId);
            if (doc == null) throw new Exception("Документ не знайдено.");
            if (doc.IsIssued) throw new Exception("Документ вже видано.");

            var userDocsCount = docs.Count(d => d.IssuedToUserId == userId);
            if (userDocsCount >= MaxDocumentsPerUser)
                throw new Exception($"Користувач не може мати більше {MaxDocumentsPerUser} документів.");

            doc.IsIssued = true;
            doc.IssuedToUserId = userId;
            _docRepo.SaveAll(docs);
        }

        public void ReturnDocument(int docId)
        {
            var docs = _docRepo.GetAll();
            var doc = docs.FirstOrDefault(d => d.Id == docId);
            if (doc == null) throw new Exception("Документ не знайдено.");

            doc.IsIssued = false;
            doc.IssuedToUserId = null;
            _docRepo.SaveAll(docs);
        }

        public List<DataAccess.Document> GetUserDocuments(int userId)
        {
            return _docRepo.GetAll().Where(d => d.IssuedToUserId == userId).ToList();
        }

        public (bool available, int? userId) IsDocumentAvailable(int docId)
        {
            var doc = _docRepo.GetAll().FirstOrDefault(d => d.Id == docId);
            if (doc == null) throw new Exception("Документ не знайдено.");
            return (!doc.IsIssued, doc.IssuedToUserId);
        }
    }
}