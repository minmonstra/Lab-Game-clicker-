using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab_2
{
    public partial class MainWindow : Window
    {
        private CEnemyTemplateList templates;
        private readonly Player player = new Player();
        private Enemy currentEnemy;
        private Enemy shownEnemy;   // чтобы не перезагружать картинку на каждый клик
        private int kills;          // сколько противников побеждено: от этого растёт сложность

        private string jsonFolder;              // папка, где лежит выбранный json
        private string extraIconsFolder;        // папка с иконками, если пользователь указал её вручную
        private bool askedForIconsFolder;       // спрашиваем про папку с иконками не больше одного раза

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;   // диалоги и Close() безопасны только после загрузки окна
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (!TryLoadEnemyTemplates(out templates))
            {
                Close();
                return;
            }

            if (!SpawnNextEnemy())
            {
                MessageBox.Show("В файле нет противников. Создайте их в редакторе из Лабы 1.");
                Close();
                return;
            }

            UpdateUI();
        }

        // пользователь сам выбирает json с шаблонами противников
        private bool TryLoadEnemyTemplates(out CEnemyTemplateList templates)
        {
            templates = null;

            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите файл enemies.json с шаблонами противников",
                Filter = "JSON файлы (*.json)|*.json"
            };

            while (dialog.ShowDialog() == true)
            {
                try
                {
                    CEnemyTemplateList loaded = new CEnemyTemplateList();
                    loaded.LoadFromJson(dialog.FileName);

                    templates = loaded;
                    jsonFolder = System.IO.Path.GetDirectoryName(dialog.FileName);
                    return true;
                }
                catch (Exception)
                {
                    MessageBox.Show("Не удалось прочитать файл. Выберите enemies.json, сохранённый в редакторе.");
                }
            }

            return false;   // пользователь закрыл диалог
        }

        // ищем иконку: рядом с json, в его подпапке Icons, затем в папке, указанной вручную
        private string FindIconPath(string iconName)
        {
            if (string.IsNullOrEmpty(iconName))
                return null;

            string[] folders =
            {
                jsonFolder,
                jsonFolder == null ? null : System.IO.Path.Combine(jsonFolder, "Icons"),
                extraIconsFolder
            };

            foreach (string folder in folders)
            {
                if (string.IsNullOrEmpty(folder)) continue;

                string path = System.IO.Path.Combine(folder, iconName);
                if (System.IO.File.Exists(path))
                    return path;
            }

            return null;
        }

        private ImageSource LoadIcon(string iconName)
        {
            string path = FindIconPath(iconName);

            if (path == null && !askedForIconsFolder)
            {
                askedForIconsFolder = true;
                MessageBox.Show("Иконка не найдена рядом с файлом json. Выберите папку с иконками противников");

                OpenFolderDialog dialog = new OpenFolderDialog();
                if (dialog.ShowDialog() == true)
                {
                    extraIconsFolder = dialog.FolderName;
                    path = FindIconPath(iconName);
                }
            }

            if (path == null)   // прозрачная заглушка, чтобы по области противника всё равно можно было кликать
                return BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgra32, null, new byte[4], 4);

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;   // файл не блокируется после загрузки
            image.UriSource = new Uri(path);
            image.EndInit();
            return image;
        }

        // выбор следующего противника по шансам, масштабирование модификаторами
        private bool SpawnNextEnemy()
        {
            CEnemyTemplate template = templates.GetRandomTemplate();
            if (template == null)
                return false;

            currentEnemy = new Enemy(template, player.Lvl - 1);
            return true;
        }

        // клик по иконке
        private void EnemyImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentEnemy == null) return;

            if (currentEnemy.TakeDamage(player.DealDamage(), out BigNumber reward))
            {
                player.AddGold(reward);
                kills++;
                SpawnNextEnemy();
            }

            UpdateUI();
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!player.TryUpgrade())
                MessageBox.Show("Не хватает золота для улучшения");

            UpdateUI();
        }

        private void UpdateUI()
        {
            GoldText.Text = $"Золото: {player.Gold}";
            DamageText.Text = $"Урон: {player.Damage}";
            LvlText.Text = $"Уровень: {player.Lvl}\nЦена: {player.UpgradeCost}";
            LvlForUpdate.Text = $"Цена: {player.UpgradeCost}";

            if (currentEnemy == null) return;

            EnemyHealthText.Text = $"{currentEnemy.CurrentHitPoints} / {currentEnemy.MaxHitPoints}";

            if (currentEnemy != shownEnemy)   // новый противник: имя из json и его иконка
            {
                shownEnemy = currentEnemy;
                EnemyNameText.Text = currentEnemy.Name;
                EnemyImage.Source = LoadIcon(currentEnemy.IconName);
            }
        }
    }
}