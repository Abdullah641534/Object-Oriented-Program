using System;
using System.Globalization;
using System.Windows.Forms;
namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupCalculator();
        }
        decimal firstNumber = 0;
        string operation = "";
        bool newNumber = true;

        // Connect all buttons
        private void SetupCalculator()
        {
            txtDisplay.Text = "0";

            // Number buttons
            for (int i = 0; i <= 9; i++)
            {
                Button btn = FindButton("btn" + i);

                if (btn != null)
                {
                    btn.Click += Number_Click;
                }
            }

            // Operator buttons
            WireButton("btnPlus", (s, e) => SetOperator("+"));
            WireButton("btnMinus", (s, e) => SetOperator("-"));
            WireButton("btnMultiply", (s, e) => SetOperator("*"));
            WireButton("btnDivide", (s, e) => SetOperator("/"));

            // Equal button
            WireButton("btnEqual", (s, e) => Calculate());

            // Extra buttons
            WireButton("btnClear", (s, e) => Clear());
            WireButton("btnDelete", (s, e) => Delete());
            WireButton("btnPercent", (s, e) => Percentage());
            WireButton("btnPlusMinus", (s, e) => PlusMinus());
            WireButton("btnDecimal", (s, e) => DecimalPoint());
        }

        // Find button by name
        private Button FindButton(string name)
        {
            Control[] controls = Controls.Find(name, true);

            if (controls.Length > 0)
                return controls[0] as Button;

            return null;
        }

        // Connect button click event
        private void WireButton(string name, EventHandler action)
        {
            Button btn = FindButton(name);

            if (btn != null)
                btn.Click += action;
        }

        // Number button
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (newNumber || txtDisplay.Text == "0")
            {
                txtDisplay.Text = btn.Text;
                newNumber = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        // Decimal point
        private void DecimalPoint()
        {
            if (newNumber)
            {
                txtDisplay.Text = "0.";
                newNumber = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        // Select operator
        private void SetOperator(string op)
        {
            if (!decimal.TryParse(txtDisplay.Text,
                out decimal value))
                return;

            if (operation != "" && !newNumber)
            {
                Calculate();
                if (txtDisplay.Text == "Error")
                    return;
            }

            firstNumber = decimal.Parse(txtDisplay.Text);
            operation = op;
            newNumber = true;
        }

        // Calculation
        private void Calculate()
        {
            if (operation == "")
                return;

            if (!decimal.TryParse(txtDisplay.Text,
                out decimal secondNumber))
                return;

            decimal result = 0;

            try
            {
                switch (operation)
                {
                    case "+":
                        result = firstNumber + secondNumber;
                        break;

                    case "-":
                        result = firstNumber - secondNumber;
                        break;

                    case "*":
                        result = firstNumber * secondNumber;
                        break;

                    case "/":
                        if (secondNumber == 0)
                        {
                            txtDisplay.Text = "Error";
                            operation = "";
                            newNumber = true;
                            return;
                        }

                        result = firstNumber / secondNumber;
                        break;
                }

                txtDisplay.Text = result.ToString();
                operation = "";
                newNumber = true;
            }
            catch
            {
                txtDisplay.Text = "Error";
                operation = "";
                newNumber = true;
            }
        }

        // Clear
        private void Clear()
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            operation = "";
            newNumber = true;
        }

        // Delete last digit
        private void Delete()
        {
            if (newNumber)
                return;

            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text =
                    txtDisplay.Text.Substring(
                    0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
                newNumber = true;
            }
        }

        // Percentage
        private void Percentage()
        {
            if (decimal.TryParse(txtDisplay.Text,
                out decimal value))
            {
                txtDisplay.Text = (value / 100).ToString();
                newNumber = true;
            }
        }

        // Positive / Negative
        private void PlusMinus()
        {
            if (decimal.TryParse(txtDisplay.Text,
                out decimal value))
            {
                txtDisplay.Text = (-value).ToString();
            }
        }
    }
}
