using PhoneDatabaseApp.Data;
using PhoneDatabaseApp.Models;
using System;
using System.Linq;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;

namespace PhoneDatabaseApp
{
    public partial class MainWindow : Window
    {
        private Phone _editingPhone;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загрузка телефонов
                var phones = DatabaseControl.GetPhonesForView();
                phonesListBox.ItemsSource = phones;

                // Загрузка компаний
                var companies = DatabaseControl.GetCompanies();
                cmbCompany.ItemsSource = companies;

                // Обновление статистики
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var phones = DatabaseControl.GetPhonesForView();
                var companies = DatabaseControl.GetCompanies();

                txtTotalPhones.Text = phones.Count.ToString();
                txtTotalCompanies.Text = companies.Count.ToString();

                decimal totalPrice = phones.Sum(p => p.Price);
                txtTotalPrice.Text = $"{totalPrice:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StartEditing(Phone phone)
        {
            _editingPhone = phone;

            // Заполнение полей
            txtTitle.Text = phone.Title;
            txtPrice.Text = phone.Price.ToString();

            // Выбор компании в ComboBox
            if (phone.CompanyId > 0)
            {
                cmbCompany.SelectedIndex = phone.CompanyId - 1;
            }

            // Отключение кнопок управления
            btnAdd.IsEnabled = false;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            phonesListBox.IsEnabled = false;

            // Показать кнопки сохранения/отмены
            editButtonsPanel.Visibility = Visibility.Visible;
        }

        private void EndEditing()
        {
            // Очистка полей
            txtTitle.Text = string.Empty;
            txtPrice.Text = string.Empty;
            cmbCompany.SelectedIndex = -1;

            // Включение кнопок управления
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;
            btnDelete.IsEnabled = true;
            phonesListBox.IsEnabled = true;

            // Скрыть кнопки сохранения/отмены
            editButtonsPanel.Visibility = Visibility.Collapsed;

            _editingPhone = null;
        }

        // Обработчики событий

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите название телефона", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (cmbCompany.SelectedItem == null)
                {
                    MessageBox.Show("Выберите производителя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var selectedCompany = cmbCompany.SelectedItem as Company;

                var newPhone = new Phone
                {
                    Title = txtTitle.Text,
                    CompanyId = selectedCompany.Id,
                    Price = price
                };

                DatabaseControl.AddPhone(newPhone);

                // Очистка полей
                txtTitle.Text = string.Empty;
                txtPrice.Text = string.Empty;
                cmbCompany.SelectedIndex = -1;

                // Обновление данных
                LoadData();

                MessageBox.Show("Телефон успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedPhone = phonesListBox.SelectedItem as Phone;

                if (selectedPhone == null)
                {
                    MessageBox.Show("Выберите телефон для редактирования", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                StartEditing(selectedPhone);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedPhone = phonesListBox.SelectedItem as Phone;

                if (selectedPhone == null)
                {
                    MessageBox.Show("Выберите телефон для удаления", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить телефон '{selectedPhone.Title}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    DatabaseControl.DeletePhone(selectedPhone.Id);
                    LoadData();

                    MessageBox.Show("Телефон успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_editingPhone == null)
                {
                    EndEditing();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите название телефона", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (cmbCompany.SelectedItem == null)
                {
                    MessageBox.Show("Выберите производителя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var selectedCompany = cmbCompany.SelectedItem as Company;

                // Обновление данных телефона
                _editingPhone.Title = txtTitle.Text;
                _editingPhone.CompanyId = selectedCompany.Id;
                _editingPhone.Price = price;

                DatabaseControl.UpdatePhone(_editingPhone);
                EndEditing();
                LoadData();

                MessageBox.Show("Телефон успешно обновлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            EndEditing();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void PhonesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить дополнительную логику при выборе элемента
        }
    }
}
