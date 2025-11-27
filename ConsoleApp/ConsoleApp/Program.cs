using System;
using System.Collections.Generic;
using DataAccess; // щоб User/Document були доступні
using LibraryLogic;

class Program
{
    static LibraryManager? Library; // екземпляр менеджера

    static void Main()
    {
        // Ініціалізація репозиторіїв та LibraryManager
        var userRepo = new DataAccess.UserRepository("users.txt");
        var docRepo = new DataAccess.DocumentRepository("documents.txt");
        Library = new LibraryManager(userRepo, docRepo);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Студентська бiблiотека ===\n");
            Console.WriteLine("1. Користувачi");
            Console.WriteLine("2. Документи");
            Console.WriteLine("3. Видача / Повернення");
            Console.WriteLine("4. Пошук");
            Console.WriteLine("0. Вихiд");
            Console.Write("Виберiть опцiю: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": UsersMenu(); break;
                case "2": DocumentsMenu(); break;
                case "3": IssueMenu(); break;
                case "4": SearchMenu(); break;
                case "0": return;
                default: Console.WriteLine("Невiрний вибiр."); break;
            }
            Console.WriteLine("\nНатиснiть Enter щоб продовжити...");
            Console.ReadLine();
        }
    }

    // ================== МЕНЮ КОРИСТУВАЧi ===================
    static void UsersMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Меню Користувачiв ===\n");
        Console.WriteLine("1. Додати користувача");
        Console.WriteLine("2. Видалити користувача");
        Console.WriteLine("3. Змiнити данi користувача");
        Console.WriteLine("4. Переглянути данi користувача");
        Console.WriteLine("5. Переглянути список користувачiв (з сортуванням)");
        Console.WriteLine("0. Повернутись");
        Console.Write("Виберiть опцiю: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1": AddUser(); break;
            case "2": RemoveUser(); break;
            case "3": UpdateUser(); break;
            case "4": ShowUser(); break;
            case "5": ShowUsersSorted(); break;
        }
    }

    // ================== МЕНЮ ДОКУМЕНТИ ===================
    static void DocumentsMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Меню Документiв ===\n");
        Console.WriteLine("1. Додати документ");
        Console.WriteLine("2. Видалити документ");
        Console.WriteLine("3. Змiнити данi документу");
        Console.WriteLine("4. Переглянути документ");
        Console.WriteLine("5. Переглянути список документiв (з сортуванням)");
        Console.WriteLine("0. Повернутись");
        Console.Write("Виберiть опцiю: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1": AddDocument(); break;
            case "2": RemoveDocument(); break;
            case "3": UpdateDocument(); break;
            case "4": ShowDocument(); break;
            case "5": ShowDocumentsSorted(); break;
        }
    }

    // ================== МЕНЮ ВИДАЧА / ПОВЕРНЕННЯ ===================
    static void IssueMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Видача / Повернення документiв ===\n");
        Console.WriteLine("1. Видати документ користувачу");
        Console.WriteLine("2. Повернути документ");
        Console.WriteLine("3. Переглянути документи користувача");
        Console.WriteLine("4. Перевiрити наявнiсть документу");
        Console.WriteLine("0. Повернутись");
        Console.Write("Виберiть опцiю: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1": IssueDocument(); break;
            case "2": ReturnDocument(); break;
            case "3": ShowUserDocuments(); break;
            case "4": CheckDocument(); break;
        }
    }

    // ================== МЕНЮ ПОШУК ===================
    static void SearchMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Пошук ===\n");
        Console.WriteLine("1. Пошук користувачiв");
        Console.WriteLine("2. Пошук документiв");
        Console.WriteLine("0. Повернутись");
        Console.Write("Виберiть опцiю: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1": SearchUsers(); break;
            case "2": SearchDocuments(); break;
        }
    }

    // ================== ФУНКЦiЇ ===================
    static void PrintUsersTable(IEnumerable<DataAccess.User> users)
    {
        Console.WriteLine("+----+------------+------------+--------+");
        Console.WriteLine("| ID | iм'я       | Прiзвище   | Група  |");
        Console.WriteLine("+----+------------+------------+--------+");
        foreach (var u in users)
            Console.WriteLine($"| {u.Id,-2} | {u.FirstName,-10} | {u.LastName,-10} | {u.Group,-6} |");
        Console.WriteLine("+----+------------+------------+--------+");
    }

    static void PrintDocumentsTable(IEnumerable<DataAccess.Document> docs)
    {
        Console.WriteLine("+----+-------------------------------+-------------------+---------+");
        Console.WriteLine("| ID | Назва                         | Автор             | Видано  |");
        Console.WriteLine("+----+-------------------------------+-------------------+---------+");
        foreach (var d in docs)
            Console.WriteLine($"| {d.Id,-2} | {d.Title,-30} | {d.Author,-17} | {d.IsIssued,-7} |");
        Console.WriteLine("+----+-------------------------------+-------------------+---------+");
    }

    static void AddUser()
    {
        Console.Write("iм'я: "); string fn = Console.ReadLine() ?? "";
        Console.Write("Прiзвище: "); string ln = Console.ReadLine() ?? "";
        Console.Write("Група: "); string grp = Console.ReadLine() ?? "";
        Library.AddUser(new DataAccess.User { FirstName = fn, LastName = ln, Group = grp });
        Console.WriteLine("Користувача додано.");
    }

    static void RemoveUser()
    {
        Console.Write("ID користувача: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        Library.RemoveUser(id);
        Console.WriteLine("Користувача видалено.");
    }

    static void UpdateUser()
    {
        Console.Write("ID користувача: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        var user = Library.GetUser(id);
        if (user == null) { Console.WriteLine("Користувач не знайдений."); return; }
        Console.Write($"iм'я ({user.FirstName}): "); string fn = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(fn)) user.FirstName = fn;
        Console.Write($"Прiзвище ({user.LastName}): "); string ln = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(ln)) user.LastName = ln;
        Console.Write($"Група ({user.Group}): "); string grp = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(grp)) user.Group = grp;
        Library.UpdateUser(user);
        Console.WriteLine("Данi оновлено.");
    }

    static void ShowUser()
    {
        Console.Write("ID користувача: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        var user = Library.GetUser(id);
        if (user == null) { Console.WriteLine("Користувач не знайдений."); return; }
        PrintUsersTable(new List<DataAccess.User> { user });
    }

    static void ShowUsersSorted()
    {
        Console.Write("Сортувати за (firstname/lastname/group): "); string crit = Console.ReadLine() ?? "";
        var users = Library.GetUsersSortedBy(crit);
        PrintUsersTable(users);
    }

    static void AddDocument()
    {
        Console.Write("Назва: "); string t = Console.ReadLine();
        Console.Write("Автор: "); string a = Console.ReadLine();
        Library.AddDocument(new DataAccess.Document { Title = t, Author = a, IsIssued = false, IssuedToUserId = null });
        Console.WriteLine("Документ додано.");
    }

    static void RemoveDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        Library.RemoveDocument(id);
        Console.WriteLine("Документ видалено.");
    }

    static void UpdateDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        var doc = Library.GetDocument(id);
        if (doc == null) { Console.WriteLine("Документ не знайдено."); return; }
        Console.Write($"Назва ({doc.Title}): "); string t = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(t)) doc.Title = t;
        Console.Write($"Автор ({doc.Author}): "); string a = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(a)) doc.Author = a;
        Library.UpdateDocument(doc);
        Console.WriteLine("Данi документу оновлено.");
    }

    static void ShowDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неправильний ID"); return; }
        var doc = Library.GetDocument(id);
        if (doc == null) { Console.WriteLine("Документ не знайдено."); return; }
        PrintDocumentsTable(new List<DataAccess.Document> { doc });
    }

    static void ShowDocumentsSorted()
    {
        Console.Write("Сортувати за (title/author): "); string crit = Console.ReadLine();
        var docs = Library.GetDocumentsSortedBy(crit);
        PrintDocumentsTable(docs);
    }

    static void IssueDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int did)) { Console.WriteLine("Неправильний ID"); return; }
        Console.Write("ID користувача: "); if (!int.TryParse(Console.ReadLine(), out int uid)) { Console.WriteLine("Неправильний ID"); return; }
        try
        {
            Library.IssueDocument(did, uid);
            Console.WriteLine("Документ видано.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void ReturnDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int did)) { Console.WriteLine("Неправильний ID"); return; }
        try
        {
            Library.ReturnDocument(did);
            Console.WriteLine("Документ повернуто.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void ShowUserDocuments()
    {
        Console.Write("ID користувача: "); if (!int.TryParse(Console.ReadLine(), out int uid)) { Console.WriteLine("Неправильний ID"); return; }
        var docs = Library.GetUserDocuments(uid);
        PrintDocumentsTable(docs);
    }

    static void CheckDocument()
    {
        Console.Write("ID документу: "); if (!int.TryParse(Console.ReadLine(), out int did)) { Console.WriteLine("Неправильний ID"); return; }
        try
        {
            var (available, userId) = Library.IsDocumentAvailable(did);
            if (available) Console.WriteLine("Документ знаходиться у бiблiотецi.");
            else Console.WriteLine($"Документ видано користувачу ID: {userId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void SearchUsers()
    {
        Console.Write("Ключове слово: "); string kw = Console.ReadLine();
        var users = Library.SearchUsers(kw);
        PrintUsersTable(users);
    }

    static void SearchDocuments()
    {
        Console.Write("Ключове слово: "); string kw = Console.ReadLine();
        var docs = Library.SearchDocuments(kw);
        PrintDocumentsTable(docs);
    }
}
