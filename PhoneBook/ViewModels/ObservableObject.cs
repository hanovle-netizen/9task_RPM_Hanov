using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.ViewModels
{
    // MVVM — базовый класс для Model и ViewModel.
    // Реализует INotifyPropertyChanged, чтобы View автоматически обновлялся при изменении данных.
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Вызывает событие PropertyChanged; имя свойства подставляется компилятором через CallerMemberName
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Вспомогательный метод: устанавливает значение поля и вызывает уведомление,
        // если новое значение отличается от текущего. Возвращает true при изменении.
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
