using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WpfTest.Infrastructure
{
    /// <summary>
    /// Модель с INotifyPropertyChanged и IDataErrorInfo (главы 19–22).
    /// </summary>
    public class Product : ObservableObject, IDataErrorInfo
    {
        private string name;
        private string category;
        private decimal price;
        private int stock;
        private DateTime added;

        public string Name { get { return name; } set { name = value; Raise("Name"); } }
        public string Category { get { return category; } set { category = value; Raise("Category"); } }
        public decimal Price { get { return price; } set { price = value; Raise("Price"); } }
        public int Stock { get { return stock; } set { stock = value; Raise("Stock"); Raise("InStock"); } }
        public bool InStock { get { return stock > 0; } }
        public DateTime Added { get { return added; } set { added = value; Raise("Added"); } }

        // IDataErrorInfo: валидация на стороне модели
        public string Error { get { return null; } }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Name": return string.IsNullOrWhiteSpace(Name) ? "Название не может быть пустым" : null;
                    case "Price": return Price < 0 ? "Цена не может быть отрицательной" : null;
                    case "Stock": return Stock < 0 ? "Остаток не может быть отрицательным" : null;
                }
                return null;
            }
        }
    }

    public class Category
    {
        public Category(string name) { Name = name; Children = new ObservableCollection<Category>(); }
        public string Name { get; private set; }
        public ObservableCollection<Category> Children { get; private set; }
    }

    public static class SampleData
    {
        public static ObservableCollection<Product> CreateProducts()
        {
            var rnd = new Random(42);
            var cats = new[] { "Книги", "Музыка", "Игры", "Фильмы" };
            var list = new ObservableCollection<Product>();
            for (int i = 1; i <= 24; i++)
                list.Add(new Product
                {
                    Name = "Товар " + i,
                    Category = cats[rnd.Next(cats.Length)],
                    Price = rnd.Next(100, 5000) / 10m,
                    Stock = rnd.Next(0, 50),
                    Added = DateTime.Today.AddDays(-rnd.Next(0, 365))
                });
            return list;
        }

        public static Category CreateTree()
        {
            var root = new Category("Каталог");
            var tech = new Category("Техника");
            tech.Children.Add(new Category("Ноутбуки"));
            tech.Children.Add(new Category("Телефоны"));
            var books = new Category("Книги");
            books.Children.Add(new Category("Фантастика"));
            var sub = new Category("Классика");
            sub.Children.Add(new Category("Русская"));
            sub.Children.Add(new Category("Зарубежная"));
            books.Children.Add(sub);
            root.Children.Add(tech);
            root.Children.Add(books);
            return root;
        }
    }
}
