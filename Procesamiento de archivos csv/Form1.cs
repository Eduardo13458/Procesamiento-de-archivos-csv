using System.Data;
using System.Text;

    namespace Procesamiento_de_archivos_csv
{
    /// <summary>
    /// Formulario principal para el procesamiento de archivos CSV.
    /// Permite abrir, crear, editar, guardar, renombrar y eliminar archivos CSV
    /// a través de una interfaz gráfica con DataGridView editable.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Ruta completa del archivo CSV actualmente abierto.
        /// Es null cuando no hay archivo abierto o es un archivo nuevo sin guardar.
        /// </summary>
        private string? archivoActual = null;

        /// <summary>
        /// DataTable que almacena la estructura y datos del archivo CSV.
        /// Está enlazado al DataGridView para sincronización automática.
        /// </summary>
        private DataTable tablaCSV = new DataTable();

        /// <summary>
        /// Constructor del formulario. Inicializa los componentes y vincula
        /// el DataTable al DataGridView para sincronización bidireccional.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = tablaCSV;
        }

        /// <summary>
        /// Manejador del evento Click del botón "Abrir CSV".
        /// Muestra un cuadro de diálogo para seleccionar un archivo CSV y lo carga en el DataGridView.
        /// </summary>
        /// <param name="sender">Botón btnAbrir</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                Title = "Abrir archivo CSV"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CargarCSV(openFileDialog.FileName);
                    archivoActual = openFileDialog.FileName;
                    lblArchivo.Text = $"Archivo: {Path.GetFileName(archivoActual)}";
                    HabilitarBotones(true);
                    ActualizarEstado($"Archivo cargado: {Path.GetFileName(archivoActual)} - {tablaCSV.Rows.Count} filas");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Lee un archivo CSV desde el disco y carga su contenido en el DataTable.
        /// La primera línea se interpreta como encabezados (nombres de columnas).
        /// </summary>
        /// <param name="rutaArchivo">Ruta completa del archivo CSV a cargar</param>
        /// <remarks>
        /// Formato esperado: valores separados por comas, primera línea son encabezados.
        /// Usa codificación UTF-8 para soportar caracteres especiales.
        /// </remarks>
        private void CargarCSV(string rutaArchivo)
        {
            tablaCSV.Clear();
            tablaCSV.Columns.Clear();

            string[] lineas = File.ReadAllLines(rutaArchivo, Encoding.UTF8);

            if (lineas.Length == 0)
            {
                MessageBox.Show("El archivo está vacío", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] encabezados = lineas[0].Split(',');
            foreach (string encabezado in encabezados)
            {
                tablaCSV.Columns.Add(encabezado.Trim());
            }

            for (int i = 1; i < lineas.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lineas[i]))
                {
                    string[] valores = lineas[i].Split(',');
                    tablaCSV.Rows.Add(valores);
                }
            }

            dataGridView1.DataSource = tablaCSV;
        }

        /// <summary>
        /// Manejador del evento Click del botón "Guardar".
        /// Guarda los cambios en el archivo actual o solicita ubicación si es un archivo nuevo.
        /// </summary>
        /// <param name="sender">Botón btnGuardar</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (archivoActual == null)
            {
                GuardarComo();
            }
            else
            {
                try
                {
                    GuardarCSV(archivoActual);
                    ActualizarEstado($"Archivo guardado: {Path.GetFileName(archivoActual)}");
                    MessageBox.Show("Archivo guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Escribe el contenido del DataTable en un archivo CSV.
        /// </summary>
        /// <param name="rutaArchivo">Ruta donde se guardará el archivo CSV</param>
        /// <remarks>
        /// Formato de salida: valores separados por comas, primera línea son encabezados.
        /// Usa codificación UTF-8 y sobrescribe el archivo si existe.
        /// </remarks>
        private void GuardarCSV(string rutaArchivo)
        {
            using StreamWriter sw = new StreamWriter(rutaArchivo, false, Encoding.UTF8);

            string encabezados = string.Join(",", tablaCSV.Columns.Cast<DataColumn>().Select(col => col.ColumnName));
            sw.WriteLine(encabezados);

            foreach (DataRow fila in tablaCSV.Rows)
            {
                string[] valores = fila.ItemArray.Select(valor => valor?.ToString() ?? "").ToArray();
                sw.WriteLine(string.Join(",", valores));
            }
        }

        /// <summary>
        /// Manejador del evento Click del botón "Nuevo".
        /// Crea un nuevo archivo CSV con columnas personalizadas definidas por el usuario.
        /// </summary>
        /// <param name="sender">Botón btnNuevo</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Deseas guardar los cambios del archivo actual?",
                "Nuevo archivo",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Cancel)
                return;

            if (resultado == DialogResult.Yes && archivoActual != null)
            {
                GuardarCSV(archivoActual);
            }

            string? inputColumnas = Microsoft.VisualBasic.Interaction.InputBox(
                "¿Cuántas columnas deseas crear?",
                "Nuevo archivo CSV",
                "3");

            if (string.IsNullOrWhiteSpace(inputColumnas) || !int.TryParse(inputColumnas, out int numColumnas) || numColumnas <= 0)
            {
                MessageBox.Show("Número de columnas inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tablaCSV.Clear();
            tablaCSV.Columns.Clear();

            for (int i = 1; i <= numColumnas; i++)
            {
                string nombreColumna = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Nombre de la columna {i}:",
                    "Nueva columna",
                    $"Columna{i}");

                tablaCSV.Columns.Add(string.IsNullOrWhiteSpace(nombreColumna) ? $"Columna{i}" : nombreColumna);
            }

            archivoActual = null;
            lblArchivo.Text = "Nuevo archivo (sin guardar)";
            HabilitarBotones(true);
            ActualizarEstado("Nuevo archivo creado");
        }

        /// <summary>
        /// Manejador del evento Click del botón "Renombrar".
        /// Cambia el nombre del archivo CSV actual en el sistema de archivos.
        /// </summary>
        /// <param name="sender">Botón btnRenombrar</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (archivoActual == null)
            {
                MessageBox.Show("No hay archivo abierto para renombrar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreActual = Path.GetFileNameWithoutExtension(archivoActual);
            string? nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingresa el nuevo nombre del archivo (sin extensión):",
                "Renombrar archivo",
                nombreActual);

            if (string.IsNullOrWhiteSpace(nuevoNombre) || nuevoNombre == nombreActual)
                return;

            try
            {
                string directorio = Path.GetDirectoryName(archivoActual)!;
                string nuevaRuta = Path.Combine(directorio, nuevoNombre + ".csv");

                if (File.Exists(nuevaRuta))
                {
                    MessageBox.Show("Ya existe un archivo con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                File.Move(archivoActual, nuevaRuta);
                archivoActual = nuevaRuta;
                lblArchivo.Text = $"Archivo: {Path.GetFileName(archivoActual)}";
                ActualizarEstado($"Archivo renombrado a: {Path.GetFileName(archivoActual)}");
                MessageBox.Show("Archivo renombrado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al renombrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Manejador del evento Click del botón "Eliminar".
        /// Elimina permanentemente el archivo CSV actual del disco.
        /// </summary>
        /// <param name="sender">Botón btnEliminar</param>
        /// <param name="e">Argumentos del evento</param>
        /// <remarks>
        /// ADVERTENCIA: Esta operación es irreversible. Solicita confirmación al usuario.
        /// </remarks>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (archivoActual == null)
            {
                MessageBox.Show("No hay archivo abierto para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Estás seguro de eliminar el archivo '{Path.GetFileName(archivoActual)}'?\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    File.Delete(archivoActual);
                    tablaCSV.Clear();
                    tablaCSV.Columns.Clear();
                    archivoActual = null;
                    lblArchivo.Text = "Ningún archivo abierto";
                    HabilitarBotones(false);
                    ActualizarEstado("Archivo eliminado");
                    MessageBox.Show("Archivo eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Manejador del evento Click del botón "Agregar Fila".
        /// Agrega una nueva fila vacía al final del DataGridView.
        /// </summary>
        /// <param name="sender">Botón btnAgregarFila</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnAgregarFila_Click(object sender, EventArgs e)
        {
            if (tablaCSV.Columns.Count == 0)
            {
                MessageBox.Show("Primero crea o abre un archivo CSV", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow nuevaFila = tablaCSV.NewRow();
            tablaCSV.Rows.Add(nuevaFila);
            ActualizarEstado($"Fila agregada - Total: {tablaCSV.Rows.Count} filas");
        }

        /// <summary>
        /// Manejador del evento Click del botón "Eliminar Fila".
        /// Elimina las filas seleccionadas en el DataGridView.
        /// </summary>
        /// <param name="sender">Botón btnEliminarFila</param>
        /// <param name="e">Argumentos del evento</param>
        /// <remarks>
        /// Soporta selección múltiple. Se puede seleccionar múltiples filas con Ctrl o Shift.
        /// </remarks>
        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow fila in dataGridView1.SelectedRows)
                {
                    if (!fila.IsNewRow)
                    {
                        dataGridView1.Rows.Remove(fila);
                    }
                }
                ActualizarEstado($"Fila(s) eliminada(s) - Total: {tablaCSV.Rows.Count} filas");
            }
            else
            {
                MessageBox.Show("Selecciona una o más filas para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Manejador del evento Click del botón "Exportar".
        /// Exporta el contenido actual a un nuevo archivo CSV (equivalente a Guardar Como).
        /// </summary>
        /// <param name="sender">Botón btnExportar</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnExportar_Click(object sender, EventArgs e)
        {
            GuardarComo();
        }

        /// <summary>
        /// Muestra un cuadro de diálogo SaveFileDialog para guardar el archivo con un nombre nuevo.
        /// Funciona como "Guardar Como".
        /// </summary>
        private void GuardarComo()
        {
            using SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                Title = "Guardar archivo CSV",
                FileName = archivoActual != null ? Path.GetFileName(archivoActual) : "nuevo_archivo.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    GuardarCSV(saveFileDialog.FileName);
                    archivoActual = saveFileDialog.FileName;
                    lblArchivo.Text = $"Archivo: {Path.GetFileName(archivoActual)}";
                    HabilitarBotones(true);
                    ActualizarEstado($"Archivo exportado: {Path.GetFileName(archivoActual)}");
                    MessageBox.Show("Archivo exportado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Habilita o deshabilita los botones según el estado de la aplicación.
        /// </summary>
        /// <param name="habilitar">True para habilitar, false para deshabilitar</param>
        /// <remarks>
        /// Los botones Renombrar y Eliminar solo se habilitan si además hay un archivo guardado.
        /// </remarks>
        private void HabilitarBotones(bool habilitar)
        {
            btnGuardar.Enabled = habilitar;
            btnRenombrar.Enabled = habilitar && archivoActual != null;
            btnEliminar.Enabled = habilitar && archivoActual != null;
            btnAgregarFila.Enabled = habilitar;
            btnEliminarFila.Enabled = habilitar;
            btnExportar.Enabled = habilitar;
        }

        /// <summary>
        /// Actualiza el mensaje en la barra de estado.
        /// </summary>
        /// <param name="mensaje">Texto a mostrar en la barra de estado</param>
        private void ActualizarEstado(string mensaje)
        {
            toolStripStatusLabel1.Text = mensaje;
        }
    }
}
