using Microsoft.Maui.Controls;
using MauiCalculator.Services;
using System;

namespace MauiCalculator.Pages
{
    public partial class ScientificPage : ContentPage
    {
        double _lastValue = 0;
        string _lastOperator = "";
        bool _isNewEntry = true;

        public ScientificPage()
        {
            InitializeComponent();
        }

        void OnNumberClicked(object sender, EventArgs e)
        {
            string num = ((Button)sender).CommandParameter.ToString();
            if (_isNewEntry || Display.Text == "0")
            {
                Display.Text = num;
                _isNewEntry = false;
            }
            else
                Display.Text += num;
        }

        void OnDecimal(object sender, EventArgs e)
        {
            if (_isNewEntry)
            {
                Display.Text = "0.";
                _isNewEntry = false;
            }
            else if (!Display.Text.Contains("."))
                Display.Text += ".";
        }

        void OnClear(object sender, EventArgs e)
        {
            Display.Text = "0";
            _lastValue = 0;
            _lastOperator = "";
            _isNewEntry = true;
        }

        void OnBackspace(object sender, EventArgs e)
        {
            if (Display.Text.Length > 1)
                Display.Text = Display.Text[..^1];
            else
                Display.Text = "0";
        }

        void OnPlusMinus(object sender, EventArgs e)
        {
            if (double.TryParse(Display.Text, out double val))
                Display.Text = (-val).ToString();
        }

        void OnPercent(object sender, EventArgs e)
        {
            if (double.TryParse(Display.Text, out double val))
                Display.Text = (val / 100).ToString();
        }

        void OnOperatorClicked(object sender, EventArgs e)
        {
            string op = ((Button)sender).CommandParameter.ToString();
            if (double.TryParse(Display.Text, out double current))
            {
                if (!string.IsNullOrEmpty(_lastOperator))
                    _lastValue = Calculate(_lastValue, current, _lastOperator);
                else
                    _lastValue = current;

                _lastOperator = op;
                _isNewEntry = true;
                Display.Text = _lastValue.ToString();
            }
        }

        void OnEquals(object sender, EventArgs e)
        {
            if (double.TryParse(Display.Text, out double current))
            {
                try
                {
                    double result = string.IsNullOrEmpty(_lastOperator)
                        ? current
                        : Calculate(_lastValue, current, _lastOperator);
                    Display.Text = result.ToString();
                }
                catch (DivideByZeroException)
                {
                    Display.Text = "∞";
                }

                _lastOperator = "";
                _lastValue = 0;
                _isNewEntry = true;
            }
        }

        void OnFunctionClicked(object sender, EventArgs e)
        {
            string func = ((Button)sender).CommandParameter.ToString();
            if (!double.TryParse(Display.Text, out double val)) return;

            double result = val;

            try
            {
                switch (func)
                {
                    case "sqrt": result = CalculatorService.Sqrt(val); break;
                    case "sqr": result = CalculatorService.Pow(val, 2); break;
                    case "exp": result = CalculatorService.Exp(val); break;
                    case "ln": result = CalculatorService.Ln(val); break;
                    case "log": result = CalculatorService.Log(val); break;
                    case "sin": result = CalculatorService.Sin(val); break;
                    case "cos": result = CalculatorService.Cos(val); break;
                    case "tan": result = CalculatorService.Tan(val); break;
                }
            }
            catch (Exception ex)
            {
                Display.Text = "Hata";
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return;
            }

            Display.Text = result.ToString();
            _isNewEntry = true;
        }

        double Calculate(double a, double b, string op)
        {
            return op switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => CalculatorService.SafeDivide(a, b),
                _ => b
            };
        }
    }
}
