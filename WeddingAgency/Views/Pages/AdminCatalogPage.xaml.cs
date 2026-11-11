using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WeddingAgency.Services;
using WeddingAgency.Views.Windows;

namespace WeddingAgency.Views.Pages
{
    public partial class AdminCatalogPage : Page
    {
        public AdminCatalogPage()
        {
            InitializeComponent();
            RefreshDataGrids();
        }

        private void RefreshDataGrids()
        {
            try
            {
                // 1. Загружаем предложения прайс-листов
                GridServices.ItemsSource = Core.Context.CatalogItems
                    .Include("Partners")
                    .OrderBy(c => c.Partners.PartnerName)
                    .ToList();

                // 2. Загружаем розничные праздничные товары
                GridProducts.ItemsSource = Core.Context.HolidayProducts
                    .Include("HolidayProductTypes")
                    .OrderBy(hp => hp.ProductName)
                    .ToList();

                // 3. Загружаем базу независимых исполнителей и фирм
                GridPartners.ItemsSource = Core.Context.Partners
                    .Include("ItemCategories")
                    .OrderBy(p => p.ItemCategories.CategoryName)
                    .ThenBy(p => p.PartnerName)
                    .ToList();
            }
            catch (Exception ex)
            {
                MyMessageBox.Show("Ошибка БД", $"Не удалось обновить списки номенклатуры: {ex.Message}");
            }
        }

        private void BtnSaveService_Click(object sender, RoutedEventArgs e)
        {
            // ИСПРАВЛЕНО: Сбрасываем фокус, принудительно завершая inline-редактирование ячейки
            GridServices.Focus();

            var item = (sender as Button)?.DataContext as CatalogItems;
            if (item == null) return;
            try
            {
                Core.Context.SaveChanges();
                MyMessageBox.Show("Каталог", $"Изменения для услуги \"{item.ItemName}\" успешно сохранены!");
                RefreshDataGrids();
            }
            catch (Exception ex) { MyMessageBox.Show("Ошибка сохранения", ex.Message); }
        }

        private void BtnSaveProduct_Click(object sender, RoutedEventArgs e)
        {
            // ИСПРАВЛЕНО: Сбрасываем фокус для фиксации текста ячейки товара
            GridProducts.Focus();

            var item = (sender as Button)?.DataContext as HolidayProducts;
            if (item == null) return;
            try
            {
                Core.Context.SaveChanges();
                MyMessageBox.Show("Каталог", $"Изменения для товара \"{item.ProductName}\" успешно сохранены!");
                RefreshDataGrids();
            }
            catch (Exception ex) { MyMessageBox.Show("Ошибка сохранения", ex.Message); }
        }

        private void BtnSavePartner_Click(object sender, RoutedEventArgs e)
        {
            // ИСПРАВЛЕНО: Сбрасываем фокус для фиксации текста ячейки карточки партнера
            GridPartners.Focus();

            var item = (sender as Button)?.DataContext as Partners;
            if (item == null) return;
            try
            {
                Core.Context.SaveChanges();
                MyMessageBox.Show("Каталог", $"Данные партнера \"{item.PartnerName}\" успешно обновлены.");
                RefreshDataGrids();
            }
            catch (Exception ex) { MyMessageBox.Show("Ошибка сохранения", ex.Message); }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            int mode = TabCatalogContainer.SelectedIndex;
            CatalogEditWindow editWindow = new CatalogEditWindow(mode, null) { Owner = Window.GetWindow(this) };

            if (editWindow.ShowDialog() == true)
            {
                RefreshDataGrids();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            int mode = TabCatalogContainer.SelectedIndex;
            object selectedItem = null;

            if (mode == 0) selectedItem = GridServices.SelectedItem;
            else if (mode == 1) selectedItem = GridProducts.SelectedItem;
            else if (mode == 2) selectedItem = GridPartners.SelectedItem;

            if (selectedItem == null)
            {
                MyMessageBox.Show("Валидация", "Пожалуйста, выберите строку в таблице для редактирования!");
                return;
            }

            CatalogEditWindow editWindow = new CatalogEditWindow(mode, selectedItem) { Owner = Window.GetWindow(this) };
            if (editWindow.ShowDialog() == true)
            {
                RefreshDataGrids();
            }
        }
    }
}
