using ArcGIS.Core.Data;
using ArcGIS.Desktop.Editing;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using PACRIGIS.UI.Ribbon;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ArcGIS.Core.Data.Parcels;

namespace PACRIGIS.UI.Formularios
{

    public partial class ProyectoWindow : ArcGIS.Desktop.Framework.Controls.ProWindow
    {
        //private readonly string gdbPath = @"C:\proyectos\gdb\pacrigis.gdb";
        //private readonly string tablaProyecto = "proyecto";
        private bool proyectoCargado = false;
        
        public ProyectoWindow()
        {
            InitializeComponent();
            btnGuardar.IsEnabled = false; // Deshabilitado por defecto
            txtCUI.TextChanged += TxtCUI_TextChanged;

        }

        // Agregar el método manejador del evento TextChanged
        private void TxtCUI_TextChanged(object sender, TextChangedEventArgs e)
        {
            proyectoCargado = false; // Resetear el estado cuando cambie el CUI
            btnGuardar.Content = "Guardar";
            this.Title = "Nuevo Proyecto";
            btnGuardar.IsEnabled = false; // Deshabilitar hasta que se busque
        }
    // === Buscar proyecto por CUI ===
    private async void Buscar_Click(object sender, RoutedEventArgs e)
        {

            string cui = txtCUI.Text?.Trim();
            if (!ValidarCUI(cui)) return;

            // Variables para los datos
            string nombre_corto = null, nombre_proyecto = null, departamento = null, provincia = null, distrito = null, resolucion_gerencial = null, estado_proyecto = null, administrador_contratos = null, observaciones = null;
            DateTime? fecha_aprobacion = null;
            double? costo_inversion_total = null, costo_pacri_pac = null;
            bool proyectoEncontrado = false;

            await QueuedTask.Run(() =>
            {
                using var gdb = new Geodatabase(new FileGeodatabaseConnectionPath(new Uri(@"C:\proyectos\gdb\pacrigis.gdb")));
                using var tabla = gdb.OpenDataset<Table>("proyecto");
                var qf = new QueryFilter { WhereClause = $"cui = '{cui}'" };
                using var cursor = tabla.Search(qf, false);
                if (cursor.MoveNext())
                {
                    proyectoEncontrado = true;
                    using var row = cursor.Current;
                    nombre_corto = row["nombre_corto"]?.ToString();
                    nombre_proyecto = row["nombre_proyecto"]?.ToString();
                    departamento = row["departamento"]?.ToString();
                    provincia = row["provincia"]?.ToString();
                    distrito = row["distrito"]?.ToString();
                    resolucion_gerencial = row["resolucion_gerencial"]?.ToString();
                    fecha_aprobacion = row["fecha_aprobacion"] as DateTime?;
                    costo_inversion_total = row["costo_inversion_total"] as double?;
                    costo_pacri_pac = row["costo_pacri_pac"] as double?;
                    estado_proyecto = row["estado_proyecto"]?.ToString();
                    administrador_contratos = row["administrador_contratos"]?.ToString();
                    observaciones = row["observaciones"]?.ToString();
                }
            });

            // Aquí ya estás en el hilo de la UI
            if (proyectoEncontrado)
            {
                proyectoCargado = true;
                MostrarProyectoEnFormulario(nombre_corto, nombre_proyecto, departamento, provincia, distrito, resolucion_gerencial, fecha_aprobacion, costo_inversion_total, costo_pacri_pac, estado_proyecto, administrador_contratos, observaciones);
            }
            else
            {
                proyectoCargado = false;
                LimpiarFormulario();
                this.Title = "Nuevo Proyecto";
                btnGuardar.Content = "Guardar";
                btnGuardar.IsEnabled = true;
                txtCUI.IsReadOnly = false;
                MessageBox.Show($"No existe un proyecto con el CUI {cui}. Puede registrarlo como nuevo.");
            }
        }

