using System;
using System.ComponentModel;

namespace WpfTest.Infrastructure
{
    /// <summary>Описание одного демо в каталоге.</summary>
    public class DemoInfo
    {
        public DemoInfo(string chapter, string title, string description, Type type)
        {
            Chapter = chapter;
            Title = title;
            Description = description;
            Type = type;
        }

        public string Chapter { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public Type Type { get; private set; }
    }

    /// <summary>Базовый класс для моделей с INotifyPropertyChanged (глава 19).</summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void Raise(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
