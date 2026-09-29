using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
       
        private CEnemyTemplateList templates;
        private readonly Player player = new Player();
        private Enemy currentEnemy;
        private Enemy shownEnemy;   // чтобы не перезагружать картинку на каждый клик
        private int kills;          // сколько противников побеждено: от этого растёт сложность
        //из 1 лабы
        private string iconsFolderPath;

        private bool TrySelectIconsFolder()
        {
            MessageBox.Show("Выберите папку с иконками противников");

            OpenFolderDialog dialog = new OpenFolderDialog();

            if (dialog.ShowDialog() != true)
                return false;

            iconsFolderPath = dialog.FolderName;
            return true;
        }
        private bool TryLoadEnemyTemplates(out CEnemyTemplateList templates)
        {
            templates = null;

            MessageBox.Show("Выберите файл enemies.json с шаблонами противников");

            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json"
            };

            if (dialog.ShowDialog() != true)
                return false;

            templates = new CEnemyTemplateList();
            templates.LoadFromJson(dialog.FileName);
            return true;
        }

    }
}