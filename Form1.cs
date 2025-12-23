using System;
using System.Windows.Forms;

public class Form1 : Form
{
    private TextBox txtOwner;
    private TextBox txtAmount;
    private TextBox txtMonths;
    private ComboBox cmbType;
    private ListBox listBoxDeposits;
    private Label lblResult;
    private Button btnAdd;
    private Button btnRemove;
    private Button btnTotalProfit;

    private DepositContainer container = new DepositContainer();

    public Form1()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        Text = "Банківські вклади";
        Width = 1100;
        Height = 400;

        txtOwner = new TextBox { Left = 20, Top = 20, Width = 150 };
        txtAmount = new TextBox { Left = 20, Top = 50, Width = 150 };
        txtMonths = new TextBox { Left = 20, Top = 80, Width = 150 };

        cmbType = new ComboBox { Left = 20, Top = 110, Width = 150 };
        cmbType.Items.Add("Фіксований");
        cmbType.Items.Add("Накопичувальний");
        cmbType.SelectedIndex = 0;

        btnAdd = new Button { Left = 20, Top = 150, Width = 150, Height = 50, Text = "Додати" };
        btnRemove = new Button { Left = 20, Top = 200, Width = 150, Height = 50, Text = "Видалити" };
        btnTotalProfit = new Button { Left = 20, Top = 250, Width = 150, Height = 50, Text = "Загальний дохід" };

        listBoxDeposits = new ListBox { Left = 200, Top = 20, Width = 800, Height = 250 };

        lblResult = new Label { Left = 200, Top = 290, Width = 360, Height = 30 };

        btnAdd.Click += BtnAdd_Click;
        btnRemove.Click += BtnRemove_Click;
        btnTotalProfit.Click += BtnTotalProfit_Click;

        Controls.Add(txtOwner);
        Controls.Add(txtAmount);
        Controls.Add(txtMonths);
        Controls.Add(cmbType);
        Controls.Add(btnAdd);
        Controls.Add(btnRemove);
        Controls.Add(btnTotalProfit);
        Controls.Add(listBoxDeposits);
        Controls.Add(lblResult);
    }

    private void BtnAdd_Click(object sender, EventArgs e)
    {
        string owner = txtOwner.Text;
        decimal amount = decimal.Parse(txtAmount.Text);
        int months = int.Parse(txtMonths.Text);

        BankDeposit deposit =
            cmbType.SelectedIndex == 0
                ? new FixedDeposit(owner, amount, months)
                : new SavingsDeposit(owner, amount, months);

        container.Add(deposit);
        UpdateList();
    }

    private void BtnRemove_Click(object sender, EventArgs e)
    {
        container.Remove(listBoxDeposits.SelectedIndex);
        UpdateList();
    }

    private void BtnTotalProfit_Click(object sender, EventArgs e)
    {
        lblResult.Text = "Загальний дохід: " + container.TotalProfit();
    }

    private void UpdateList()
    {
        listBoxDeposits.Items.Clear();
        foreach (var d in container.GetAll())
            listBoxDeposits.Items.Add(d);
    }
}
