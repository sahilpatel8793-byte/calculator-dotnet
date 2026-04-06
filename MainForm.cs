using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ScientificCalculator
{
    public class MainForm : Form
    {
        private TextBox display;
        private string currentInput = "";
        private double Ans = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Scientific Calculator";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(460, 620);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            display = new TextBox();
            display.ReadOnly = true;
            display.TextAlign = HorizontalAlignment.Right;
            display.Font = new Font("Arial", 24, FontStyle.Bold);
            display.Location = new Point(20, 20);
            display.Size = new Size(400, 60);
            display.BackColor = Color.White;
            display.ForeColor = Color.Black;
            display.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(display);

            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Location = new Point(20, 100);
            panel.Size = new Size(410, 460);
            panel.BackColor = Color.White;
            panel.AutoScroll = true;
            this.Controls.Add(panel);

            string[] buttons = {
                "C","DEL","(",")","÷",
                "sin","cos","tan","log","×",
                "sqrt","ln","π","e","-",
                "7","8","9","!","+",
                "4","5","6","^","%",
                "1","2","3",".","Ans",
                "0"
            };

            foreach (string text in buttons)
            {
                Button btn = new Button();
                btn.Text = text;
                btn.Width = 72;
                btn.Height = 48;
                btn.Margin = new Padding(5);
                btn.Font = new Font("Arial", 12, FontStyle.Bold);
                btn.BackColor = Color.LightYellow;
                btn.ForeColor = Color.Black;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Click += Button_Click;
                panel.Controls.Add(btn);
            }

            Button equals = new Button();
            equals.Text = "=";
            equals.Width = 380;
            equals.Height = 52;
            equals.Margin = new Padding(5);
            equals.Font = new Font("Arial", 14, FontStyle.Bold);
            equals.BackColor = Color.Gold;
            equals.ForeColor = Color.Black;
            equals.FlatStyle = FlatStyle.Flat;
            equals.Click += Equals_Click;
            panel.Controls.Add(equals);

            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            switch (btn.Text)
            {
                case "C":
                    currentInput = "";
                    display.Text = "";
                    break;

                case "DEL":
                    if (currentInput.Length > 0)
                        currentInput = currentInput.Substring(0, currentInput.Length - 1);
                    display.Text = currentInput;
                    break;

                case "÷":
                    currentInput += "/";
                    display.Text = currentInput;
                    break;

                case "×":
                    currentInput += "*";
                    display.Text = currentInput;
                    break;

                case "π":
                    currentInput += "pi";
                    display.Text = currentInput;
                    break;

                case "Ans":
                    currentInput += Ans.ToString(CultureInfo.InvariantCulture);
                    display.Text = currentInput;
                    break;

                case "sin":
                    currentInput += "sin(";
                    display.Text = currentInput;
                    break;

                case "cos":
                    currentInput += "cos(";
                    display.Text = currentInput;
                    break;

                case "tan":
                    currentInput += "tan(";
                    display.Text = currentInput;
                    break;

                case "log":
                    currentInput += "log(";
                    display.Text = currentInput;
                    break;

                case "ln":
                    currentInput += "ln(";
                    display.Text = currentInput;
                    break;

                case "sqrt":
                    currentInput += "sqrt(";
                    display.Text = currentInput;
                    break;

                case "!":
                    currentInput += "!";
                    display.Text = currentInput;
                    break;

                case "^":
                    currentInput += "^";
                    display.Text = currentInput;
                    break;

                default:
                    currentInput += btn.Text;
                    display.Text = currentInput;
                    break;
            }
        }

        private void Equals_Click(object sender, EventArgs e)
        {
            try
            {
                string expr = currentInput.Replace("Ans", Ans.ToString(CultureInfo.InvariantCulture));
                expr = expr.Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture));
                expr = expr.Replace("e", Math.E.ToString(CultureInfo.InvariantCulture));
                expr = expr.Replace("×", "*").Replace("÷", "/");
                expr = ReplaceFunctions(expr);
                expr = ReplaceFactorial(expr);
                expr = expr.Replace("^", "**");

                double result = EvaluateExpression(expr);
                Ans = result;
                currentInput = result.ToString(CultureInfo.InvariantCulture);
                display.Text = currentInput;
            }
            catch
            {
                display.Text = "Error";
                currentInput = "";
            }
        }

        private string ReplaceFunctions(string expr)
        {
            expr = expr.Replace("sin(", "Math.Sin(Math.PI/180*");
            expr = expr.Replace("cos(", "Math.Cos(Math.PI/180*");
            expr = expr.Replace("tan(", "Math.Tan(Math.PI/180*");
            expr = expr.Replace("log(", "Math.Log10(");
            expr = expr.Replace("ln(", "Math.Log(");
            expr = expr.Replace("sqrt(", "Math.Sqrt(");
            return expr;
        }

        private string ReplaceFactorial(string expr)
        {
            while (expr.Contains("!"))
            {
                int index = expr.IndexOf('!');
                int start = index - 1;

                while (start >= 0 && (char.IsDigit(expr[start]) || expr[start] == '.'))
                    start--;

                start++;

                string numberStr = expr.Substring(start, index - start);
                int number = (int)Math.Floor(double.Parse(numberStr, CultureInfo.InvariantCulture));
                long fact = 1;
                for (int i = 2; i <= number; i++)
                    fact *= i;

                expr = expr.Substring(0, start) + fact.ToString() + expr.Substring(index + 1);
            }
            return expr;
        }

        private double EvaluateExpression(string expression)
        {
            DataTable dt = new DataTable();
            var value = dt.Compute(expression, "");
            return Convert.ToDouble(value);
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Equals_Click(sender, e);
            else if (e.KeyCode == Keys.Back)
                Button_Click(new Button { Text = "DEL" }, e);
            else if (e.KeyCode == Keys.Escape)
                Button_Click(new Button { Text = "C" }, e);
        }
    }
}
