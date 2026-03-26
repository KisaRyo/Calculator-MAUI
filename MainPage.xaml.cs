using System.Data;

namespace Calculator;

public partial class MainPage : ContentPage
{
    private string _currentEntry = "0";
    private bool _isResultShowing = false;

    public MainPage()
    {
        InitializeComponent();
    }

    // Your extracted evaluation method
    public double EvaluateExpression(string expression)
    {
        try
        {
            var result = new System.Data.DataTable().Compute(expression, null);
            return Convert.ToDouble(result);
        }
        catch (Exception)
        {
            // Handles invalid expressions, syntax errors, etc.
            return double.NaN; 
        }
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        // Call your new method
        double result = EvaluateExpression(_currentEntry);

        // Check for NaN (from your catch block) or Infinity (from divide by zero)
        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            _currentEntry = "Error";
        }
        else
        {
            _currentEntry = result.ToString();
        }

        _isResultShowing = true;
        UpdateDisplay();
    }

    private void OnNumberClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string pressed = button.Text;

        if (_currentEntry == "Error")
        {
            _currentEntry = "0";
            _isResultShowing = false;
        }

        // Handle typing on a calculated result
        if (_isResultShowing)
        {
            if (pressed == ".")
            {
                // If they press decimal, unlock the result and let it append below
                _isResultShowing = false;
            }
            else
            {
                // If they press a regular number, start a brand new calculation
                _currentEntry = "0";
                _isResultShowing = false;
            }
        }

        // Prevent multiple decimals in a single number block
        if (pressed == ".")
        {
            // Isolate the current number being typed by finding the last operator
            int lastOpIndex = _currentEntry.LastIndexOfAny(new char[] { '+', '-', '*', '/' });
            string currentNumber = lastOpIndex == -1 ? _currentEntry : _currentEntry.Substring(lastOpIndex + 1);
            
            // If the current number already has a decimal, do nothing
            if (currentNumber.Contains(".")) 
                return; 
        }

        // Append the digit or decimal
        if (_currentEntry == "0" && pressed != ".")
            _currentEntry = pressed;
        else
            _currentEntry += pressed;

        UpdateDisplay();
    }

    private void OnOperatorClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string pressed = button.Text == "x" ? "*" : button.Text;

        _isResultShowing = false;
        
        if (_currentEntry.Length > 0 && "/*+-".Contains(_currentEntry[^1]))
        {
            _currentEntry = _currentEntry.Substring(0, _currentEntry.Length - 1) + pressed;
        }
        else
        {
            _currentEntry += pressed;
        }

        UpdateDisplay();
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        _currentEntry = "0";
        UpdateDisplay();
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        // If the screen says "Error", reset everything
        if (_currentEntry == "Error")
        {
            _currentEntry = "0";
            _isResultShowing = false;
            UpdateDisplay();
            return;
        }

        // If we are looking at a result, turn off the lock so we can edit it
        if (_isResultShowing)
        {
            _isResultShowing = false;
        }

        // Perform the deletion
        if (_currentEntry.Length > 1)
        {
            _currentEntry = _currentEntry.Substring(0, _currentEntry.Length - 1);
        }
        else
        {
            _currentEntry = "0";
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        DisplayText.Text = _currentEntry.Replace("*", "x");
    }
}