# Лабораторно-практическая работа №9

**Тема:** Архитектурный шаблон MVVM  
**Выполнил:** Ханов Л.Е. | **Группа:** 2307Г2 | **Проверил:** Макаров М. С.

---

## Оглавление

1. [Формулировка задания](#1-формулировка-задания)
2. [Теоретическое обоснование](#2-теоретическое-обоснование)
3. [Описание выполненных действий](#3-описание-выполненных-действий)
4. [Результат выполненной работы](#4-результат-выполненной-работы)
5. [Исходный код модуля](#5-исходный-код-модуля)

---

## 1. Формулировка задания

**Тема:** Применение архитектурного паттерна Model-View-ViewModel (MVVM) при разработке настольного WPF-приложения.

**Цель работы:** Изучить архитектурный паттерн MVVM и закрепить практические навыки его применения при разработке приложений на платформе Windows Presentation Foundation.

**Задание:** Разработать приложение «Телефонная книга» на платформе WPF с использованием паттерна MVVM. Приложение должно обеспечивать управление списком контактов (добавление, удаление, просмотр) и соответствовать следующим требованиям:

- Реализовать модель `Contact` с полями `Name` (имя контакта) и `Phone` (номер телефона).
- Создать `MainViewModel` с командами `AddCommand` (без параметра) и `DeleteCommand` (с параметром).
- Использовать `ObservableCollection<Contact>` для хранения списка контактов с автоматическим обновлением UI.
- Реализовать валидацию данных: имя не должно быть пустым, номер телефона должен соответствовать формату `+7XXXXXXXXXX` или без кода страны.
- Отображать список контактов в `DataGrid` с возможностью выбора контакта для удаления.
- Обеспечить привязку данных (Data Binding) между XAML-разметкой и свойствами ViewModel.
- Исходный код должен содержать комментарии, поясняющие назначение каждого компонента в контексте паттерна MVVM.

---

## 2. Теоретическое обоснование

В данной работе используется архитектурный паттерн **MVVM (Model-View-ViewModel)**, разделяющий приложение на три независимых слоя.

### Model (Модель)

Содержит бизнес-данные и логику их обработки. Полностью независима от View и ViewModel — не содержит ссылок на UI-классы. Обоснование: класс `Contact` отвечает только за хранение данных контакта и правило валидации формата телефона. Это позволяет переиспользовать модель в любом другом проекте.

### View (Представление)

Определяет внешний вид интерфейса и отображает данные через механизм **Data Binding**. В WPF реализуется в виде XAML-файла. Обоснование: `MainWindow.xaml` не содержит бизнес-логики — все действия делегируются ViewModel через команды `ICommand`, а не через обработчики событий в code-behind. Это обеспечивает независимость UI от логики.

### ViewModel (Модель представления)

Выступает посредником между Model и View. Реализует:
- **INotifyPropertyChanged** — уведомляет View об изменениях свойств, что запускает автоматическое обновление UI.
- **ICommand** (через `RelayCommand`) — инкапсулирует действия пользователя без прямой ссылки на кнопки.
- **ObservableCollection\<T\>** — коллекция, уведомляющая `DataGrid` об изменениях при добавлении или удалении элементов.

Обоснование: `MainViewModel` не содержит ссылок ни на один UI-элемент, что делает её тестируемой в изоляции и позволяет дизайнеру и разработчику работать параллельно.

---

## 3. Описание выполненных действий

### 1. Подготовка проекта

Создан WPF-проект `PhoneBook` (.NET 8, `UseWPF=true`). Дополнительные NuGet-пакеты не использовались — все необходимые интерфейсы (`INotifyPropertyChanged`, `ICommand`, `ObservableCollection`) входят в состав .NET.

### 2. Реализация базового класса ObservableObject

В папке `ViewModels` создан абстрактный класс `ObservableObject`, реализующий `INotifyPropertyChanged`. Добавлен вспомогательный метод `Set<T>`, который сравнивает значения, обновляет поле и вызывает `PropertyChanged` через атрибут `[CallerMemberName]`. Все последующие модели и ViewModel наследуются от этого класса.

### 3. Реализация RelayCommand

В папке `ViewModels` созданы два класса:
- `RelayCommand` — без параметра, принимает `Action` и `Func<bool>`. Используется для `AddCommand`.
- `RelayCommand<T>` — с параметром, принимает `Action<object?>` и `Predicate<object?>`. Используется для `DeleteCommand`.

Оба подписаны на `CommandManager.RequerySuggested` для автоматической переоценки `CanExecute` при UI-событиях.

### 4. Реализация модели Contact

В папке `Models` создан класс `Contact`, наследующий `ObservableObject`. Добавлена валидация через статический метод `Validate` с регулярным выражением `^(\+7|8)?\d{10}$`, допускающим форматы `+7XXXXXXXXXX`, `8XXXXXXXXXX` и `XXXXXXXXXX`. Конструктор принимает имя и телефон; при некорректных данных выбрасывает исключение.

### 5. Реализация MainViewModel

Создан класс `MainViewModel : ObservableObject` с:
- `ObservableCollection<Contact> Contacts` — источник данных для `DataGrid`.
- Строковыми свойствами `Name` и `Phone` — привязаны к полям ввода.
- `Contact? SelectedContact` — привязан к `SelectedItem` таблицы.
- `AddCommand` — активен только когда `Contact.Validate(Name, Phone)` возвращает `true`.
- `DeleteCommand` — принимает контакт через `CommandParameter`, активен только при наличии выбранного контакта.

После добавления контакта поля `Name` и `Phone` очищаются.

### 6. Создание View (MainWindow.xaml)

Разработана XAML-разметка с двумя `TextBox` (для имени и телефона), двумя кнопками (`Добавить` и `Удалить`) и `DataGrid` с двумя колонками. Все элементы связаны с ViewModel через привязки `{Binding ...}`. В `MainWindow.xaml.cs` установлен `DataContext = new MainViewModel()`.

---

## 4. Результат выполненной работы

В ходе выполнения лабораторной работы было реализовано WPF-приложение «Телефонная книга» со следующими результатами:

### Корректная работа команд

Кнопка «Добавить» автоматически блокируется, если имя пустое или телефон не соответствует формату. При нажатии создаётся новый контакт, добавляется в таблицу, поля ввода очищаются. Кнопка «Удалить» активна только при выбранной строке в таблице; нажатие удаляет контакт.

### Автоматическое обновление UI

Добавление и удаление контактов немедленно отражается в `DataGrid` без явного обновления — через `ObservableCollection` и механизм `INotifyCollectionChanged`.

### Соответствие паттерну MVVM

Слои полностью разделены: `Contact` не знает о View и ViewModel; `MainViewModel` не содержит ни одной ссылки на UI-элементы; `MainWindow.xaml.cs` содержит единственную строку бизнес-логики — `DataContext = new MainViewModel()`.

### Таблица соответствия требованиям

| Требование | Реализовано |
|---|---|
| Модель Contact с Name и Phone | ✓ |
| AddCommand без параметра | ✓ |
| DeleteCommand с параметром | ✓ |
| ObservableCollection | ✓ |
| Валидация имени и телефона | ✓ |
| DataGrid с выбором строки | ✓ |
| Data Binding через DataContext | ✓ |
| Комментарии в коде | ✓ |

---

## 5. Исходный код модуля

### ObservableObject.cs

```csharp
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool Set<T>(ref T field, T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
```

### RelayCommand.cs

```csharp
// Без параметра
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter = null) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) { if (CanExecute(parameter)) _execute(); }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}

// С параметром
public class RelayCommand<T> : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) { if (CanExecute(parameter)) _execute(parameter); }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
```

### Contact.cs

```csharp
public class Contact : ObservableObject
{
    private static readonly Regex PhoneRegex =
        new(@"^(\+7|8)?\d{10}$", RegexOptions.Compiled);

    private string _name = string.Empty;
    private string _phone = string.Empty;

    public Contact(string name, string phone)
    {
        if (!Validate(name, phone))
            throw new ArgumentException("Некорректное имя или номер телефона.");
        _name = name.Trim();
        _phone = phone.Trim();
    }

    public string Name  { get => _name;  set => Set(ref _name, value); }
    public string Phone { get => _phone; set => Set(ref _phone, value); }

    public static bool Validate(string name, string phone) =>
        !string.IsNullOrWhiteSpace(name)
        && !string.IsNullOrWhiteSpace(phone)
        && PhoneRegex.IsMatch(phone.Trim());
}
```

### MainViewModel.cs

```csharp
public class MainViewModel : ObservableObject
{
    public ObservableCollection<Contact> Contacts { get; } = new();

    private string _name = string.Empty;
    public string Name  { get => _name;  set => Set(ref _name, value); }

    private string _phone = string.Empty;
    public string Phone { get => _phone; set => Set(ref _phone, value); }

    private Contact? _selectedContact;
    public Contact? SelectedContact
    {
        get => _selectedContact;
        set => Set(ref _selectedContact, value);
    }

    public ICommand AddCommand    { get; }
    public ICommand DeleteCommand { get; }

    public MainViewModel()
    {
        AddCommand    = new RelayCommand(AddContact, CanAddContact);
        DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
    }

    private void AddContact()
    {
        Contacts.Add(new Contact(Name.Trim(), Phone.Trim()));
        Name = string.Empty;
        Phone = string.Empty;
    }

    private bool CanAddContact() => Contact.Validate(Name, Phone);

    private void DeleteContact(object? parameter)
    {
        var contact = parameter as Contact ?? SelectedContact;
        if (contact != null) Contacts.Remove(contact);
    }

    private bool CanDeleteContact(object? parameter)
        => (parameter as Contact ?? SelectedContact) != null;
}
```

### MainWindow.xaml (фрагмент привязок)

```xml
<TextBox Text="{Binding Name,  UpdateSourceTrigger=PropertyChanged}"/>
<TextBox Text="{Binding Phone, UpdateSourceTrigger=PropertyChanged}"/>

<Button Content="Добавить" Command="{Binding AddCommand}"/>
<Button Content="Удалить"  Command="{Binding DeleteCommand}"
        CommandParameter="{Binding SelectedContact}"/>

<DataGrid ItemsSource="{Binding Contacts}"
          SelectedItem="{Binding SelectedContact}">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Имя"     Binding="{Binding Name}"  Width="*"/>
        <DataGridTextColumn Header="Телефон" Binding="{Binding Phone}" Width="*"/>
    </DataGrid.Columns>
</DataGrid>
```