        // Muestra los datos de un proyecto en el formulario
        private void MostrarProyectoEnFormulario(
            string nombre_corto,
            string nombre_proyecto,
            string departamento,
            string provincia,
            string distrito,
            string resolucion_gerencial,
            DateTime? fecha_aprobacion,
            double? costo_inversion_total,
            double? costo_pacri_pac,
            string estado_proyecto,
            string administrador_contratos,
            string observaciones)
        {
            this.Title = "Editar Proyecto";
            txtNombreCorto.Text = nombre_corto;
            txtNombreProyecto.Text = nombre_proyecto;
            txtDepartamento.Text = departamento;
            txtProvincia.Text = provincia;
            txtDistrito.Text = distrito;
            txtResolucion.Text = resolucion_gerencial;
            dpFechaAprobacion.SelectedDate = fecha_aprobacion;
            txtCostoTotal.Text = costo_inversion_total?.ToString();
            txtCostoPAC.Text = costo_pacri_pac?.ToString();
            cmbEstadoProyecto.SelectedItem = cmbEstadoProyecto.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == estado_proyecto);
            txtAdministrador.Text = administrador_contratos;
            txtObservaciones.Text = observaciones;
            btnGuardar.Content = "Actualizar";
            btnGuardar.IsEnabled = true;
        }

        // Método seguro para crear RowBuffer
        private RowBuffer CrearRowBufferConCampos(
            Table tabla,
            string cui,
            string nombre_corto,
            string nombre_proyecto,
            string departamento,
            string provincia,
            string distrito,
            string resolucion_gerencial,
            DateTime? fecha_aprobacion,
            double costo_inversion_total,
            double costo_pacri_pac,
            string estado_proyecto,
            string administrador_contratos,
            string observaciones)
        {
            var rb = tabla.CreateRowBuffer();
            rb["cui"] = cui;
            rb["nombre_corto"] = nombre_corto;
            rb["nombre_proyecto"] = nombre_proyecto;
            rb["departamento"] = departamento;
            rb["provincia"] = provincia;
            rb["distrito"] = distrito;
            rb["resolucion_gerencial"] = resolucion_gerencial;
            rb["fecha_aprobacion"] = fecha_aprobacion;
            rb["costo_inversion_total"] = costo_inversion_total;
            rb["costo_pacri_pac"] = costo_pacri_pac;
            rb["estado_proyecto"] = estado_proyecto;
            rb["administrador_contratos"] = administrador_contratos;
            rb["observaciones"] = observaciones;
            return rb;
        }

        // Guardar o actualizar optimizado y seguro
        private async void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (!btnGuardar.IsEnabled)
            {
                MessageBox.Show("Debe buscar un proyecto antes de guardar o actualizar.");
                return;
            }

            // Captura los valores de la UI en variables locales
            string cui = txtCUI.Text?.Trim();
            string nombre_corto = txtNombreCorto.Text?.Trim();
            string nombre_proyecto = txtNombreProyecto.Text?.Trim();
            string departamento = txtDepartamento.Text?.Trim();
            string provincia = txtProvincia.Text?.Trim();
            string distrito = txtDistrito.Text?.Trim();
            string resolucion_gerencial = txtResolucion.Text?.Trim();
            DateTime? fecha_aprobacion = dpFechaAprobacion.SelectedDate;
            string costoTotal = txtCostoTotal.Text;
            string costoPAC = txtCostoPAC.Text;
            string estado_proyecto = (cmbEstadoProyecto.SelectedItem as ComboBoxItem)?.Content.ToString();
            string administrador_contratos = txtAdministrador.Text?.Trim();
            string observaciones = txtObservaciones.Text?.Trim();

            if (!ValidarCUI(cui)) return;
            if (!ValidarCamposProyecto(nombre_proyecto, costoTotal, costoPAC)) return;

            double.TryParse(costoTotal, out double costo_inversion_total);
            double.TryParse(costoPAC, out double costo_pacri_pac);

            bool existeRegistro = false;

