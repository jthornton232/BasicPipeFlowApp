using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace PipeFlow.UI
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private void UpdatePoints(List<double> x, List<double> y, double w = 400, double h = 240)
        {
            if (x is null || y is null || x.Count == 0 || y.Count == 0)
            {
                Points = new PointCollection();
                return;
            }

            XMax = x.Max();
            YMax = y.Max();

            // avoid zero ranges
            if (XMax == 0) XMax = 1e-9;
            if (YMax == 0) YMax = 1e-9;

            var pts = new PointCollection(x.Count);
            for (int i = 0; i < Math.Min(x.Count, y.Count); i++)
            {
                double nx = x[i] / XMax;   // 0..1
                double ny = y[i] / YMax;   // 0..1
                pts.Add(new System.Windows.Point(nx * w, (1 - ny) * h));
            }

            Points = pts;

            // Notify for derived labels
            PropertyChanged?.Invoke(this, new(nameof(XMaxText)));
            PropertyChanged?.Invoke(this, new(nameof(YMaxText)));
        }

        private readonly IFlowRunService _runner;
        private CancellationTokenSource? _cts;

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (!Equals(field, value)) { field = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name)); }
        }

        // UI inputs (bind these)
        public FlowKind SelectedKind { get => _selectedKind; set => Set(ref _selectedKind, value); }
        private FlowKind _selectedKind = FlowKind.Pipe;

        public Array FlowKinds => Enum.GetValues(typeof(FlowKind));

        public int Length { get => _length; set => Set(ref _length, value); }
        private int _length = 1;

        public int HalfHeight { get => _halfHeight; set => Set(ref _halfHeight, value); }
        private int _halfHeight = 1;

        public int Nx { get => _nx; set => Set(ref _nx, value); }
        private int _nx = 100;

        public int Ny { get => _ny; set => Set(ref _ny, value); }
        private int _ny = 100;

        public double Density { get => _density; set => Set(ref _density, value); }
        private double _density = 1.0;

        public double Viscosity { get => _viscosity; set => Set(ref _viscosity, value); }
        private double _viscosity = 1.0;

        public string ExportPath { get => _exportPath; set => Set(ref _exportPath, value); }
        private string _exportPath = "output.csv";

        // Outputs
        public List<double>? Position { get => _position; private set => Set(ref _position, value); }
        private List<double>? _position;

        public List<double>? Velocity { get => _velocity; private set => Set(ref _velocity, value); }
        private List<double>? _velocity;

        public string Status { get => _status; private set => Set(ref _status, value); }
        private string _status = "Ready";

        public bool IsBusy { get => _isBusy; private set { Set(ref _isBusy, value); RaiseCommandCanExecChanged(); } }
        private bool _isBusy;

        public double XMax { get; private set; }
        public double YMax { get; private set; }
        public string XMaxText => XMax.ToString("G4");
        public string YMaxText => YMax.ToString("G4");

        public PointCollection? Points { get => _points; private set => Set(ref _points, value); }
        private PointCollection? _points;

        // Commands
        public ICommand RunCommand { get; }
        public ICommand CancelCommand { get; }

        public MainViewModel(IFlowRunService runner)
        {
            _runner = runner;

            RunCommand = new RelayCommand(async () =>
            {
                _cts = new CancellationTokenSource();
                IsBusy = true;
                Status = "Computing...";
                try
                {
                    var req = new FlowRequest(
                    Kind: SelectedKind,
                    Geometry: new GeometryParams(Length, HalfHeight),
                    Mesh: new MeshParams(Nx, Ny),
                    Fluid: new FluidParams(Density, Viscosity));

                    var calc = await _runner.RunAsync(req, _cts.Token);
                    Position = calc.Position;   // base FlowCalculator’s arrays
                    Velocity = calc.Velocity;
                    UpdatePoints(Velocity, Position);
                    Status = $"Done → exported to \"{ExportPath}\"";
                }
                catch (OperationCanceledException) { Status = "Canceled"; }
                catch (Exception ex) { Status = $"Error: {ex.Message}"; }
                finally { IsBusy = false; _cts?.Dispose(); _cts = null; }
            }, () => !IsBusy);

            CancelCommand = new RelayCommand(() => _cts?.Cancel(), () => IsBusy);
        }

        private void RaiseCommandCanExecChanged()
        {
            (RunCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (CancelCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }

    // Simple RelayCommand
    public sealed class RelayCommand : ICommand
    {
        private readonly Func<Task>? _runAsync;
        private readonly Action? _run;
        private readonly Func<bool>? _can;
        public RelayCommand(Func<Task> runAsync, Func<bool>? can = null) { _runAsync = runAsync; _can = can; }
        public RelayCommand(Action run, Func<bool>? can = null) { _run = run; _can = can; }
        public bool CanExecute(object? p) => _can?.Invoke() ?? true;
        public async void Execute(object? p)
        {
            if (_runAsync is not null) await _runAsync();
            else _run?.Invoke();
        }
        public event EventHandler? CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
