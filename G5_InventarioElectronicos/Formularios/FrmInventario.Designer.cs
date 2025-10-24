namespace G5_InventarioElectronicos.Formularios
{
    partial class FrmInventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Designer method - do not modify the contents with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.groupBoxRegistro = new System.Windows.Forms.GroupBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.groupBoxBusqueda = new System.Windows.Forms.GroupBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lstProductos = new System.Windows.Forms.ListBox();
            this.btnOrdenAsc = new System.Windows.Forms.Button();
            this.btnOrdenDesc = new System.Windows.Forms.Button();
            this.groupBoxStock = new System.Windows.Forms.GroupBox();
            this.txtCategoriaStock = new System.Windows.Forms.TextBox();
            this.btnStockCategoria = new System.Windows.Forms.Button();
            this.groupBoxRegistro.SuspendLayout();
            this.groupBoxBusqueda.SuspendLayout();
            this.groupBoxStock.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(14, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(327, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "G5 - Sistema de Inventario Electrónico";
            // 
            // groupBoxRegistro
            // 
            this.groupBoxRegistro.Controls.Add(this.txtCantidad);
            this.groupBoxRegistro.Controls.Add(this.lblCantidad);
            this.groupBoxRegistro.Controls.Add(this.txtPrecio);
            this.groupBoxRegistro.Controls.Add(this.lblPrecio);
            this.groupBoxRegistro.Controls.Add(this.txtCategoria);
            this.groupBoxRegistro.Controls.Add(this.lblCategoria);
            this.groupBoxRegistro.Controls.Add(this.txtNombre);
            this.groupBoxRegistro.Controls.Add(this.lblNombre);
            this.groupBoxRegistro.Controls.Add(this.btnAgregar);
            this.groupBoxRegistro.Location = new System.Drawing.Point(19, 47);
            this.groupBoxRegistro.Name = "groupBoxRegistro";
            this.groupBoxRegistro.Size = new System.Drawing.Size(380, 160);
            this.groupBoxRegistro.TabIndex = 1;
            this.groupBoxRegistro.TabStop = false;
            this.groupBoxRegistro.Text = "Registro de producto";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(100, 112);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(120, 23);
            this.txtCantidad.TabIndex = 8;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(14, 115);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(57, 15);
            this.lblCantidad.TabIndex = 7;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(100, 81);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(120, 23);
            this.txtPrecio.TabIndex = 6;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(14, 84);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(43, 15);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio:";
            // 
            // txtCategoria
            // 
            this.txtCategoria.Location = new System.Drawing.Point(100, 50);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(250, 23);
            this.txtCategoria.TabIndex = 4;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(14, 53);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(60, 15);
            this.lblCategoria.TabIndex = 3;
            this.lblCategoria.Text = "Categoría:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(100, 19);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(250, 23);
            this.txtNombre.TabIndex = 2;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(14, 22);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(54, 15);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(260, 109);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(90, 25);
            this.btnAgregar.TabIndex = 0;
            this.btnAgregar.Text = "Agregar producto";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // groupBoxBusqueda
            // 
            this.groupBoxBusqueda.Controls.Add(this.txtBuscar);
            this.groupBoxBusqueda.Controls.Add(this.btnBuscar);
            this.groupBoxBusqueda.Location = new System.Drawing.Point(19, 213);
            this.groupBoxBusqueda.Name = "groupBoxBusqueda";
            this.groupBoxBusqueda.Size = new System.Drawing.Size(380, 70);
            this.groupBoxBusqueda.TabIndex = 2;
            this.groupBoxBusqueda.TabStop = false;
            this.groupBoxBusqueda.Text = "Búsqueda";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(14, 28);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(236, 23);
            this.txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(260, 26);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(90, 25);
            this.btnBuscar.TabIndex = 0;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lstProductos
            // 
            this.lstProductos.FormattingEnabled = true;
            this.lstProductos.ItemHeight = 15;
            this.lstProductos.Location = new System.Drawing.Point(415, 47);
            this.lstProductos.Name = "lstProductos";
            this.lstProductos.Size = new System.Drawing.Size(420, 274);
            this.lstProductos.TabIndex = 3;
            // 
            // btnOrdenAsc
            // 
            this.btnOrdenAsc.Location = new System.Drawing.Point(415, 330);
            this.btnOrdenAsc.Name = "btnOrdenAsc";
            this.btnOrdenAsc.Size = new System.Drawing.Size(120, 30);
            this.btnOrdenAsc.TabIndex = 4;
            this.btnOrdenAsc.Text = "Ordenar por precio ↑";
            this.btnOrdenAsc.UseVisualStyleBackColor = true;
            this.btnOrdenAsc.Click += new System.EventHandler(this.btnOrdenAsc_Click);
            // 
            // btnOrdenDesc
            // 
            this.btnOrdenDesc.Location = new System.Drawing.Point(545, 330);
            this.btnOrdenDesc.Name = "btnOrdenDesc";
            this.btnOrdenDesc.Size = new System.Drawing.Size(120, 30);
            this.btnOrdenDesc.TabIndex = 5;
            this.btnOrdenDesc.Text = "Ordenar por precio ↓";
            this.btnOrdenDesc.UseVisualStyleBackColor = true;
            this.btnOrdenDesc.Click += new System.EventHandler(this.btnOrdenDesc_Click);
            // 
            // groupBoxStock
            // 
            this.groupBoxStock.Controls.Add(this.txtCategoriaStock);
            this.groupBoxStock.Controls.Add(this.btnStockCategoria);
            this.groupBoxStock.Location = new System.Drawing.Point(19, 289);
            this.groupBoxStock.Name = "groupBoxStock";
            this.groupBoxStock.Size = new System.Drawing.Size(380, 70);
            this.groupBoxStock.TabIndex = 6;
            this.groupBoxStock.TabStop = false;
            this.groupBoxStock.Text = "Stock por categoría";
            // 
            // txtCategoriaStock
            // 
            this.txtCategoriaStock.Location = new System.Drawing.Point(14, 28);
            this.txtCategoriaStock.Name = "txtCategoriaStock";
            this.txtCategoriaStock.Size = new System.Drawing.Size(236, 23);
            this.txtCategoriaStock.TabIndex = 2;
            // 
            // btnStockCategoria
            // 
            this.btnStockCategoria.Location = new System.Drawing.Point(260, 26);
            this.btnStockCategoria.Name = "btnStockCategoria";
            this.btnStockCategoria.Size = new System.Drawing.Size(110, 25);
            this.btnStockCategoria.TabIndex = 1;
            this.btnStockCategoria.Text = "Calcular stock";
            this.btnStockCategoria.UseVisualStyleBackColor = true;
            this.btnStockCategoria.Click += new System.EventHandler(this.btnStockCategoria_Click);
            // 
            // FrmInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 372);
            this.Controls.Add(this.groupBoxStock);
            this.Controls.Add(this.btnOrdenDesc);
            this.Controls.Add(this.btnOrdenAsc);
            this.Controls.Add(this.lstProductos);
            this.Controls.Add(this.groupBoxBusqueda);
            this.Controls.Add(this.groupBoxRegistro);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmInventario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "G5 - Inventario Electrónico";
            this.groupBoxRegistro.ResumeLayout(false);
            this.groupBoxRegistro.PerformLayout();
            this.groupBoxBusqueda.ResumeLayout(false);
            this.groupBoxBusqueda.PerformLayout();
            this.groupBoxStock.ResumeLayout(false);
            this.groupBoxStock.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox groupBoxRegistro;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.GroupBox groupBoxBusqueda;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ListBox lstProductos;
        private System.Windows.Forms.Button btnOrdenAsc;
        private System.Windows.Forms.Button btnOrdenDesc;
        private System.Windows.Forms.GroupBox groupBoxStock;
        private System.Windows.Forms.TextBox txtCategoriaStock;
        private System.Windows.Forms.Button btnStockCategoria;
    }
}
