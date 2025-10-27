using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.Text.RegularExpressions;

namespace Airport
{
    public partial class AddEditPage : Page
    {
        private SalesLedger _currentTicket = new SalesLedger();
        private bool _isEdit = false;

        public AddEditPage(SalesLedger selectedTicket)
        {
            InitializeComponent();

            if (selectedTicket != null)
            {
                _currentTicket = selectedTicket;
                _isEdit = true;
                Title = "Редактирование билета";
            }
            else
            {
                _currentTicket.SaleDateTime = DateTime.Now;
                _currentTicket.HasDiscount = "Нет";
                _currentTicket.LuggageWeight = 0;
                _currentTicket.TicketCount = 1;
                _currentTicket.Passenger_Patronymic = string.Empty;
                _currentTicket.photo_client = string.Empty;
                Title = "Добавление нового билета";
            }

            DataContext = _currentTicket;
            LoadFlights();

            // Устанавливаем начальное значение для ComboBox льгот
            if (_currentTicket.HasDiscount == "Да")
            {
                DiscountComboBox.SelectedValue = "Да";
            }
            else
            {
                DiscountComboBox.SelectedValue = "Нет";
            }

            // Устанавливаем максимальную дату для DatePicker
            SaleDatePicker.DisplayDateEnd = DateTime.Now;
        }

        private void LoadFlights()
        {
            try
            {
                var flights = AIRPORTEntities.GetContext().Table_Departure.ToList();

                var flightList = flights.Select(flight => new
                {
                    flight.ID_flight,
                    flight.Departure_plase,
                    flight.Pribytiye_plase,
                    flight.Date_departure,
                    flight.Time_departure,
                    flight.Ticket_cost,
                    DisplayFlightInfo = $"{flight.Departure_plase} → {flight.Pribytiye_plase} ({flight.Date_departure:dd.MM.yyyy} {flight.Time_departure})"
                }).ToList();

                FlightComboBox.ItemsSource = flightList;
                FlightComboBox.DisplayMemberPath = "DisplayFlightInfo";
                FlightComboBox.SelectedValuePath = "ID_flight";

                // Устанавливаем выбранный рейс для редактирования
                if (_isEdit && _currentTicket.Id_flight > 0)
                {
                    FlightComboBox.SelectedValue = _currentTicket.Id_flight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рейсов: {ex.Message}");
            }
        }

        // Проверка на цифры для текстовых полей (ФИО)
        private void TextValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только буквы, пробелы, дефисы и апострофы
            Regex regex = new Regex(@"[^a-zA-Zа-яА-ЯёЁ\s\-']");
            e.Handled = regex.IsMatch(e.Text);
        }

        // Запрет на ввод пробела в начале
        private void SpaceValidationTextBox(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                TextBox textBox = sender as TextBox;
                if (textBox != null && textBox.Text.Length == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        private void DecimalValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string newText = textBox.Text + e.Text;

            // Разрешаем только цифры и одну точку
            if (!char.IsDigit(e.Text, 0) && e.Text != ".")
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что точка только одна
            if (e.Text == "." && textBox.Text.Contains("."))
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что после точки не более 2 цифр
            if (textBox.Text.Contains("."))
            {
                int decimalPlaces = textBox.Text.Split('.')[1].Length;
                if (decimalPlaces >= 2 && textBox.SelectionLength == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*";

            // Устанавливаем начальную директорию
            string initialDirectory = @"C:\Users\kseni\Desktop\курсаделтя\Клиенты";

            // Проверяем существование директории
            if (System.IO.Directory.Exists(initialDirectory))
            {
                openFileDialog.InitialDirectory = initialDirectory;
            }
            else
            {
                // Если директория не существует, показываем сообщение и открываем "Мои документы"
                MessageBox.Show($"Папка не найдена: {initialDirectory}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            }

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _currentTicket.photo_client = openFileDialog.FileName;
                    PhotoClientImage.Source = new BitmapImage(new Uri(openFileDialog.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(_currentTicket.Passenger_LastName))
                errors.AppendLine("Укажите фамилию пассажира");
            else if (ContainsNumbers(_currentTicket.Passenger_LastName))
                errors.AppendLine("Фамилия не должна содержать цифры");

            if (string.IsNullOrWhiteSpace(_currentTicket.Passenger_FirstName))
                errors.AppendLine("Укажите имя пассажира");
            else if (ContainsNumbers(_currentTicket.Passenger_FirstName))
                errors.AppendLine("Имя не должно содержать цифры");

            if (ContainsNumbers(_currentTicket.Passenger_Patronymic))
                errors.AppendLine("Отчество не должно содержать цифры");

            if (string.IsNullOrWhiteSpace(_currentTicket.PassportNumber))
                errors.AppendLine("Укажите номер паспорта");
            else if (_currentTicket.PassportNumber.Length != 11 || !System.Text.RegularExpressions.Regex.IsMatch(_currentTicket.PassportNumber, @"^\d{4} \d{6}$"))
                errors.AppendLine("Номер паспорта должен быть в формате: XXXX XXXXXX");

            if (_currentTicket.Id_flight == 0)
                errors.AppendLine("Выберите рейс");

            if (_currentTicket.TicketCount <= 0)
                errors.AppendLine("Количество билетов должно быть больше 0");

            if (_currentTicket.LuggageWeight < 0)
                errors.AppendLine("Вес багажа не может быть отрицательным");

            // Проверка даты продажи
            if (_currentTicket.SaleDateTime > DateTime.Now)
            {
                errors.AppendLine("Дата продажи не может быть в будущем");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var context = AIRPORTEntities.GetContext();

                if (!_isEdit)
                {
                    context.SalesLedger.Add(_currentTicket);
                }
                else
                {
                    context.Entry(_currentTicket).State = System.Data.Entity.EntityState.Modified;
                }

                context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Создаем новый контекст для обновления данных
                var newContext = new AIRPORTEntities();
                newContext.Entry(_currentTicket).State = System.Data.Entity.EntityState.Detached;

                // Возвращаемся назад
                Manager.MainFrame.GoBack();

                // Принудительно обновляем данные на странице TableDeparture
                var currentPage = Manager.MainFrame.Content as TableDeparture;
                currentPage?.RefreshData();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => $"{x.PropertyName}: {x.ErrorMessage}");

                string fullErrorMessage = string.Join("\n", errorMessages);
                string exceptionMessage = $"Ошибка валидации:\n{fullErrorMessage}";

                MessageBox.Show(exceptionMessage, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nInner Exception: {ex.InnerException?.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для проверки наличия цифр в строке
        private bool ContainsNumbers(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return text.Any(char.IsDigit);
        }
    }
}