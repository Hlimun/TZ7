using System.ComponentModel;
using System.Runtime.CompilerServices;
using TZ7.Infrastructure;
using System.Windows.Input;
using System.Windows.Threading;
using TZ7.Models;
using System.IO;
using System.Text.Json;

namespace TZ7.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public ICommand ClickCommand { get; }
        public RelayCommand BuyClickUpCommand { get; }
        public RelayCommand BuyAutoClickerCommand { get; }
        public RelayCommand SwitchAutoClickerCommand { get; }
        public ICommand DeleteProgressCommand { get; }
        private readonly DispatcherTimer _autoTimer;
        private const string FileNameForSave = "save.json";

        public MainViewModel()
        {
            ClickCommand = new RelayCommand(() => Score += ClickPower);

            BuyClickUpCommand = new RelayCommand(
                execute: () =>
                {
                    Score -= ClickUpCost;
                    ClickPower++;
                    ClickUpCost *= 2;
                },
                canExecute: () => Score >= ClickUpCost
            );

            BuyAutoClickerCommand = new RelayCommand(
                execute: () =>
                {
                    Score -= AutoClickerCost;
                    AutoClickerCount++;
                },
                canExecute: () => Score >= AutoClickerCost
            );

            SwitchAutoClickerCommand = new RelayCommand(
                execute: () => { SwitchAutoClicker = !SwitchAutoClicker; },
                canExecute: () => AutoClickerCount > 0
            );

            DeleteProgressCommand = new RelayCommand(() =>
            {
                Score = 0;
                ClickPower = 1;
                ClickUpCost = 10;
                AutoClickerCount = 0;
                SwitchAutoClicker = true;

                if (File.Exists(FileNameForSave))
                    File.Delete(FileNameForSave);
            });

            _autoTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _autoTimer.Tick += (_, _) =>
            {
                if (AutoClickerCount > 0 && SwitchAutoClicker == true)
                {
                    Score += AutoClickerCount;
                }
            };
            _autoTimer.Start();
            Load();
        }

        private int _score;
        public int Score
        {
            get => _score;
            set
            {
                if(_score == value)
                {
                    return;
                }
                _score = value;
                BuyClickUpCommand.RaiseCanExecuteChanged();
                BuyAutoClickerCommand.RaiseCanExecuteChanged();
                OnPropertyChanged();
            }
        }

        private int _clickPower = 1;
        public int ClickPower
        {
            get => _clickPower;
            set
            {
                if (_clickPower == value) return;
                _clickPower = value;
                OnPropertyChanged();
            }
        }

        private int _clickUpCost = 10;
        public int ClickUpCost
        {
            get => _clickUpCost;
            set
            {
                if (_clickUpCost == value) return;
                _clickUpCost = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ClickUpText));
            }
        }

        private int _autoClickerCount = 0;
        public int AutoClickerCount
        {
            get => _autoClickerCount;
            set
            {
                if (_autoClickerCount == value) return;
                _autoClickerCount = value;
                OnPropertyChanged();
                SwitchAutoClickerCommand.RaiseCanExecuteChanged();
            }
        }

        private bool _switchAutoClicker = true;
        public bool SwitchAutoClicker
        {
            get => _switchAutoClicker;
            set
            {
                if (_switchAutoClicker == value) return;
                _switchAutoClicker = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SwitchAutoClickerText));
            }
        }
        public string SwitchAutoClickerText => SwitchAutoClicker ? "Автокликер: ВКЛ" : "Автокликер: ВЫКЛ";

        public int AutoClickerCost => 100;
        public string ClickUpText => $"Усиление клика ({ClickUpCost})";
        public string AutoClickerText => $"Автокликер ({AutoClickerCost})";

        public void Save()
        {
            _autoTimer.Stop();

            var state = new GState
            {
                Score = Score,
                ClickPower = ClickPower,
                ClickUpCost = ClickUpCost,
                AutoClickerCount = AutoClickerCount,
                SwitchAutoClicker = SwitchAutoClicker
            };

            var json = JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileNameForSave, json);

            _autoTimer.Start();
        }

        public void Load()
        {
            if (!File.Exists(FileNameForSave)) return;

            try
            {
                var json = File.ReadAllText(FileNameForSave);
                var state = JsonSerializer.Deserialize<GState>(json);
                if (state == null) return;

                Score = state.Score;
                ClickPower = state.ClickPower;
                ClickUpCost = state.ClickUpCost;
                AutoClickerCount = state.AutoClickerCount;
                SwitchAutoClicker = state.SwitchAutoClicker;
            }
            catch(Exception)
            {
                
            }
        }
    }
}
