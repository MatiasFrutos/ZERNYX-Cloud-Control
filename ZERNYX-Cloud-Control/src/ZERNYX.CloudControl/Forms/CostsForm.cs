using System.Windows.Forms;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Models;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class CostsForm : UserControl
{
    private readonly DataGridView _grid = new();
    private readonly Label _summary = new();

    public CostsForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        Panel actions = new()
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = AppColors.Background
        };

        Button addButton = AppTheme.Button("Agregar costo", true);
        addButton.Width = 140;
        addButton.Left = 0;
        addButton.Top = 6;
        addButton.Click += (_, _) => AddCost();

        Button deleteButton = AppTheme.Button("Eliminar seleccionado");
        deleteButton.Width = 175;
        deleteButton.Left = 150;
        deleteButton.Top = 6;
        deleteButton.Click += (_, _) => DeleteSelected();

        Button refreshButton = AppTheme.Button("Refrescar");
        refreshButton.Width = 110;
        refreshButton.Left = 335;
        refreshButton.Top = 6;
        refreshButton.Click += (_, _) => LoadData();

        actions.Controls.Add(addButton);
        actions.Controls.Add(deleteButton);
        actions.Controls.Add(refreshButton);

        _summary.Dock = DockStyle.Top;
        _summary.Height = 42;
        _summary.Font = AppFonts.BodyBold;
        _summary.ForeColor = AppColors.Text;

        ConfigureGrid();

        Controls.Add(_grid);
        Controls.Add(_summary);
        Controls.Add(actions);

        LoadData();
    }

    private void ConfigureGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = AppColors.Surface;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.RowHeadersVisible = false;
    }

    private void LoadData()
    {
        _summary.Text = $"Costo mensual estimado: {MoneyHelper.Format(CostService.TotalMonthlyCost())}";

        _grid.DataSource = CostService.List()
            .Select(x => new
            {
                x.Id,
                Mes = x.Month,
                Servicio = x.ServiceName,
                Categoría = x.Category,
                Monto = MoneyHelper.Format(x.Amount, x.Currency),
                Moneda = x.Currency,
                Notas = x.Notes
            })
            .ToList();
    }

    private void AddCost()
    {
        using Form modal = new()
        {
            Text = "Agregar costo cloud",
            Width = 450,
            Height = 470,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = AppColors.Background,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        TextBox month = Input(modal, "Mes", 22);
        TextBox service = Input(modal, "Servicio", 78);
        TextBox category = Input(modal, "Categoría", 134);
        TextBox amount = Input(modal, "Monto", 190);
        TextBox currency = Input(modal, "Moneda", 246);
        TextBox notes = Input(modal, "Notas", 302);

        month.Text = DateHelper.CurrentMonthKey();
        currency.Text = "USD";

        Button save = AppTheme.Button("Guardar costo", true);
        save.Left = 240;
        save.Top = 380;
        save.Width = 150;

        save.Click += (_, _) =>
        {
            if (ValidationHelper.IsEmpty(month.Text))
            {
                UiHelper.Error("El mes es obligatorio.");
                return;
            }

            if (ValidationHelper.IsEmpty(service.Text))
            {
                UiHelper.Error("El servicio es obligatorio.");
                return;
            }

            CostService.Add(new CostEntry
            {
                Month = month.Text.Trim(),
                ServiceName = service.Text.Trim(),
                Category = category.Text.Trim(),
                Amount = ValidationHelper.ToDecimal(amount.Text),
                Currency = currency.Text.Trim(),
                Notes = notes.Text.Trim()
            });

            modal.DialogResult = DialogResult.OK;
            modal.Close();
        };

        modal.Controls.Add(save);

        if (modal.ShowDialog(this) == DialogResult.OK)
        {
            LoadData();
        }
    }

    private TextBox Input(Form form, string label, int top)
    {
        Label lbl = new()
        {
            Text = label,
            Left = 22,
            Top = top,
            Width = 390,
            Height = 20,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted
        };

        TextBox box = new()
        {
            Left = 22,
            Top = top + 22,
            Width = 390,
            Height = 28
        };

        form.Controls.Add(lbl);
        form.Controls.Add(box);

        return box;
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow == null)
        {
            UiHelper.Info("Seleccioná un costo primero.");
            return;
        }

        int id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);

        if (!UiHelper.Confirm("¿Eliminar el costo seleccionado?"))
        {
            return;
        }

        CostService.Delete(id);
        LoadData();
    }
}