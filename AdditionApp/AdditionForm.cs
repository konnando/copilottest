using System.Globalization;

namespace AdditionApp;

public sealed class AdditionForm : Form
{
    private readonly TextBox _firstNumberTextBox = new();
    private readonly TextBox _secondNumberTextBox = new();
    private readonly Label _resultLabel = new();
    private readonly Label _errorLabel = new();

    public AdditionForm()
    {
        Text = "足し算アプリ";
        ClientSize = new Size(420, 270);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AcceptButton = CreateCalculateButton();

        AddInputRow("1つ目の数値:", _firstNumberTextBox, 24);
        AddInputRow("2つ目の数値:", _secondNumberTextBox, 72);

        var resultCaption = new Label
        {
            AutoSize = true,
            Location = new Point(24, 178),
            Text = "結果:"
        };
        Controls.Add(resultCaption);

        _resultLabel.AutoSize = true;
        _resultLabel.Location = new Point(140, 178);
        _resultLabel.Font = new Font(Font, FontStyle.Bold);
        Controls.Add(_resultLabel);

        _errorLabel.AutoSize = false;
        _errorLabel.ForeColor = Color.Firebrick;
        _errorLabel.Location = new Point(24, 212);
        _errorLabel.Size = new Size(372, 42);
        Controls.Add(_errorLabel);
    }

    private Button CreateCalculateButton()
    {
        var button = new Button
        {
            Location = new Point(140, 120),
            Size = new Size(240, 36),
            Text = "足し算する",
            TabIndex = 2,
            UseVisualStyleBackColor = true
        };
        button.Click += CalculateSum;
        Controls.Add(button);
        return button;
    }

    private void AddInputRow(string labelText, TextBox textBox, int top)
    {
        var label = new Label
        {
            AutoSize = true,
            Location = new Point(24, top + 4),
            Text = labelText
        };
        textBox.Location = new Point(140, top);
        textBox.Size = new Size(240, 23);
        textBox.TabIndex = top == 24 ? 0 : 1;
        Controls.Add(label);
        Controls.Add(textBox);
    }

    private void CalculateSum(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;
        _resultLabel.Text = string.Empty;

        if (!TryParseInput(_firstNumberTextBox, "1つ目", out var firstNumber))
        {
            return;
        }

        if (!TryParseInput(_secondNumberTextBox, "2つ目", out var secondNumber))
        {
            return;
        }

        try
        {
            _resultLabel.Text = (firstNumber + secondNumber).ToString(CultureInfo.CurrentCulture);
        }
        catch (OverflowException)
        {
            _errorLabel.Text = "計算結果が大きすぎるため、表示できません。";
        }
    }

    private bool TryParseInput(TextBox textBox, string inputName, out decimal number)
    {
        if (decimal.TryParse(
                textBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out number))
        {
            return true;
        }

        _errorLabel.Text = string.IsNullOrWhiteSpace(textBox.Text)
            ? $"{inputName}の数値を入力してください。"
            : $"{inputName}の入力が数値ではありません。数字を入力してください。";
        textBox.Focus();
        textBox.SelectAll();
        return false;
    }
}
