namespace Procesamiento_de_archivos_csv
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnAbrir = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnRenombrar = new Button();
            btnEliminar = new Button();
            btnAgregarFila = new Button();
            btnEliminarFila = new Button();
            btnExportar = new Button();
            lblArchivo = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 70);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1060, 440);
            dataGridView1.TabIndex = 0;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(100, 40);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "📂 Abrir CSV";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(118, 12);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 40);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(224, 12);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 40);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "📄 Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Enabled = false;
            btnRenombrar.Location = new Point(330, 12);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(100, 40);
            btnRenombrar.TabIndex = 4;
            btnRenombrar.Text = "✏️ Renombrar";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Enabled = false;
            btnEliminar.Location = new Point(436, 12);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 40);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAgregarFila
            // 
            btnAgregarFila.Enabled = false;
            btnAgregarFila.Location = new Point(542, 12);
            btnAgregarFila.Name = "btnAgregarFila";
            btnAgregarFila.Size = new Size(110, 40);
            btnAgregarFila.TabIndex = 6;
            btnAgregarFila.Text = "➕ Agregar Fila";
            btnAgregarFila.UseVisualStyleBackColor = true;
            btnAgregarFila.Click += btnAgregarFila_Click;
            // 
            // btnEliminarFila
            // 
            btnEliminarFila.Enabled = false;
            btnEliminarFila.Location = new Point(658, 12);
            btnEliminarFila.Name = "btnEliminarFila";
            btnEliminarFila.Size = new Size(110, 40);
            btnEliminarFila.TabIndex = 7;
            btnEliminarFila.Text = "➖ Eliminar Fila";
            btnEliminarFila.UseVisualStyleBackColor = true;
            btnEliminarFila.Click += btnEliminarFila_Click;
            // 
            // btnExportar
            // 
            btnExportar.Enabled = false;
            btnExportar.Location = new Point(774, 12);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(110, 40);
            btnExportar.TabIndex = 8;
            btnExportar.Text = "📤 Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // lblArchivo
            // 
            lblArchivo.AutoSize = true;
            lblArchivo.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblArchivo.Location = new Point(12, 55);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(136, 15);
            lblArchivo.TabIndex = 9;
            lblArchivo.Text = "Ningún archivo abierto";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 513);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1084, 22);
            statusStrip1.TabIndex = 10;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(39, 17);
            toolStripStatusLabel1.Text = "Listo";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 535);
            Controls.Add(statusStrip1);
            Controls.Add(lblArchivo);
            Controls.Add(btnExportar);
            Controls.Add(btnEliminarFila);
            Controls.Add(btnAgregarFila);
            Controls.Add(btnEliminar);
            Controls.Add(btnRenombrar);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            Controls.Add(btnAbrir);
            Controls.Add(dataGridView1);
            MinimumSize = new Size(900, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Procesador de Archivos CSV";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAbrir;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnRenombrar;
        private Button btnEliminar;
        private Button btnAgregarFila;
        private Button btnEliminarFila;
        private Button btnExportar;
        private Label lblArchivo;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
