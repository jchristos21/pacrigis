using ArcGIS.Core.Data;
using ArcGIS.Desktop.Editing;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using PACRIGIS.Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PACRIGIS.UI.Formularios
{
    public partial class IdentificacionWindow : ArcGIS.Desktop.Framework.Controls.ProWindow
    {
        private bool predioCargado = false;
        private long currentIdPredio = 0;

        public IdentificacionWindow()
        {
            InitializeComponent();
            btnGuardar.IsEnabled = false; // Deshabilitado por defecto
            txtCodAfectado.TextChanged += TxtCodAfectado_TextChanged;

            // Cargar dominios al abrir ventana
            this.Loaded += IdentificacionWindow_Loaded;
        }

        private void IdentificacionWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Cargar listas predefinidas
            cmbCondicionJuridica.ItemsSource = ListasPACRIGIS.CondicionJuridica;
            cmbNaturalezaTitular.ItemsSource = ListasPACRIGIS.NaturalezaTitular;
            cmbTipoPredio.ItemsSource = ListasPACRIGIS.TipoPredio;
            cmbLadoCarretera.ItemsSource = ListasPACRIGIS.LadoCarretera;
            cmbSituacionPredial.ItemsSource = ListasPACRIGIS.SituacionPredio;
            cmbEstadoPredio.ItemsSource = ListasPACRIGIS.EstadoPredio;
            cmbDocPropiedad.ItemsSource = ListasPACRIGIS.DocumentoPropiedad;
            cmbTipoAdquisicion.ItemsSource = ListasPACRIGIS.TipoAdquisicion;
        }

        private void TxtCodAfectado_TextChanged(object sender, TextChangedEventArgs e)
        {
            predioCargado = false;
            currentIdPredio = 0;
            btnGuardar.Content = "Guardar";
            this.Title = "Nuevo Predio - Identificación";
            btnGuardar.IsEnabled = false;
        }

        // === Buscar predio por cod_afectado ===
        private async void Buscar_Click(object sender, RoutedEventArgs e)
        {
            string codAfectado = txtCodAfectado.Text?.Trim();
            if (string.IsNullOrEmpty(codAfectado))
            {
                MessageBox.Show("El campo Código Afectado es obligatorio.");
                return;
            }

            if (codAfectado.Length > 50)
            {
                MessageBox.Show("El código afectado excede la longitud máxima permitida (50 caracteres).");
                return;
            }

            bool identificacionEncontrada = false;

            try
            {
                await QueuedTask.Run(() =>
                {
                    using var gdb = new Geodatabase(new FileGeodatabaseConnectionPath(new Uri(@"C:\proyectos\gdb\pacrigis.gdb")));

                    // Buscar feature en predio por cod_afectado (FeatureClass)
                    using var featureClassPredio = gdb.OpenDataset<FeatureClass>("predio");
                    var qfPredio = new QueryFilter { WhereClause = $"cod_afectado = '{codAfectado.Replace("'", "''")}'" };
                    using var cursorPredio = featureClassPredio.Search(qfPredio, false);

                    if (cursorPredio.MoveNext())
                    {
                        using var rowPredio = cursorPredio.Current;
                        // id_predio es Long en la gdb
                        currentIdPredio = Convert.ToInt64(rowPredio["id_predio"]);
                    }
                    else
                    {
                        // No crear feature vacío; pedir al usuario crear predio primero
                        currentIdPredio = 0;
                        return;
                    }

                    // Buscar en predio_identificacion por id_predio (Long)
                    using var tablaIdentificacion = gdb.OpenDataset<Table>("predio_identificacion");
                    var qfIdentificacion = new QueryFilter { WhereClause = $"id_predio = {currentIdPredio}" };
                    using var cursorIdentificacion = tablaIdentificacion.Search(qfIdentificacion, false);

                    if (cursorIdentificacion.MoveNext())
                    {
                        identificacionEncontrada = true;
                        using var rowIdentificacion = cursorIdentificacion.Current;

                        // Extrae los datos aquí
                        var datos = new
                        {
                            nomb_razon_social = rowIdentificacion["nomb_razon_social"]?.ToString(),
                            condi_juridica = rowIdentificacion["condi_juridica"]?.ToString(),
                            naturaleza_titular = rowIdentificacion["naturaleza_titular"]?.ToString(),
                            progre_inicial = rowIdentificacion["progre_inicial"]?.ToString(),
                            progre_final = rowIdentificacion["progre_final"]?.ToString(),
                            tipo_predio = rowIdentificacion["tipo_predio"]?.ToString(),
                            unidad_catastral = rowIdentificacion["unidad_catastral"]?.ToString(),
                            sector_proyecto = rowIdentificacion["sector_proyecto"]?.ToString(),
                            depart = rowIdentificacion["depart"]?.ToString(),
                            prov = rowIdentificacion["prov"]?.ToString(),
                            dist = rowIdentificacion["dist"]?.ToString(),
                            lado_carretera = rowIdentificacion["lado_carretera"]?.ToString(),
                            situacion_predio = rowIdentificacion["situacion_predio"]?.ToString(),
                            estado_predio = rowIdentificacion["estado_predio"]?.ToString(),
                            doc_propiedad = rowIdentificacion["doc_propiedad"]?.ToString(),
                            area_matriz = rowIdentificacion["area_matriz"]?.ToString(),
                            area_afectada = rowIdentificacion["area_afectada"]?.ToString(),
                            long_afectacion = rowIdentificacion["long_afectacion"]?.ToString(),
                            partida_registral = rowIdentificacion["partida_registral"]?.ToString(),
                            tipo_adqui = rowIdentificacion["tipo_adqui"]?.ToString(),
                            fecha_insp_campo = rowIdentificacion["fecha_insp_campo"] as DateTime?
                        };

                        // Ahora llama a Dispatcher.Invoke y pasa los datos
                        Dispatcher.Invoke(() =>
                        {
                            MostrarPredioEnFormulario(datos);
                        });
                    }
                    else
                    {
                        // No existe registro de identificación, habilitar para nuevo registro
                        predioCargado = false;
                    }
                });

                if (currentIdPredio == 0)
                {
                    MessageBox.Show($"No existe un predio con el código afectado {codAfectado}. Cree primero el predio en la geodatabase.");
                    btnGuardar.IsEnabled = false;
                    return;
                }

                if (!identificacionEncontrada)
                {
                    predioCargado = false;
                    LimpiarFormulario();
                    this.Title = "Nuevo Predio - Identificación";
                    btnGuardar.Content = "Guardar";
                    btnGuardar.IsEnabled = true;
                    txtCodAfectado.IsReadOnly = true; // bloquear para que no cambie mientras se registra
                    MessageBox.Show($"No existe identificación para el predio {codAfectado}. Complete el formulario para crearla.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar el predio: {ex.Message}\n{ex.StackTrace}");
            }
        }

        // === Mostrar datos en formulario ===
        private void MostrarPredioEnFormulario(Row row)
        {
            Dispatcher.Invoke(() =>
            {
                this.Title = "Editar Predio - Identificación";

                txtNombreRazon.Text = row["nomb_razon_social"]?.ToString();
                cmbCondicionJuridica.SelectedItem = row["condi_juridica"]?.ToString();
                cmbNaturalezaTitular.SelectedItem = row["naturaleza_titular"]?.ToString();
                txtProgreInicial.Text = row["progre_inicial"]?.ToString();
                txtProgreFinal.Text = row["progre_final"]?.ToString();
                cmbTipoPredio.SelectedItem = row["tipo_predio"]?.ToString();
                txtUnidadCatastral.Text = row["unidad_catastral"]?.ToString();
                txtSectorProyecto.Text = row["sector_proyecto"]?.ToString();
                txtDepartamento.Text = row["depart"]?.ToString();
                txtProvincia.Text = row["prov"]?.ToString();
                txtDistrito.Text = row["dist"]?.ToString();
                cmbLadoCarretera.SelectedItem = row["lado_carretera"]?.ToString();
                cmbSituacionPredial.SelectedItem = row["situacion_predio"]?.ToString();
                cmbEstadoPredio.SelectedItem = row["estado_predio"]?.ToString();
                cmbDocPropiedad.SelectedItem = row["doc_propiedad"]?.ToString();
                txtAreaMatriz.Text = row["area_matriz"]?.ToString();
                txtAreaAfectada.Text = row["area_afectada"]?.ToString();
                txtLongAfectacion.Text = row["long_afectacion"]?.ToString();
                txtPartidaRegistral.Text = row["partida_registral"]?.ToString();
                cmbTipoAdquisicion.SelectedItem = row["tipo_adqui"]?.ToString();
                dpFechaInspeccion.SelectedDate = row["fecha_insp_campo"] as DateTime?;

                btnGuardar.Content = "Actualizar";
                btnGuardar.IsEnabled = true;
                predioCargado = true;
                txtCodAfectado.IsReadOnly = true;
            });
        }

        private void MostrarPredioEnFormulario(dynamic datos)
        {
            Dispatcher.Invoke(() =>
            {
                this.Title = "Editar Predio - Identificación";

                txtNombreRazon.Text = datos.nomb_razon_social;
                cmbCondicionJuridica.SelectedItem = datos.condi_juridica;
                cmbNaturalezaTitular.SelectedItem = datos.naturaleza_titular;
                txtProgreInicial.Text = datos.progre_inicial;
                txtProgreFinal.Text = datos.progre_final;
                cmbTipoPredio.SelectedItem = datos.tipo_predio;
                txtUnidadCatastral.Text = datos.unidad_catastral;
                txtSectorProyecto.Text = datos.sector_proyecto;
                txtDepartamento.Text = datos.depart;
                txtProvincia.Text = datos.prov;
                txtDistrito.Text = datos.dist;
                cmbLadoCarretera.SelectedItem = datos.lado_carretera;
                cmbSituacionPredial.SelectedItem = datos.situacion_predio;
                cmbEstadoPredio.SelectedItem = datos.estado_predio;
                cmbDocPropiedad.SelectedItem = datos.doc_propiedad;
                txtAreaMatriz.Text = datos.area_matriz;
                txtAreaAfectada.Text = datos.area_afectada;
                txtLongAfectacion.Text = datos.long_afectacion;
                txtPartidaRegistral.Text = datos.partida_registral;
                cmbTipoAdquisicion.SelectedItem = datos.tipo_adqui;
                dpFechaInspeccion.SelectedDate = datos.fecha_insp_campo;

                btnGuardar.Content = "Actualizar";
                btnGuardar.IsEnabled = true;
                predioCargado = true;
                txtCodAfectado.IsReadOnly = true;
            });
        }

        // === Crear RowBuffer seguro revisando campos existentes ===
        private RowBuffer CrearRowBufferConCampos(Table tabla,
            string cod_afectado,
            string nomb_razon_social,
            string condi_juridica,
            string naturaleza_titular,
            string progre_inicial,
            string progre_final,
            string tipo_predio,
            string unidad_catastral,
            string sector_proyecto,
            string depart,
            string prov,
            string dist,
            string lado_carretera,
            string situacion_predio,
            string estado_predio,
            string doc_propiedad,
            double? area_matriz,
            double? area_afectada,
            double? long_afectacion,
            string partida_registral,
            string tipo_adqui,
            DateTime? fecha_insp_campo)
        {
            var rb = tabla.CreateRowBuffer();

            // Asignar solo si el campo existe en la tabla (previene error Value does not fall within the expected range)
            if (rb.FindField("cod_afectado") != -1) rb["cod_afectado"] = cod_afectado;
            if (rb.FindField("nomb_razon_social") != -1) rb["nomb_razon_social"] = nomb_razon_social;
            if (rb.FindField("condi_juridica") != -1) rb["condi_juridica"] = condi_juridica;
            if (rb.FindField("naturaleza_titular") != -1) rb["naturaleza_titular"] = naturaleza_titular;
            if (rb.FindField("progre_inicial") != -1) rb["progre_inicial"] = progre_inicial;
            if (rb.FindField("progre_final") != -1) rb["progre_final"] = progre_final;
            if (rb.FindField("tipo_predio") != -1) rb["tipo_predio"] = tipo_predio;
            if (rb.FindField("unidad_catastral") != -1) rb["unidad_catastral"] = unidad_catastral;
            if (rb.FindField("sector_proyecto") != -1) rb["sector_proyecto"] = sector_proyecto;
            if (rb.FindField("depart") != -1) rb["depart"] = depart;
            if (rb.FindField("prov") != -1) rb["prov"] = prov;
            if (rb.FindField("dist") != -1) rb["dist"] = dist;
            if (rb.FindField("lado_carretera") != -1) rb["lado_carretera"] = lado_carretera;
            if (rb.FindField("situacion_predio") != -1) rb["situacion_predio"] = situacion_predio;
            if (rb.FindField("estado_predio") != -1) rb["estado_predio"] = estado_predio;
            if (rb.FindField("doc_propiedad") != -1) rb["doc_propiedad"] = doc_propiedad;
            if (rb.FindField("area_matriz") != -1) rb["area_matriz"] = (object?)area_matriz ?? DBNull.Value;
            if (rb.FindField("area_afectada") != -1) rb["area_afectada"] = (object?)area_afectada ?? DBNull.Value;
            if (rb.FindField("long_afectacion") != -1) rb["long_afectacion"] = (object?)long_afectacion ?? DBNull.Value;
            if (rb.FindField("partida_registral") != -1) rb["partida_registral"] = partida_registral;
            if (rb.FindField("tipo_adqui") != -1) rb["tipo_adqui"] = tipo_adqui;
            if (rb.FindField("fecha_insp_campo") != -1) rb["fecha_insp_campo"] = fecha_insp_campo;

            return rb;
        }

        // === Guardar o actualizar ===
        private async void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (!btnGuardar.IsEnabled)
            {
                MessageBox.Show("Debe buscar un predio antes de guardar o actualizar.");
                return;
            }

            if (currentIdPredio == 0)
            {
                MessageBox.Show("No hay un predio seleccionado. Use Buscar y seleccione un predio existente.");
                return;
            }

            // Capturar valores UI
            string cod_afectado = txtCodAfectado.Text?.Trim();
            string nomb_razon_social = txtNombreRazon.Text?.Trim();
            string condi_juridica = cmbCondicionJuridica.SelectedItem?.ToString();
            string naturaleza_titular = cmbNaturalezaTitular.SelectedItem?.ToString();
            string progre_inicial = txtProgreInicial.Text?.Trim();
            string progre_final = txtProgreFinal.Text?.Trim();
            string tipo_predio = cmbTipoPredio.SelectedItem?.ToString();
            string unidad_catastral = txtUnidadCatastral.Text?.Trim();
            string sector_proyecto = txtSectorProyecto.Text?.Trim();
            string depart = txtDepartamento.Text?.Trim();
            string prov = txtProvincia.Text?.Trim();
            string dist = txtDistrito.Text?.Trim();
            string lado_carretera = cmbLadoCarretera.SelectedItem?.ToString();
            string situacion_predio = cmbSituacionPredial.SelectedItem?.ToString();
            string estado_predio = cmbEstadoPredio.SelectedItem?.ToString();
            string doc_propiedad = cmbDocPropiedad.SelectedItem?.ToString();
            string areaMatrizStr = txtAreaMatriz.Text;
            string areaAfectadaStr = txtAreaAfectada.Text;
            string longAfectacionStr = txtLongAfectacion.Text;
            string partida_registral = txtPartidaRegistral.Text?.Trim();
            string tipo_adqui = cmbTipoAdquisicion.SelectedItem?.ToString();
            DateTime? fecha_insp_campo = dpFechaInspeccion.SelectedDate;

            if (!ValidarCamposIdentificacion(cod_afectado, nomb_razon_social, areaMatrizStr, areaAfectadaStr, longAfectacionStr))
                return;

            double.TryParse(areaMatrizStr, out double area_matriz);
            double.TryParse(areaAfectadaStr, out double area_afectada);
            double.TryParse(longAfectacionStr, out double long_afectacion);

            try
            {
                await QueuedTask.Run(() =>
                {
                    using var gdb = new Geodatabase(new FileGeodatabaseConnectionPath(new Uri(@"C:\proyectos\gdb\pacrigis.gdb")));
                    using var tabla = gdb.OpenDataset<Table>("predio_identificacion");

                    // Crear la operación de edición
                    var op = new EditOperation
                    {
                        Name = "Guardar o actualizar Predio Identificación",
                        ProgressMessage = "Guardando identificación...",
                        ShowProgressor = true
                    };

                    bool existeRegistro = false;
                    var qfCheck = new QueryFilter { WhereClause = $"id_predio = {currentIdPredio}" };

                    // Verificar existencia fuera del callback
                    using (var cursorCheck = tabla.Search(qfCheck, false))
                    {
                        if (cursorCheck.MoveNext() && !predioCargado)
                            throw new InvalidOperationException("La identificación ya existe. Presione Buscar para cargar antes de actualizar.");
                        existeRegistro = cursorCheck.MoveNext();
                    }

                    // Modificar la forma de ejecutar el callback
                    op.Callback((context) =>
                    {
                        // Crear RowBuffer con los campos
                        var rb = tabla.CreateRowBuffer();
                        
                        // Asignar valores asegurándose del tipo correcto
                        rb["id_predio"] = currentIdPredio;  // Long
                        rb["cod_afectado"] = cod_afectado ?? "";  // String
                        rb["nomb_razon_social"] = nomb_razon_social ?? "";  // String
                        rb["condi_juridica"] = condi_juridica ?? "";  // Permitir valores nulos
                        rb["naturaleza_titular"] = naturaleza_titular ?? "";
                        rb["progre_inicial"] = progre_inicial ?? "";
                        rb["progre_final"] = progre_final ?? "";
                        rb["tipo_predio"] = tipo_predio ?? "";
                        rb["unidad_catastral"] = unidad_catastral ?? "";
                        rb["sector_proyecto"] = sector_proyecto ?? "";
                        rb["depart"] = depart ?? "";
                        rb["prov"] = prov ?? "";
                        rb["dist"] = dist ?? "";
                        rb["lado_carretera"] = lado_carretera ?? "";
                        rb["situacion_predio"] = situacion_predio ?? "";
                        rb["estado_predio"] = estado_predio ?? "";
                        rb["doc_propiedad"] = doc_propiedad ?? "";
                        rb["area_matriz"] = area_matriz > 0 ? area_matriz : (object)DBNull.Value;
                        rb["area_afectada"] = area_afectada > 0 ? area_afectada : (object)DBNull.Value;
                        rb["long_afectacion"] = long_afectacion > 0 ? long_afectacion : (object)DBNull.Value;
                        rb["partida_registral"] = partida_registral ?? "";
                        rb["tipo_adqui"] = tipo_adqui ?? "";
                        rb["fecha_insp_campo"] = fecha_insp_campo ?? (object)DBNull.Value;

                        if (existeRegistro)
                        {
                            // Actualizar registro existente
                            using var cursor = tabla.Search(qfCheck, false);
                            if (cursor.MoveNext())
                            {
                                using var row = cursor.Current;
                                foreach (var field in tabla.GetDefinition().GetFields())
                                {
                                    if (field.IsEditable && field.FieldType != FieldType.OID && field.FieldType != FieldType.GlobalID)
                                    {
                                        row[field.Name] = rb[field.Name] ?? DBNull.Value;
                                    }
                                }
                                row.Store();
                                context.Invalidate(row);
                            }
                        }
                        else
                        {
                            // Crear nuevo registro
                            using var newRow = tabla.CreateRow(rb);
                            context.Invalidate(newRow);
                        }
                    }, tabla);

                    if (!op.Execute())
                        throw new Exception(op.ErrorMessage);
                });

                MessageBox.Show("Predio guardado correctamente.");
                LimpiarFormulario();
                txtCodAfectado.Text = string.Empty;
                this.Title = "Nuevo Predio - Identificación";
                btnGuardar.Content = "Guardar";
                txtCodAfectado.IsReadOnly = false;
                predioCargado = false;
                currentIdPredio = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void LimpiarFormulario()
        {
            txtNombreRazon.Text = "";
            cmbCondicionJuridica.SelectedIndex = -1;
            cmbNaturalezaTitular.SelectedIndex = -1;
            txtProgreInicial.Text = "";
            txtProgreFinal.Text = "";
            cmbTipoPredio.SelectedIndex = -1;
            txtUnidadCatastral.Text = "";
            txtSectorProyecto.Text = "";
            txtDepartamento.Text = "";
            txtProvincia.Text = "";
            txtDistrito.Text = "";
            cmbLadoCarretera.SelectedIndex = -1;
            cmbSituacionPredial.SelectedIndex = -1;
            cmbEstadoPredio.SelectedIndex = -1;
            cmbDocPropiedad.SelectedIndex = -1;
            txtAreaMatriz.Text = "";
            txtAreaAfectada.Text = "";
            txtLongAfectacion.Text = "";
            txtPartidaRegistral.Text = "";
            cmbTipoAdquisicion.SelectedIndex = -1;
            dpFechaInspeccion.SelectedDate = null;
        }

        private bool ValidarCamposIdentificacion(string cod_afectado, string nombreRazon, string areaMatrizStr, string areaAfectadaStr, string longAfectacionStr)
        {
            if (string.IsNullOrEmpty(cod_afectado))
            {
                MessageBox.Show("El campo Código Afectado es obligatorio.");
                return false;
            }
            if (cod_afectado.Length > 50)
            {
                MessageBox.Show("El campo Código Afectado excede 50 caracteres.");
                return false;
            }
            if (string.IsNullOrEmpty(nombreRazon))
            {
                MessageBox.Show("El campo Nombre/Razón Social es obligatorio.");
                return false;
            }
            if (!string.IsNullOrEmpty(areaMatrizStr) && (!double.TryParse(areaMatrizStr, out double areaMatrizVal) || areaMatrizVal < 0))
            {
                MessageBox.Show("El campo Área Matriz debe ser un número válido y no negativo.");
                return false;
            }
            if (!string.IsNullOrEmpty(areaAfectadaStr) && (!double.TryParse(areaAfectadaStr, out double areaAfectadaVal) || areaAfectadaVal < 0))
            {
                MessageBox.Show("El campo Área Afectada debe ser un número válido y no negativo.");
                return false;
            }
            if (!string.IsNullOrEmpty(longAfectacionStr) && (!double.TryParse(longAfectacionStr, out double longAfectacionVal) || longAfectacionVal < 0))
            {
                MessageBox.Show("El campo Longitud Afectación debe ser un número válido y no negativo.");
                return false;
            }
            // Validar progresivas con formato 00+000
            Regex regexProgre = new Regex(@"^\d{1,3}\+\d{3}$");
            if (!string.IsNullOrEmpty(txtProgreInicial.Text) && !regexProgre.IsMatch(txtProgreInicial.Text))
            {
                MessageBox.Show("La Progresiva Inicial debe tener formato válido (ejemplo: 12+000).");
                return false;
            }
            if (!string.IsNullOrEmpty(txtProgreFinal.Text) && !regexProgre.IsMatch(txtProgreFinal.Text))
            {
                MessageBox.Show("La Progresiva Final debe tener formato válido (ejemplo: 12+000).");
                return false;
            }

            // Validar valores de ComboBox
            if (!string.IsNullOrEmpty(cmbCondicionJuridica.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.CondicionJuridica.Contains(cmbCondicionJuridica.SelectedItem.ToString()))
            {
                MessageBox.Show("La Condición Jurídica seleccionada no es válida.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbNaturalezaTitular.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.NaturalezaTitular.Contains(cmbNaturalezaTitular.SelectedItem.ToString()))
            {
                MessageBox.Show("La Naturaleza del Titular seleccionada no es válida.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbTipoPredio.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.TipoPredio.Contains(cmbTipoPredio.SelectedItem.ToString()))
            {
                MessageBox.Show("El Tipo de Predio seleccionado no es válido.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbLadoCarretera.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.LadoCarretera.Contains(cmbLadoCarretera.SelectedItem.ToString()))
            {
                MessageBox.Show("El Lado de la Carretera seleccionado no es válido.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbSituacionPredial.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.SituacionPredio.Contains(cmbSituacionPredial.SelectedItem.ToString()))
            {
                MessageBox.Show("La Situación Predial seleccionada no es válida.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbEstadoPredio.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.EstadoPredio.Contains(cmbEstadoPredio.SelectedItem.ToString()))
            {
                MessageBox.Show("El Estado del Predio seleccionado no es válido.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbDocPropiedad.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.DocumentoPropiedad.Contains(cmbDocPropiedad.SelectedItem.ToString()))
            {
                MessageBox.Show("El Documento de Propiedad seleccionado no es válido.");
                return false;
            }
            if (!string.IsNullOrEmpty(cmbTipoAdquisicion.SelectedItem?.ToString()) && 
                !ListasPACRIGIS.TipoAdquisicion.Contains(cmbTipoAdquisicion.SelectedItem.ToString()))
            {
                MessageBox.Show("El Tipo de Adquisición seleccionado no es válido.");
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
