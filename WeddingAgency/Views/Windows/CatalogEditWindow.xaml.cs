using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WeddingAgency.Views.Windows
{
    public partial class CatalogEditWindow : Window
    {
        private int _mode; // 0 - Услуга, 1 - Товар, 2 - Партнер
        private object _currentItem;
        private string _selectedFileName = null; // Хранит ТОЛЬКО имя файла для записи в БД

        public CatalogEditWindow(int mode, object item = null)
        {
            InitializeComponent();
            _mode = mode;
            _currentItem = item;
            LoadComboBoxes();
            InitializeForm();
        }

        private void LoadComboBoxes()
        {
            try
            {
                ComboPartners.ItemsSource = Core.Context.Partners.Where(p => p.IsActive).ToList();
                ComboProductTypes.ItemsSource = Core.Context.HolidayProductTypes.ToList();
                ComboCategories.ItemsSource = Core.Context.ItemCategories.ToList();
            }
            catch { }
        }

        private void InitializeForm()
        {
            TxtHeader.Text = _currentItem == null ? "Добавление позиции" : "Редактирование параметров";

            if (_mode == 0)
            {
                PanelService.Visibility = Visibility.Visible;
                if (_currentItem is CatalogItems service)
                {
                    ComboPartners.SelectedValue = service.PartnerID;
                    TxtServiceName.Text = service.ItemName;
                    TxtServiceDesc.Text = service.Description;
                    TxtServicePrice.Text = service.BasePrice.ToString();
                    TxtServiceImgPath.Text = service.ImagePath;
                    SetPreviewImage(service.ImagePath, ImgPreviewService);
                }
            }
            else if (_mode == 1)
            {
                PanelProduct.Visibility = Visibility.Visible;
                if (_currentItem is HolidayProducts product)
                {
                    ComboProductTypes.SelectedValue = product.ProductTypeID;
                    TxtProductName.Text = product.ProductName;
                    TxtProductDesc.Text = product.Description;
                    TxtProductPrice.Text = product.Price.ToString();
                    TxtProductImgPath.Text = product.ImagePath;
                    SetPreviewImage(product.ImagePath, ImgPreviewProduct);
                }
            }
            else if (_mode == 2)
            {
                PanelPartner.Visibility = Visibility.Visible;
                if (_currentItem is Partners partner)
                {
                    ComboCategories.SelectedValue = partner.CategoryID;
                    TxtPartnerName.Text = partner.PartnerName;
                    TxtPartnerNotes.Text = partner.Notes;
                    CheckIsCompany.IsChecked = partner.IsCompany;
                    TxtPartnerPrice.Text = partner.PersonalPrice.ToString();
                    TxtPartnerImgPath.Text = partner.ImagePath;
                    SetPreviewImage(partner.ImagePath, ImgPreviewPartner);
                }
            }
        }

        private void SetPreviewImage(string fileName, Image imgControl)
        {
            if (string.IsNullOrEmpty(fileName)) { imgControl.Source = null; return; }
            try
            {
                string cleanName = System.IO.Path.GetFileName(fileName);

                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (dir != null && dir.GetFiles("*.csproj").Length == 0)
                {
                    dir = dir.Parent;
                }

                if (dir != null)
                {
                    string fullPath = System.IO.Path.Combine(dir.FullName, "Images", cleanName);
                    if (File.Exists(fullPath))
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.EndInit();
                        imgControl.Source = bmp;
                        return;
                    }
                }
                imgControl.Source = null;
            }
            catch { imgControl.Source = null; }
        }


        private void BtnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                string fileName = System.IO.Path.GetFileName(dialog.FileName);

                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (dir != null && dir.GetFiles("*.csproj").Length == 0)
                {
                    dir = dir.Parent;
                }

                if (dir == null)
                {
                    MessageBox.Show("Не удалось найти папку проекта (.csproj)");
                    return;
                }

                string projImages = System.IO.Path.Combine(dir.FullName, "Images");
                Directory.CreateDirectory(projImages);
                string projDest = System.IO.Path.Combine(projImages, fileName);
                File.Copy(dialog.FileName, projDest, true);

                if (_mode == 0) TxtServiceImgPath.Text = fileName;
                else if (_mode == 1) TxtProductImgPath.Text = fileName;
                else if (_mode == 2) TxtPartnerImgPath.Text = fileName;

                SetPreviewImage(fileName, _mode == 0 ? ImgPreviewService : (_mode == 1 ? ImgPreviewProduct : ImgPreviewPartner));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }








        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_mode == 0)
                {
                    var partner = ComboPartners.SelectedItem as Partners;
                    if (partner == null || string.IsNullOrEmpty(TxtServiceName.Text) || !decimal.TryParse(TxtServicePrice.Text, out decimal price))
                    {
                        MessageBox.Show("Заполните корректно все поля услуги!");
                        return;
                    }

                    var service = (_currentItem as CatalogItems) ?? new CatalogItems { IsActive = true };
                    service.PartnerID = partner.PartnerID;
                    service.ItemName = TxtServiceName.Text.Trim();
                    service.Description = TxtServiceDesc.Text.Trim();
                    service.BasePrice = price;
                    service.ImagePath = string.IsNullOrWhiteSpace(TxtServiceImgPath.Text) ? null : TxtServiceImgPath.Text.Trim();

                    if (_currentItem == null) Core.Context.CatalogItems.Add(service);
                }
                else if (_mode == 1)
                {
                    var type = ComboProductTypes.SelectedItem as HolidayProductTypes;
                    if (type == null || string.IsNullOrEmpty(TxtProductName.Text) || !decimal.TryParse(TxtProductPrice.Text, out decimal price))
                    {
                        MessageBox.Show("Заполните корректно все поля товара!");
                        return;
                    }

                    var product = (_currentItem as HolidayProducts) ?? new HolidayProducts { IsActive = true };
                    product.ProductTypeID = type.ProductTypeID;
                    product.ProductName = TxtProductName.Text.Trim();
                    product.Description = TxtProductDesc.Text.Trim();
                    product.Price = price;
                    product.ImagePath = string.IsNullOrWhiteSpace(TxtProductImgPath.Text) ? null : TxtProductImgPath.Text.Trim();

                    if (_currentItem == null) Core.Context.HolidayProducts.Add(product);
                }
                else if (_mode == 2)
                {
                    var cat = ComboCategories.SelectedItem as ItemCategories;
                    if (cat == null || string.IsNullOrEmpty(TxtPartnerName.Text) || !decimal.TryParse(TxtPartnerPrice.Text, out decimal price))
                    {
                        MessageBox.Show("Заполните корректно поля карточки партнера!");
                        return;
                    }

                    var partner = (_currentItem as Partners) ?? new Partners { IsActive = true };
                    partner.CategoryID = cat.CategoryID;
                    partner.PartnerName = TxtPartnerName.Text.Trim();
                    partner.Notes = TxtPartnerNotes.Text.Trim();
                    partner.IsCompany = CheckIsCompany.IsChecked ?? false;
                    partner.PersonalPrice = price;
                    partner.ImagePath = string.IsNullOrWhiteSpace(TxtPartnerImgPath.Text) ? null : TxtPartnerImgPath.Text.Trim();

                    if (_currentItem == null) Core.Context.Partners.Add(partner);
                }

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }


        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
