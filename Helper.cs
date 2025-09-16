using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows;
using System.IO;

namespace Practica04
{
    internal static class Helper
    {
        public static BitmapImage LoadPhoto(string namePhoto)
        {
            var photo = new BitmapImage();
            if (!string.IsNullOrEmpty(namePhoto))
            {
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                string imagePath = Path.Combine(imagesFolder, namePhoto);
                if (File.Exists(imagePath))
                {
                    try
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        photo = bitmap;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Фотография сотрудника не найдена!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }

            }
            return photo;
        }
    }
}
