using System.Windows.Forms;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Models;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class ResourcesForm : UserControl
{
    private readonly DataGridView _grid = new();

    public ResourcesForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        Panel actions = new()
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = AppColors.Background
        };

        Button addButton = AppTheme.Button("Agregar recurso", true);
        addButton.Width = 150;
        addButton.Left = 0;
        addButton.Top = 6;
        addButton.Click += (_, _) => AddResource();

        Button editButton = AppTheme.Button("Editar seleccionado");
        editButton.Width = 160;
        editButton.Left = 160;
        editButton.Top = 6;
        editButton.Click += (_, _) => EditSelected();

        Button deleteButton = AppTheme.Button("Eliminar");
        deleteButton.Width = 110;
        deleteButton.Left = 330;
        deleteButton.Top = 6;
        deleteButton.Click += (_, _) => DeleteSelected();

        Button refreshButton = AppTheme.Button("Refrescar");
        refreshButton.Width = 110;
        refreshButton.Left = 450;
        refreshButton.Top = 6;
        refreshButton.Click += (_, _) => LoadData();

        actions.Controls.Add(addButton);
        actions.Controls.Add(editButton);
        actions.Controls.Add(deleteButton);
        actions.Controls.Add(refreshButton);

        ConfigureGrid();

        Controls.Add(_grid);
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
        _grid.DataSource = ResourceService.List()
            .Select(x => new
            {
                x.Id,
                Nombre = x.Name,
                Tipo = x.ResourceType,
                Región = x.Region,
                Estado = x.Status,
                CostoMensual = MoneyHelper.Format(x.MonthlyCost),
                Responsable = x.Owner,
                Notas = x.Notes
            })
            .ToList();
    }

    private void AddResource()
    {
        CloudResource? result = ShowResourceModal(null);

        if (result == null)
        {
            return;
        }

        ResourceService.Add(result);
        LoadData();
    }

    private void EditSelected()
    {
        int? id = GetSelectedId();

        if (id == null)
        {
            UiHelper.Info("Seleccioná un recurso primero.");
            return;
        }

        CloudResource? current = ResourceService.GetById(id.Value);

        if (current == null)
        {
            UiHelper.Error("No se encontró el recurso seleccionado.");
            return;
        }

        CloudResource? updated = ShowResourceModal(current);

        if (updated == null)
        {
            return;
        }

        ResourceService.Update(updated);
        LoadData();
    }

    private CloudResource? ShowResourceModal(CloudResource? current)
    {
        bool isEdit = current != null;

        using Form modal = new()
        {
            Text = isEdit ? "Editar recurso Azure" : "Agregar recurso Azure",
            Width = 470,
            Height = 560,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = AppColors.Background,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        TextBox name = Input(modal, "Nombre", 22);
        TextBox type = Input(modal, "Tipo", 78);
        TextBox region = Input(modal, "Región", 134);
        TextBox status = Input(modal, "Estado", 190);
        TextBox cost = Input(modal, "Costo mensual", 246);
        TextBox owner = Input(modal, "Responsable", 302);
        TextBox notes = Input(modal, "Notas", 358);

        notes.Height = 64;
        notes.Multiline = true;
        notes.ScrollBars = ScrollBars.Vertical;

        if (current != null)
        {
            name.Text = current.Name;
            type.Text = current.ResourceType;
            region.Text = current.Region;
            status.Text = current.Status;
            cost.Text = current.MonthlyCost.ToString("0.00");
            owner.Text = current.Owner;
            notes.Text = current.Notes;
        }
        else
        {
            status.Text = "Activa";
            region.Text = "Brazil South";
        }

        CloudResource? result = null;

        Button save = AppTheme.Button(isEdit ? "Guardar cambios" : "Guardar recurso", true);
        save.Left = 250;
        save.Top = 468;
        save.Width = 160;
        save.Click += (_, _) =>
        {
            if (ValidationHelper.IsEmpty(name.Text))
            {
                UiHelper.Error("El nombre del recurso es obligatorio.");
                return;
            }

            if (ValidationHelper.IsEmpty(type.Text))
            {
                UiHelper.Error("El tipo de recurso es obligatorio.");
                return;
            }

            result = new CloudResource
            {
                Id = current?.Id ?? 0,
                Name = name.Text.Trim(),
                ResourceType = type.Text.Trim(),
                Region = region.Text.Trim(),
                Status = status.Text.Trim(),
                MonthlyCost = ValidationHelper.ToDecimal(cost.Text),
                Owner = owner.Text.Trim(),
                Notes = notes.Text.Trim()
            };

            modal.DialogResult = DialogResult.OK;
            modal.Close();
        };

        modal.Controls.Add(save);

        return modal.ShowDialog(this) == DialogResult.OK ? result : null;
    }

    private TextBox Input(Form form, string label, int top)
    {
        Label lbl = new()
        {
            Text = label,
            Left = 22,
            Top = top,
            Width = 400,
            Height = 20,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted
        };

        TextBox box = new()
        {
            Left = 22,
            Top = top + 22,
            Width = 400,
            Height = 28
        };

        form.Controls.Add(lbl);
        form.Controls.Add(box);

        return box;
    }

    private void DeleteSelected()
    {
        int? id = GetSelectedId();

        if (id == null)
        {
            UiHelper.Info("Seleccioná un recurso primero.");
            return;
        }

        if (!UiHelper.Confirm("¿Eliminar el recurso seleccionado?"))
        {
            return;
        }

        ResourceService.Delete(id.Value);
        LoadData();
    }

    private int? GetSelectedId()
    {
        if (_grid.CurrentRow == null)
        {
            return null;
        }

        object? value = _grid.CurrentRow.Cells["Id"].Value;

        if (value == null)
        {
            return null;
        }

        return Convert.ToInt32(value);
    }
}