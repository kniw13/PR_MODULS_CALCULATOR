using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace CALCULATER
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        private string _expression = string.Empty;
        private string _result = string.Empty;
        private string _errorMessage = string.Empty;
        private readonly ObservableCollection<HistoryEntry> _history = new ObservableCollection<HistoryEntry>();

        public CalculatorViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate, CanCalculate);
        }

        public string Expression
        {
            get => _expression;
            set
            {
                if (_expression != value)
                {
                    _expression = value;
                    OnPropertyChanged(nameof(Expression));
                }
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged(nameof(Result));
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(nameof(ErrorMessage));
                }
            }
        }

        public ObservableCollection<HistoryEntry> History => _history;

        public ICommand CalculateCommand { get; }

        private bool CanCalculate() => true; 

        private void Calculate()
        {
            
            Result = string.Empty;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Expression))
            {
                ErrorMessage = "Пустое выражение";
                AddHistory(Expression, "Пустое выражение", true);
                return;
            }

            try
            {
                double res = ExpressionEvaluator.Evaluate(Expression);
                Result = res.ToString();
                AddHistory(Expression, res.ToString(), false);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                AddHistory(Expression, ex.Message, true);
            }
        }

        private void AddHistory(string expr, string message, bool isError)
        {
            string display = isError ? $"{expr} → Ошибка: {message}" : $"{expr} = {message}";
            _history.Add(new HistoryEntry(display));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Вспомогательный класс для истории
    public class HistoryEntry
    {
        public string DisplayText { get; }
        public HistoryEntry(string displayText) => DisplayText = displayText;
    }

    // Простая реализация ICommand
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}