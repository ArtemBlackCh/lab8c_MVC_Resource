namespace MVC_Resource;

public partial class ViewResource : Form
{
    private readonly ControllerResource controller = new ControllerResource();

    public ViewResource()
    {
        InitializeComponent();
    }

    private void btnCalculate_Click(object sender, EventArgs e)
    {
        try
        {
            double coefficient = controller.Calculate(txtBenefits.Text, txtCost.Text);
            lblResult.Text = $"Коефіцієнт ефективності: {coefficient:F2}";
        }
        catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
        {
            lblResult.Text = string.Empty;
            MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
