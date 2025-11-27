using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DataAccess
{
    // Generic файловий репозиторій, працює з лінійним .txt форматом:
    // потрібно передати функції parse/serialize для конкретного типу T.
    public class FileRepository<T> : IRepository<T>
    {
        private readonly string _filePath;
        //private readonly Func<string, T?> _parseLine;
        private readonly Func<string, T> _parseLine;
        private readonly Func<T, string> _toLine;

        public FileRepository(string filePath, Func<string, T> parseLine, Func<T, string> toLine)
        {
            _filePath = filePath;
            _parseLine = parseLine;
            _toLine = toLine;
        }

        public List<T> GetAll()
        {
            var list = new List<T>();
            if (!File.Exists(_filePath)) return list;

            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                try
                {
                    var item = _parseLine(line);
                    if (item != null) list.Add(item);
                }
                catch
                {
                    // якщо рядок неправильно сформований — ігноруємо
                }
            }
            return list;
        }

        public void SaveAll(List<T> items)
        {
            var lines = items.Select(i => _toLine(i) ?? "");
            File.WriteAllLines(_filePath, lines);
        }
    }
}
