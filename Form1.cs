namespace SimpleCalculator;

public partial class Form1 : Form
{
    // Create the two input boxes
    private readonly TextBox txtA = new()
    {
        Left = 20,
        Top = 20,
        Width = 140,
        Font = new Font("Segoe UI", 10F)
    };

    private readonly TextBox txtB = new()
    {
        Left = 180,
        Top = 20,
        Width = 140,
        Font = new Font("Segoe UI", 10F)
    };

    // Create the result label
    private readonly Label lblResult = new()
    {
        Left = 20,
        Top = 130,
        AutoSize = true,
        Font = new Font("Segoe UI", 10F),
        Text = "Result:"
    };

    // Configure the calculator form
    public Form1()
    {
        InitializeComponent();

        Text = "SimpleCalculator";
        ClientSize = new Size(420, 220);
        Font = new Font("Segoe UI", 10F);

        Controls.AddRange(new Control[]
        {
            txtA,
            txtB,
            lblResult
        });

        AddButton("+", 20, (a, b) => a + b);
        AddButton("-", 90, (a, b) => a - b);
        AddButton("×", 160, (a, b) => a * b);

        AddButton("÷", 230, (a, b) =>
            b == 0 ? throw new DivideByZeroException() : a / b);

        string path = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Help.txt");
        if (System.IO.File.Exists(path))
            MessageBox.Show(System.IO.File.ReadAllText(path));
        else
            MessageBox.Show("Help.txt is missing.");

    }

    // Create a calculator button
    private void AddButton(
        string text,
        int left,
        Func<double, double, double> operation)
    {
        var button = new Button
        {
            Text = text,
            Left = left,
            Top = 65,
            Width = 60,
            Height = 40,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        button.Click += (_, _) => Calculate(operation);
        Controls.Add(button);
    }

    // Validate input and perform the calculation
    private void Calculate(
        Func<double, double, double> operation)
    {
        if (!double.TryParse(txtA.Text, out double a) ||
            !double.TryParse(txtB.Text, out double b))
        {
            lblResult.Text = "Please enter two valid numbers.";
            return;
        }

        lblResult.Text = "Result: " + operation(a, b);
    }
}