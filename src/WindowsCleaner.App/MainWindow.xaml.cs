
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace WindowsCleaner.App
{
    public partial class MainWindow : Window
    {
        private TextBlock _cpuText;
        private TextBlock _ramText;
        private TextBlock _diskText;
        private TextBlock _statusText;
        private readonly DispatcherTimer _timer;
        private readonly Process _currentProcess;

        public MainWindow()
        {
            InitializeComponent();

            _currentProcess = Process.GetCurrentProcess();

            Content = BuildLayout();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };

            _timer.Tick += (_, _) => UpdateTelemetry();
            _timer.Start();

            UpdateTelemetry();
        }

        private UIElement BuildLayout()
        {
            var root = new Grid
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 17, 25))
            };

            root.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(220)
            });

            root.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });

            var sidebar = new StackPanel
            {
                Background = new SolidColorBrush(Color.FromRgb(21, 24, 35)),
                Margin = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Stretch
            };

            var logo = new TextBlock
            {
                Text = "WINDOWS\nCLEANER",
                FontSize = 23,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(22, 28, 10, 35)
            };

            sidebar.Children.Add(logo);

            AddMenuButton(sidebar, "Dashboard", ShowDashboard);
            AddMenuButton(sidebar, "Cleaner", ShowCleaner);
            AddMenuButton(sidebar, "System Monitor", ShowMonitor);
            AddMenuButton(sidebar, "Performance", ShowPerformance);
            AddMenuButton(sidebar, "Network Tools", ShowNetwork);
            AddMenuButton(sidebar, "Settings", ShowSettings);

            Grid.SetColumn(sidebar, 0);
            root.Children.Add(sidebar);

            var main = new Grid
            {
                Margin = new Thickness(30)
            };

            Grid.SetColumn(main, 1);
            root.Children.Add(main);

            _mainContent = main;

            ShowDashboard();

            return root;
        }

        private Grid _mainContent;

        private void AddMenuButton(
            Panel panel,
            string title,
            Action action)
        {
            var button = new Button
            {
                Content = title,
                Height = 45,
                Margin = new Thickness(12, 4, 12, 4),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(15, 0, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(30, 34, 49)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += (_, _) => action();

            panel.Children.Add(button);
        }

        private void SetPage(string title, string description)
        {
            _mainContent.Children.Clear();

            var page = new StackPanel();

            page.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 8)
            });

            page.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 163, 180)),
                Margin = new Thickness(0, 0, 0, 25)
            });

            _mainContent.Children.Add(page);
            _currentPage = page;
        }

        private StackPanel _currentPage;

        private void ShowDashboard()
        {
            SetPage(
                "Dashboard",
                "Bem-vindo ao Windows Cleaner."
            );

            var cards = new WrapPanel
            {
                Margin = new Thickness(0, 10, 0, 20)
            };

            _cpuText = AddCard(cards, "PROCESSADOR", "Coletando...");
            _ramText = AddCard(cards, "MEMÓRIA", "Coletando...");
            _diskText = AddCard(cards, "ARMAZENAMENTO", "Coletando...");

            _currentPage.Children.Add(cards);

            _statusText = new TextBlock
            {
                Text = "Windows Cleaner iniciado.",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 145, 170)),
                Margin = new Thickness(0, 15, 0, 0)
            };

            _currentPage.Children.Add(_statusText);
        }

        private TextBlock AddCard(
            Panel panel,
            string title,
            string value)
        {
            var card = new Border
            {
                Width = 210,
                Height = 125,
                Margin = new Thickness(0, 0, 15, 15),
                Padding = new Thickness(18),
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromRgb(28, 32, 46))
            };

            var content = new StackPanel();

            content.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(145, 155, 180))
            });

            var valueText = new TextBlock
            {
                Text = value,
                FontSize = 23,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 15, 0, 0)
            };

            content.Children.Add(valueText);
            card.Child = content;
            panel.Children.Add(card);

            return valueText;
        }

        private void UpdateTelemetry()
        {
            try
            {
                _currentProcess.Refresh();

                if (_ramText != null)
                {
                    double memoryMb =
                        _currentProcess.WorkingSet64 / 1024.0 / 1024.0;

                    _ramText.Text = $"{memoryMb:F0} MB";
                }

                if (_diskText != null)
                {
                    var drive = new DriveInfo(
                        Path.GetPathRoot(Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData))
                    );

                    if (drive.IsReady)
                    {
                        double freeGb =
                            drive.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;

                        _diskText.Text = $"{freeGb:F1} GB livres";
                    }
                }

                if (_cpuText != null)
                {
                    _cpuText.Text = "Monitoramento ativo";
                }

                if (_statusText != null)
                {
                    _statusText.Text =
                        $"Última atualização: {DateTime.Now:HH:mm:ss}";
                }
            }
            catch
            {
                if (_statusText != null)
                {
                    _statusText.Text = "Não foi possível atualizar os dados.";
                }
            }
        }

        private void ShowCleaner()
        {
            SetPage(
                "Cleaner",
                "Ferramentas para analisar arquivos temporários."
            );

            var info = new TextBlock
            {
                Text =
                    "A análise e a limpeza de arquivos serão implementadas " +
                    "nas próximas etapas. Nenhum arquivo será apagado nesta versão.",
                FontSize = 15,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 10, 0, 20)
            };

            _currentPage.Children.Add(info);

            var openCleaner = new Button
            {
                Content = "Abrir Cleaner",
                Width = 140,
                Height = 40,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            openCleaner.Click += (_, _) =>
            {
                MessageBox.Show(
                    "O módulo Cleaner está sendo preparado.",
                    "Windows Cleaner",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            };

            _currentPage.Children.Add(openCleaner);
        }

        private void ShowMonitor()
        {
            SetPage(
                "System Monitor",
                "Informações básicas do aplicativo."
            );

            _currentPage.Children.Add(new TextBlock
            {
                Text =
                    "Memória utilizada pelo Windows Cleaner: " +
                    $"{_currentProcess.WorkingSet64 / 1024 / 1024} MB",
                Foreground = Brushes.White,
                FontSize = 16
            });
        }

        private void ShowPerformance()
        {
            SetPage(
                "Performance",
                "Gerenciamento de desempenho."
            );

            AddInformation(
                "O módulo Performance será desenvolvido nas próximas etapas."
            );
        }

        private void ShowNetwork()
        {
            SetPage(
                "Network Tools",
                "Ferramentas de conectividade."
            );

            AddInformation(
                "As ferramentas de rede serão adicionadas nas próximas etapas."
            );
        }

        private void ShowSettings()
        {
            SetPage(
                "Settings",
                "Configurações do Windows Cleaner."
            );

            AddInformation(
                "As configurações do aplicativo serão implementadas em breve."
            );
        }

        private void AddInformation(string message)
        {
            _currentPage.Children.Add(new TextBlock
            {
                Text = message,
                FontSize = 15,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 10, 0, 0)
            });
        }

        protected override void OnClosed(EventArgs e)
        {
            _timer.Stop();
            _currentProcess.Dispose();

            base.OnClosed(e);
        }
    }
}
