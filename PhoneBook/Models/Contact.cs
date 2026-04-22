using System;
using System.Text.RegularExpressions;
using PhoneBook.ViewModels;

namespace PhoneBook.Models
{
    // MVVM — Model: хранит данные одного контакта и содержит бизнес-логику валидации.
    // Не знает о существовании View или ViewModel — полная независимость.
    public class Contact : ObservableObject
    {
        // Допустимые форматы: +7XXXXXXXXXX, 8XXXXXXXXXX, XXXXXXXXXX (10 цифр без кода страны)
        private static readonly Regex PhoneRegex =
            new(@"^(\+7|8)?\d{10}$", RegexOptions.Compiled);

        private string _name = string.Empty;
        private string _phone = string.Empty;

        // Конструктор с валидацией: выбрасывает исключение при некорректных данных,
        // чтобы в коллекцию никогда не попал невалидный контакт
        public Contact(string name, string phone)
        {
            if (!Validate(name, phone))
                throw new ArgumentException("Некорректное имя или номер телефона.");

            _name = name.Trim();
            _phone = phone.Trim();
        }

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        // Статический метод валидации: проверяет, что имя не пустое и телефон соответствует формату.
        // Используется как в конструкторе, так и в ViewModel для проверки CanExecute.
        public static bool Validate(string name, string phone)
        {
            return !string.IsNullOrWhiteSpace(name)
                && !string.IsNullOrWhiteSpace(phone)
                && PhoneRegex.IsMatch(phone.Trim());
        }
    }
}