            try
            {
                await QueuedTask.Run(() =>
                {
                    using var gdb = new Geodatabase(new FileGeodatabaseConnectionPath(new Uri(@"C:\proyectos\gdb\pacrigis.gdb")));
                    using var tabla = gdb.OpenDataset<Table>("proyecto");
                    var qf = new QueryFilter { WhereClause = $"cui = '{cui.Replace("'", "''")}'" };
                    using var cursor = tabla.Search(qf, false);
                    if (cursor.MoveNext() && !proyectoCargado)
                        throw new InvalidOperationException("El CUI ya existe. Debe presionar el botón Buscar antes de actualizar un proyecto existente.");

                    var op = new EditOperation { Name = "Guardar o actualizar Proyecto" };
                    op.Callback((context) =>
                    {
                        var qf2 = new QueryFilter { WhereClause = $"cui = '{cui}'" };
                        using var cursor2 = tabla.Search(qf2, false);
                        var rb = CrearRowBufferConCampos(
                            tabla, cui, nombre_corto, nombre_proyecto, departamento, provincia, distrito,
                            resolucion_gerencial, fecha_aprobacion, costo_inversion_total, costo_pacri_pac,
                            estado_proyecto, administrador_contratos, observaciones);

                        // Solo asigna campos editables y que no sean clave primaria ni autoincrementables
                        var editableFields = tabla.GetDefinition().GetFields()
                            .Where(f => f.IsEditable && f.FieldType != FieldType.OID && f.FieldType != FieldType.GlobalID)
                            .Select(f => f.Name)
                            .ToHashSet();

                        if (cursor2.MoveNext()) // Actualizar
                        {
                            existeRegistro = true;
                            using var row = cursor2.Current;
                            foreach (var field in editableFields)
                            {
                                if (rb.FindField(field) != -1)
                                    row[field] = rb[field];
                            }
                            row.Store();
                            context.Invalidate(row);
                        }
                        else // Insertar
                        {
                            using var newRow = tabla.CreateRow(rb);
                            context.Invalidate(newRow);
                        }
                    }, tabla);

                    if (!op.Execute())
                        throw new Exception(op.ErrorMessage);
                });

                MessageBox.Show(existeRegistro ? "Proyecto actualizado correctamente." : "Proyecto guardado correctamente.");
                LimpiarFormulario();
                txtCUI.Text = string.Empty;
                this.Title = "Nuevo Proyecto";
                btnGuardar.Content = "Guardar";
                txtCUI.IsReadOnly = false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
        private void LimpiarFormulario()
        {
            txtNombreCorto.Text = string.Empty;
            txtNombreProyecto.Text = string.Empty;
            txtDepartamento.Text = string.Empty;
            txtProvincia.Text = string.Empty;
            txtDistrito.Text = string.Empty;
            txtResolucion.Text = string.Empty;
            dpFechaAprobacion.SelectedDate = null;
            txtCostoTotal.Text = string.Empty;
            txtCostoPAC.Text = string.Empty;
            cmbEstadoProyecto.SelectedIndex = -1;
            txtAdministrador.Text = string.Empty;
            txtObservaciones.Text = string.Empty;
        }
        private bool ValidarCUI(string cui)
        {
            if (string.IsNullOrEmpty(cui))
            {
                MessageBox.Show("El campo CUI es obligatorio.");
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(cui, @"^[A-Za-z0-9\-]+$"))
            {
                MessageBox.Show("El CUI solo puede contener letras, números y guiones.");
                return false;
            }
            if (cui.Length > 20)
            {
                MessageBox.Show("El CUI no puede superar los 20 caracteres.");
                return false;
            }
            return true;
        }

        private bool ValidarCamposProyecto(string nombreProyecto, string costoTotal, string costoPAC)
        {
            if (string.IsNullOrEmpty(nombreProyecto))
            {
                MessageBox.Show("El campo Nombre del Proyecto es obligatorio.");
                return false;
            }
            if (!double.TryParse(costoTotal, out double costoTotalVal) || costoTotalVal < 0)
            {
                MessageBox.Show("El campo Costo inversión total debe ser un número válido y no negativo.");
                return false;
            }
            if (!double.TryParse(costoPAC, out double costoPACVal) || costoPACVal < 0)
            {
                MessageBox.Show("El campo Costo PACRI PAC debe ser un número válido y no negativo.");
                return false;
            }
            return true;
        }
        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
