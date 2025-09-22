using Construction;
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
using Construction;

namespace PR7_ISRPO
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получение данных из TextBox и преобразование
                double width = double.Parse(WidthTextBox.Text);
                double length = double.Parse(LengthTextBox.Text);
                double height = double.Parse(HeightTextBox.Text);
                double windowHeight = double.Parse(WindowHeightTextBox.Text);
                double windowWidth = double.Parse(WindowWidthTextBox.Text);
                double doorHeight = double.Parse(DoorHeightTextBox.Text);
                double doorWidth = double.Parse(DoorWidthTextBox.Text);
                double rollWidth = double.Parse(RollWidthTextBox.Text);
                double linoleumWidth = double.Parse(LinoleumWidthTextBox.Text);
                double paintConsumption = double.Parse(PaintConsumptionTextBox.Text);
                double canVolume = double.Parse(CanVolumeTextBox.Text);

                Builder builder = new Builder();

                // Расчёт обоев
                int wallpaperCount = builder.PasteWallpaper(width, length, height, windowHeight, windowWidth, doorHeight, doorWidth, rollWidth);
                WallpaperResult.Text = $"Обои: {wallpaperCount} рулонов";

                // Расчёт линолеума
                double linoleumMeters = builder.LayLinoleum(width, length, linoleumWidth);
                LinoleumResult.Text = $"Линолеум: {linoleumMeters} метров";

                // Расчёт раски
                int cansCount = builder.CeilingPainting(width, length, paintConsumption, canVolume);
                PaintResult.Text = $"Краска: {cansCount} банок";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Какая-либо ошибка: {ex.Message}");
            }
        }
    }
}
