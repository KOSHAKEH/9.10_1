using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;


namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Grid mainGrid = new Grid();
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            UniformGrid buttonGrid = new UniformGrid
            {
                Rows = 5,
                Columns = 4,
                Margin = new Thickness(10)
            };
            Grid.SetColumn(buttonGrid, 0);

            string[] colorNames = {
                "Navy", "Blue", "Aqua", "Teal", "Olive", "Green", "Lime", "Yellow",
                "Orange", "Red", "Maroon", "Fuchsia", "Purple", "Black", "Silver", "Gray", "White"
            };

            foreach (string colorName in colorNames)
            {
                Button button = new Button
                {
                    Content = colorName,
                    Foreground = (Brush)typeof(Brushes).GetProperty(colorName).GetValue(null),
                    Margin = new Thickness(2)
                };
                buttonGrid.Children.Add(button);
            }

            mainGrid.Children.Add(buttonGrid);
            Content = mainGrid;
        }
    }
}
