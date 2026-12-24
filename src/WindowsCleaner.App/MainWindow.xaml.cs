
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace WindowsCleaner;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _monitorTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private TextBlock? _cpuText;
    private TextBlock? _ramText;
    private TextBlock? _diskText;
    private TextBlock? _cleanerSummary;
    private ListBox? _cleanerList;
    private readonly List<string> _cleanableFiles = [];

    public MainWindow()
    {
        InitializeComponent();
        ShowDashboard();
        _monitorTimer.Tick += (_, _) => UpdateTelemetry();
        _monitorTimer.Start();
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => ShowDashboard();
    private void Cleaner_Click(object sender, RoutedEventArgs e) => ShowCleaner();
    private void Monitor_Click(object sender, RoutedEventArgs e) => ShowMonitor();
    private void Settings_Click(object sender, RoutedEventArgs e) => ShowSettings();

    private void SetPage(string title, string subtitle, UIElement content)
    {
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
        PageHost.Content = content;
    }

    private Border Card(string title, string value, string detail)
    {
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = title, Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"), FontSize = 12 });

        var valueText = new TextBlock
        {
            Text = value,
            FontSize = 27,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 10, 0, 3)
        };

        stack.Children.Add(valueText);
        stack.Children.Add(new TextBlock { Text = detail, Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"), FontSize = 11 });

        if (title == "PROCESSADOR") _cpuText = valueText;
        if (title == "MEMÓRIA") _ramText = valueText;
        if (title == "ARMAZENAMENTO") _diskText = valueText;

        return new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("Panel"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(18),
            Margin = new Thickness(0, 0, 12, 12),
            Child = stack
        };
    }

    private void ShowDashboard()
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var intro = new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("Panel2"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(22),
            Margin = new Thickness(0, 0, 0, 14)
        };

        intro.Child = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = "Seu computador, sob controle.", FontSize = 23, FontWeight = FontWeights.Bold },
                new TextBlock { Text = "Acompanhe recursos do sistema e faça manutenções com segurança.", Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"), Margin = new Thickness(0, 7, 0, 0) }
            }
        };

        grid.Children.Add(intro);

        var cards = new UniformGrid { Columns = 3 };

        Card("PROCESSADOR", "Coletando…", "Uso atual");
        cards.Children.Add(Card("PROCESSADOR", "Coletando…", "Uso atual"));
        cards.Children.Add(Card("MEMÓRIA", "Coletando…", "Memória do processo"));
        cards.Children.Add(Card("ARMAZENAMENTO", GetSystemDriveFree(), "Espaço livre na unidade do Windows"));

        Grid.SetRow(cards, 1);
        grid.Children.Add(cards);

        var openCleaner = new Button
        {
            Content = "Abrir Cleaner",
            Width = 140,
            HorizontalAlignment = HorizontalAlignment.Left
        };

        openCleaner.Click += (_, _) => ShowCleaner();

        var bottom = new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("Panel"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(18),
            Margin = new Thickness(0, 4, 0, 0)
        };

        bottom.Child = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = "COMECE POR AQUI", FontWeight = FontWeights.Bold, FontSize = 13 },
                new TextBlock { Text = "Abra Cleaner para analisar arquivos temporários antes de removê-los.", Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"), Margin = new Thickness(0, 8, 0, 12) },
                openCleaner
            }
        };

        Grid.SetRow(bottom, 2);
        grid.Children.Add(bottom);

        SetPage("Dashboard", "Visão geral do seu computador", grid);
        UpdateTelemetry();
    }

    private string GetSystemDriveFree()
    {
        try
        {
            var d = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
            return $"{d.AvailableFreeSpace / 1024d / 1024 / 1024:N1} GB";
        }
        catch
        {
            return "Indisponível";
        }
    }

    private void UpdateTelemetry()
    {
        if (_cpuText is not null)
            _cpuText.Text = "Monitoramento ativo";

        if (_ramText is not null)
            _ramText.Text = $"{Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024:N0} MB";

        if (_diskText is not null)
            _diskText.Text = GetSystemDriveFree();
    }

    private void ShowCleaner()
    {
        _cleanableFiles.Clear();

        var panel = new DockPanel();
        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 12)
        };

        var scan = new Button { Content = "Analisar temporários", Margin = new Thickness(0, 0, 8, 0) };
        var clean = new Button
        {
            Content = "Excluir selecionados",
            Background = (System.Windows.Media.Brush)FindResource("Accent")
        };

        actions.Children.Add(scan);
        actions.Children.Add(clean);
        DockPanel.SetDock(actions, Dock.Top);
        panel.Children.Add(actions);

        _cleanerSummary = new TextBlock
        {
            Text = "A análise não altera arquivos. Clique em Analisar temporários.",
            Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"),
            Margin = new Thickness(0, 0, 0, 10)
        };

        DockPanel.SetDock(_cleanerSummary, Dock.Top);
        panel.Children.Add(_cleanerSummary);

        _cleanerList = new ListBox
        {
            Background = (System.Windows.Media.Brush)FindResource("Panel"),
            Foreground = (System.Windows.Media.Brush)FindResource("TextMain"),
            BorderThickness = new Thickness(0),
            Padding = new Thickness(10)
        };

        panel.Children.Add(_cleanerList);

        scan.Click += (_, _) => ScanTemp();
        clean.Click += (_, _) => CleanTemp();

        SetPage("Cleaner", "Analise primeiro; você decide o que será removido.", panel);
    }

    private void ScanTemp()
    {
        _cleanableFiles.Clear();
        _cleanerList?.Items.Clear();

        long bytes = 0;
        string temp = Path.GetTempPath();

        try
        {
            foreach (var file in Directory.EnumerateFiles(temp, "*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var info = new FileInfo(file);

                    if (!info.Exists || (DateTime.UtcNow - info.LastWriteTimeUtc).TotalDays < 1)
                        continue;

                    _cleanableFiles.Add(file);
                    bytes += info.Length;
                    _cleanerList?.Items.Add($"{info.Name}   •   {info.Length / 1024d:N1} KB");
                }
                catch { }
            }

            _cleanerSummary!.Text =
                $"{_cleanableFiles.Count} arquivos antigos encontrados • {bytes / 1024d / 1024:N2} MB estimados. Somente a pasta temporária do usuário foi analisada.";
        }
        catch (Exception ex)
        {
            _cleanerSummary!.Text = $"Não foi possível analisar: {ex.Message}";
        }
    }

    private void CleanTemp()
    {
        if (_cleanableFiles.Count == 0)
        {
            MessageBox.Show(
                "Faça uma análise primeiro e verifique se há arquivos elegíveis.",
                "Windows Cleaner",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Deseja tentar excluir {_cleanableFiles.Count} arquivos temporários antigos? Arquivos em uso serão ignorados.",
            "Confirmar limpeza",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (answer != MessageBoxResult.Yes)
            return;

        int deleted = 0;

        foreach (var file in _cleanableFiles.ToArray())
        {
            try
            {
                File.Delete(file);
                deleted++;
            }
            catch { }
        }

        _cleanableFiles.Clear();
        _cleanerList?.Items.Clear();

        _cleanerSummary!.Text =
            $"Limpeza concluída. {deleted} arquivos removidos; arquivos bloqueados ou sem permissão foram ignorados.";
    }

    private void ShowMonitor()
    {
        var stack = new StackPanel();

        stack.Children.Add(new TextBlock
        {
            Text = "Processos em execução",
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 10)
        });

        var refresh = new Button
        {
            Content = "Atualizar lista",
            Width = 130,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var list = new DataGrid
        {
            AutoGenerateColumns = true,
            IsReadOnly = true,
            CanUserAddRows = false,
            Background = (System.Windows.Media.Brush)FindResource("Panel"),
            Foreground = (System.Windows.Media.Brush)FindResource("TextMain")
        };

        void Load()
        {
            var rows = Process.GetProcesses()
                .Select(p =>
                {
                    try
                    {
                        return new
                        {
                            p.ProcessName,
                            p.Id,
                            MemoryMB = Math.Round(p.WorkingSet64 / 1024d / 1024, 1)
                        };
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(x => x != null)
                .OrderByDescending(x => x!.MemoryMB)
                .Take(100)
                .ToList();

            list.ItemsSource = rows;
        }

        refresh.Click += (_, _) => Load();

        stack.Children.Add(refresh);
        stack.Children.Add(list);

        Load();

        SetPage("System Monitor", "Lista de processos e consumo aproximado de memória.", stack);
    }

    private void ShowSettings()
    {
        var stack = new StackPanel();

        stack.Children.Add(new TextBlock
        {
            Text = "Configurações",
            FontSize = 20,
            FontWeight = FontWeights.Bold
        });

        stack.Children.Add(new TextBlock
        {
            Text = "Esta primeira versão funciona localmente e não exige conta. Os módulos serão adicionados por etapas.",
            Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 10, 0, 0)
        });

        stack.Children.Add(new TextBlock
        {
            Text = $"Pasta de dados: {Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\\WindowsCleaner",
            Foreground = (System.Windows.Media.Brush)FindResource("TextMuted"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 16, 0, 0)
        });

        SetPage("Settings", "Preferências do aplicativo", stack);
    }
}
