using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System;
using System.Linq;
using Lab_2.Сферы;

namespace Lab_2
{
    public partial class MainWindow : Window
    {
        private CEnemyTemplateList templates;
        private   CPlayer player = new CPlayer();
        private IEnemy currentEnemy;
        private IEnemy shownEnemy;  // чтобы не перезагружать картинку на каждый клик
        private int kills;          // сколько противников побеждено: от этого растёт сложность

        private string jsonFolder;              // папка, где лежит выбранный json
        private string extraIconsFolder;        // папка с иконками, если пользователь указал её вручную
        private bool askedForIconsFolder;       // спрашиваем про папку с иконками не больше одного раза


        private CController controller;
        private DispatcherTimer timer;


        private readonly ISaveList<CPlayer> playerSaver = new PlayerSaver();  
        private readonly string savePath = "player.json";
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;    
        }


        private void addObjectInScene(object sender, CControllerEventArgs e)
        {
            Scene.Children.Add(e.sprite);
        }
        private void removeObjectFromScene(object sender, CControllerEventArgs e)
        {
            Scene.Children.Remove(e.sprite);
        }
        private void logMessage(object sender, CControllerEventArgs e)
        {
            LogListBox.Items.Insert(0, e.msg);    
        }
        private void OnEnemyDamaged(object sender, CEnemyEventArgs e)
        {
            UpdateUI();
        }
        private void OnEnemyDied(object sender, CEnemyEventArgs e)
        {
            player.AddGold(e.gold);    
            kills++;                 
            SpawnNextEnemy();
        }
        private void OnEnemyGoOut(object sender, CEnemyEventArgs e)
        {
            SpawnNextEnemy();          
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            player = playerSaver.Load(savePath);
            Closing += (s, ev) => playerSaver.Save(player, savePath);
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
            controller = new CController(4.0, 0, new Size(Scene.Width, Scene.Height));
            controller.addObject    += addObjectInScene;
            controller.removeObject += removeObjectFromScene;
            controller.removeObject += logMessage;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateUI();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            player.Update(0.1);          // перезарядка и активные бонусы
            controller.update(0.1);      // появление и исчезновение сфер
            currentEnemy.Update(0.1);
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
            if (currentEnemy != null)
            {
                currentEnemy.takedamage -= OnEnemyDamaged;
                currentEnemy.enemydie   -= OnEnemyDied;
                currentEnemy.enemygoout -= OnEnemyGoOut;
               
            }
            string enemyTypeName = template.GetType().Name.Replace("Template", "");
            currentEnemy = EnemyFactory.CreateEnemy(enemyTypeName, template, player.Lvl - 1);
            currentEnemy.takedamage += OnEnemyDamaged;
            currentEnemy.enemydie   += OnEnemyDied;
            currentEnemy.enemygoout += OnEnemyGoOut;
            return true;

        }

        private void Scene_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(Scene);

            if (controller.mouseClick(pos, player))   // сфера приняла клик
            {
                UpdateUI();
                return;
            }

            AttackEnemy();
        }

        // Добавленный обработчик для Image в XAML (минимальное изменение)
        private void EnemyImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AttackEnemy();
            e.Handled = true;
        }

        //  бывший EnemyImage_MouseLeftButtonDown, теперь с перезарядкой
        private void AttackEnemy()
        {
            currentEnemy.TakeDamage(player.DealDamage(), out _);
            player.StartCooldown();
       
        }


        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!player.TryUpgrade())
                MessageBox.Show("Не хватает золота для улучшения");

            UpdateUI();
        }
        private void CooldownUpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!player.TryUpgradeCooldown())
                MessageBox.Show("Не хватает золота для улучшения");

            UpdateUI();
        }
        private void UpdateUI()
        {
            GoldText.Text = $"Золото: {player.Gold}";
            DamageText.Text = $"Урон: {player.Damage}";
            LvlText.Text = $"Уровень: {player.Lvl}\nЦена: {player.UpgradeCost}";
            LvlForUpdate.Text = $"Цена: {player.UpgradeCost}";

            CooldownText.Text = player.CanClick ? "" : $"Перезарядка: {player.GetCooldownRemaining():F1} с";
            CooldownUpgradeButton.Content = $"Перезарядка ур. {player.CooldownLvl}\nЦена: {player.CooldownUpgradeCost}";
            BonusesText.Text = string.Join("\n",
            player.ActiveBonuses.Select(b => $"{b.Name}  {b.Remaining:F1} с"));

            if (currentEnemy == null) return;

            string healthText = $"{currentEnemy.CurrentHitPoints} / {currentEnemy.MaxHitPoints}";
            if (currentEnemy is CArmoredEnemy armored)
                healthText += $"\nБроня: {armored.Armor}";
            EnemyHealthText.Text = healthText;

            if (currentEnemy != shownEnemy)   // новый противник: имя из json и его иконка
            {
                shownEnemy = currentEnemy;
                EnemyNameText.Text = currentEnemy.Name;
                EnemyImage.Source = LoadIcon(currentEnemy.IconName);
            }
        }
    }
}