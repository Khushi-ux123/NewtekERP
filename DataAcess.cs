using System.Collections.Generic;
using NewtekERP.Models;

namespace NewtekERP.DataAccess
{
    // Simple in-memory repositories
    public static class DatabaseContext
    {
        public static ClassRepository ClassRepository { get; } = new ClassRepository();
        public static TestingScreenRepository TestingScreenRepository { get; } = new TestingScreenRepository();
    }

    public class ClassRepository
    {
        private readonly List<ClassMaster> _classes = new();

        public void Add(ClassMaster item)
        {
            item.Id = _classes.Count + 1;
            _classes.Add(item);
        }

        public List<ClassMaster> GetAll()
        {
            return _classes;
        }
    }

    public class TestingScreenRepository
    {
        private readonly List<TestingScreenData> _items = new();

        public void Add(TestingScreenData item)
        {
            item.Id = _items.Count + 1;
            _items.Add(item);
        }

        public List<TestingScreenData> GetAll()
        {
            return _items;
        }
    }
}
