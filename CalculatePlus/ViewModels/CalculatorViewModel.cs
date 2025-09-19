using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatePlus.Utilities;

namespace CalculatePlus.ViewModels
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        private double _memoryValue = 0;
        private string _display = "0";
        private string _expression = "";

        private bool _isNewEntry = true;
        private string? _currentOperation = null;
        private double _firstOperand = 0;

        public string Display
        {
            get => _display;
            set
            {
                _display = value;
                OnPropertyChanged();
            }
        }

        public string Expression
        {
            get => _expression;
            set
            {
                _expression = value;
                OnPropertyChanged();
            }
        }

        public ICommand ButtonCommand { get; }

        public CalculatorViewModel()
        {
            ButtonCommand = new RelayCommand(OnButtonPress);
        }

        private void OnButtonPress(object? parameter)
        {
            var button = parameter as string;
            if (button == null) return;
            
            switch (button)
            {
                // Clear Functions
                case "C":
                    Display = "0";
                    Expression = "";
                    _isNewEntry = true;
                    _firstOperand = 0;
                    _currentOperation = null;
                    break;
                case "CE":
                    Display = "0";
                    _isNewEntry = true;
                    break;
                case "⌫":
                    if (Display.Length > 1)
                        Display = Display.Substring(0, Display.Length - 1);
                    else
                        Display = "0";
                    break;

                // Memory Functions
                case "MC":
                    _memoryValue = 0;
                    break;
                case "MR":
                    Display = _memoryValue.ToString();
                    _isNewEntry = false;
                    break;
                case "MS":
                    _memoryValue = Convert.ToDouble(Display);
                    _isNewEntry = true;
                    break;
                case "M+":
                    _memoryValue += Convert.ToDouble(Display);
                    _isNewEntry = true;
                    break;
                case "M-":
                    _memoryValue -= Convert.ToDouble(Display);
                    _isNewEntry = true;
                    break;

                // Scientific & Unary Functions
                case "+/-":
                    if (Display != "0")
                        Display = Display.StartsWith("-") ? Display.Substring(1) : "-" + Display;
                    break;
                case "%":
                    Display = (Convert.ToDouble(Display) / 100).ToString();
                    _isNewEntry = true;
                    break;
                case "√":
                    try { Display = Math.Sqrt(Convert.ToDouble(Display)).ToString(); } catch { Display = "Error"; }
                    _isNewEntry = true;
                    break;
                case "x²":
                    Display = Math.Pow(Convert.ToDouble(Display), 2).ToString();
                    _isNewEntry = true;
                    break;
                case "sin":
                case "cos":
                case "tan":
                    try
                    {
                        double degrees = Convert.ToDouble(Display);
                        double radians = Math.PI / 180 * degrees;
                        double result = 0;

                        switch (button)
                        {
                            case "sin": result = Math.Sin(radians); break;
                            case "cos": result = Math.Cos(radians); break;
                            case "tan": result = Math.Tan(radians); break;
                        }

                        // If the result is very close to 0, set it to 0
                        if (Math.Abs(result) < 1E-12)
                        {
                            result = 0;
                        }

                        Display = Math.Round(result, 10).ToString();
                    }
                    catch { Display = "Error"; }
                    _isNewEntry = true;
                    break;
                case "log":
                    try { Display = Math.Log10(Convert.ToDouble(Display)).ToString(); } catch { Display = "Error"; }
                    _isNewEntry = true;
                    break;
                case "ln":
                    try { Display = Math.Log(Convert.ToDouble(Display)).ToString(); } catch { Display = "Error"; }
                    _isNewEntry = true;
                    break;

                // Operators
                case ".":
                    if (_isNewEntry)
                    {
                        Display = "0.";
                        _isNewEntry = false;
                    }
                    else if (!Display.Contains("."))
                    {
                        Display += ".";
                    }
                    break;
                case "=":
                    if (_currentOperation != null)
                    {
                        Expression = $"{_firstOperand} {_currentOperation} {Display} =";
                        try
                        {
                            string expressionToCompute = $"{_firstOperand} {_currentOperation?.Replace("×", "*").Replace("÷", "/")} {Display}";
                            var result = new System.Data.DataTable().Compute(expressionToCompute, null);
                            Display = result?.ToString() ?? "Error";
                        }
                        catch
                        {
                            Display = "Error";
                        }
                        _isNewEntry = true;
                        _currentOperation = null;
                    }
                    break;
                case "+":
                case "-":
                case "×":
                case "÷":
                    HandleOperator(button);
                    break;

                // Numbers
                default:
                    if (_isNewEntry)
                    {
                        Display = button;
                        _isNewEntry = false;
                    }
                    else
                    {
                        if (Display != "0")
                            Display += button;
                        else
                            Display = button;
                    }
                    break;
            }
        }

        private void HandleOperator(string operation)
        {
            if (!_isNewEntry && _currentOperation != null)
            {
                // Perform calculation if there's a pending operation
                try
                {
                    string expressionToCompute = $"{_firstOperand} {_currentOperation?.Replace('×', '*').Replace('÷', '/')} {Display}";
                    var result = new System.Data.DataTable().Compute(expressionToCompute, null);
                    if (result != null)
                    {
                        _firstOperand = Convert.ToDouble(result);
                        Display = _firstOperand.ToString();
                    }
                    else
                    {
                        Display = "Error";
                    }
                }
                catch
                {
                    Display = "Error";
                    _isNewEntry = true;
                    _currentOperation = null;
                    return;
                }
            }
            else
            {
                _firstOperand = Convert.ToDouble(Display);
            }

            _currentOperation = operation;
            Expression = $"{_firstOperand} {_currentOperation}";

            _isNewEntry = true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
