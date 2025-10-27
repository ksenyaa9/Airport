using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace Airport
{
    /// <summary>
    /// Конвертер для отображения багажа
    /// </summary>
    public class LuggageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal weight)
            {
                if (weight == 0)
                    return "Нет";
                else
                    return $"{weight} кг";
            }
            return "Нет";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }


    public partial class TableDeparture : Page
    {
        int CountRecords;
        int CountPage;
        int CurrentPage = 0;
        List<SalesLedger> CurrentPageList = new List<SalesLedger>();
        List<SalesLedger> TableList;

        public TableDeparture()
        {
            InitializeComponent();
            Loaded += Page_Loaded; // Добавьте эту строку
            RefreshData();
        }

        // Метод для обновления данных
        public void RefreshData()
        {
            var currentService = AIRPORTEntities.GetContext().SalesLedger.ToList();
            TableListView.ItemsSource = currentService;
            TableList = currentService;
            ChagePage(0, 0);
            UpdateServices();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void UpdateServices()
        {
            var context = AIRPORTEntities.GetContext();

            // Используем Include для загрузки связанных данных
            var currentServices = context.SalesLedger
                .Include("Table_Departure")
                .ToList();

            // Поиск по ФИО пассажира и городам (откуда/куда)
            if (!string.IsNullOrEmpty(TBoxSearch.Text))
            {
                string searchText = TBoxSearch.Text.ToLower();
                currentServices = currentServices.Where(p =>
                    (p.Passenger_LastName != null && p.Passenger_LastName.ToLower().Contains(searchText)) ||
                    (p.Passenger_FirstName != null && p.Passenger_FirstName.ToLower().Contains(searchText)) ||
                    (p.Passenger_Patronymic != null && p.Passenger_Patronymic.ToLower().Contains(searchText)) ||
                    (p.Table_Departure != null && p.Table_Departure.Departure_plase.ToLower().Contains(searchText)) ||
                    (p.Table_Departure != null && p.Table_Departure.Pribytiye_plase.ToLower().Contains(searchText))
                ).ToList();
            }

            // Фильтрация по весу багажа
            if (ComboType.SelectedIndex == 1) // Без багажа
            {
                currentServices = currentServices.Where(p => p.LuggageWeight == 0 || p.LuggageWeight == null).ToList();
            }
            else if (ComboType.SelectedIndex == 2) // До 10 кг
            {
                currentServices = currentServices.Where(p => p.LuggageWeight > 0 && p.LuggageWeight <= 10).ToList();
            }
            else if (ComboType.SelectedIndex == 3) // 10-20 кг
            {
                currentServices = currentServices.Where(p => p.LuggageWeight > 10 && p.LuggageWeight <= 20).ToList();
            }
            else if (ComboType.SelectedIndex == 4) // Свыше 20 кг
            {
                currentServices = currentServices.Where(p => p.LuggageWeight > 20).ToList();
            }

            // Сортировка по стоимости билета
            if (RButtonDown != null && RButtonDown.IsChecked == true)
            {
                currentServices = currentServices
                    .Where(p => p.Table_Departure != null)
                    .OrderByDescending(p => p.TotalCost)
                    .ToList();
            }
            else if (RButtonUp != null && RButtonUp.IsChecked == true)
            {
                currentServices = currentServices
                    .Where(p => p.Table_Departure != null)
                    .OrderBy(p => p.TotalCost)
                    .ToList();
            }


            TableList = currentServices;
            ChagePage(0, 0);
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateServices();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateServices();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateServices();
        }

        private void ChagePage(int direction, int? selectedPage)
        {
            CurrentPageList.Clear();
            CountRecords = TableList.Count;

            if (CountRecords % 10 > 0)
            {
                CountPage = CountRecords / 10 + 1;
            }
            else
            {
                CountPage = CountRecords / 10;
            }

            Boolean Ifupdate = true;
            int min;

            if (selectedPage.HasValue)
            {
                if (selectedPage >= 0 && selectedPage <= CountPage)
                {
                    CurrentPage = (int)selectedPage;
                    min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                    for (int i = CurrentPage * 10; i < min; i++)
                    {
                        CurrentPageList.Add(TableList[i]);
                    }
                }
            }
            else
            {
                switch (direction)
                {
                    case 1:
                        if (CurrentPage > 0)
                        {
                            CurrentPage--;
                            min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                            for (int i = CurrentPage * 10; i < min; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false;
                        }
                        break;

                    case 2:
                        if (CurrentPage < CountPage - 1)
                        {
                            CurrentPage++;
                            min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                            for (int i = CurrentPage * 10; i < min; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false;
                        }
                        break;
                }
            }

            if (Ifupdate)
            {
                PageListBox.Items.Clear();
                for (int i = 1; i <= CountPage; i++)
                {
                    PageListBox.Items.Add(i);
                }
                PageListBox.SelectedIndex = CurrentPage;

                min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                TBCount.Text = min.ToString();
                TBAllRecords.Text = " из " + CountRecords.ToString();

                TableListView.ItemsSource = CurrentPageList;
                TableListView.Items.Refresh();
            }
        }

        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChagePage(1, null);
        }

        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChagePage(2, null);
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ChagePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is SalesLedger selectedTicket)
            {
                Manager.MainFrame.Navigate(new AddEditPage(selectedTicket));
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is SalesLedger selectedTicket)
            {
                // Проверяем есть ли льготы
                if (selectedTicket.HasDiscount == "Да")
                {
                    MessageBox.Show("Невозможно удалить пассажира с льготами!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Подтверждение удаления
                var result = MessageBox.Show("Вы уверены, что хотите удалить этого пассажира?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var context = AIRPORTEntities.GetContext();
                        context.SalesLedger.Remove(selectedTicket);
                        context.SaveChanges();

                        MessageBox.Show("Пассажир успешно удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        // Обновляем данные
                        UpdateServices();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

    }
}