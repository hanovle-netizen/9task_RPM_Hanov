using System.Collections.ObjectModel;
using System.Windows.Input;
using PhoneBook.Models;

namespace PhoneBook.ViewModels
{
    // MVVM — ViewModel: центральное звено паттерна.
    // Предоставляет данные и команды для View через привязку данных (Data Binding).
    // Не содержит ссылок на элементы UI — только данные и логика взаимодействия с Model.
    public class MainViewModel : ObservableObject
    {
        // MVVM: ObservableCollection уведомляет DataGrid об изменениях списка (добавление/удаление)
        public ObservableCollection<Contact> Contacts { get; } = new();

        private string _name = string.Empty;

        // Свойство для поля ввода имени — привязывается к TextBox через {Binding Name}
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;

        // Свойство для поля ввода телефона — привязывается к TextBox через {Binding Phone}
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;

        // Привязывается к SelectedItem DataGrid — хранит контакт, выбранный для удаления
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        // MVVM: команды вместо обработчиков событий — ViewModel не знает о конкретных кнопках View
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            // AddCommand без параметра: действие и условие активности через лямбды
            AddCommand = new RelayCommand(AddContact, CanAddContact);

            // DeleteCommand с параметром: CommandParameter в XAML передаёт выбранный контакт
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            // Создаём объект модели — валидация выполняется внутри конструктора Contact
            Contacts.Add(new Contact(Name.Trim(), Phone.Trim()));

            // Очищаем поля ввода после успешного добавления
            Name = string.Empty;
            Phone = string.Empty;
        }

        // Кнопка «Добавить» активна только когда оба поля заполнены и телефон валиден
        private bool CanAddContact() => Contact.Validate(Name, Phone);

        private void DeleteContact(object? parameter)
        {
            // Принимаем контакт через CommandParameter или из свойства SelectedContact
            var contact = parameter as Contact ?? SelectedContact;
            if (contact != null)
                Contacts.Remove(contact);
        }

        // Кнопка «Удалить» активна только когда выбран контакт в DataGrid
        private bool CanDeleteContact(object? parameter)
            => (parameter as Contact ?? SelectedContact) != null;
    }
}
