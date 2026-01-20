namespace C3Converter
{
    partial class FrmPrincipal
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtNumoriginal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblRuta = new System.Windows.Forms.Label();
            this.txtNumnuevo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnPart = new System.Windows.Forms.Button();
            this.btnVin = new System.Windows.Forms.Button();
            this.txtParte = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.wbVista = new System.Windows.Forms.WebBrowser();
            this.txtVin = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.wbPrincipal = new System.Windows.Forms.WebBrowser();
            this.btnAcerca = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btnMore = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.configuracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rutaDeCalibracionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.txtNumoriginal);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnBuscar);
            this.panel2.Controls.Add(this.lblRuta);
            this.panel2.Controls.Add(this.txtNumnuevo);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btnConvertir);
            this.panel2.Location = new System.Drawing.Point(12, 128);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(341, 300);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // txtNumoriginal
            // 
            this.txtNumoriginal.BackColor = System.Drawing.Color.White;
            this.txtNumoriginal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNumoriginal.Location = new System.Drawing.Point(15, 57);
            this.txtNumoriginal.MaxLength = 10;
            this.txtNumoriginal.Name = "txtNumoriginal";
            this.txtNumoriginal.Size = new System.Drawing.Size(311, 20);
            this.txtNumoriginal.TabIndex = 1;
            this.txtNumoriginal.Leave += new System.EventHandler(this.txtNumoriginal_Leave);
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(311, 35);
            this.label4.TabIndex = 43;
            this.label4.Text = "Calibración deseada";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackgroundImage = global::C3Converter.Properties.Resources.buscar;
            this.btnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Location = new System.Drawing.Point(295, 91);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(31, 23);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lblRuta
            // 
            this.lblRuta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRuta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRuta.Location = new System.Drawing.Point(16, 91);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Size = new System.Drawing.Size(273, 23);
            this.lblRuta.TabIndex = 40;
            this.lblRuta.Text = "...";
            this.lblRuta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRuta.TextChanged += new System.EventHandler(this.lblRuta_TextChanged);
            // 
            // txtNumnuevo
            // 
            this.txtNumnuevo.BackColor = System.Drawing.Color.White;
            this.txtNumnuevo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNumnuevo.Location = new System.Drawing.Point(16, 173);
            this.txtNumnuevo.MaxLength = 10;
            this.txtNumnuevo.Name = "txtNumnuevo";
            this.txtNumnuevo.Size = new System.Drawing.Size(310, 20);
            this.txtNumnuevo.TabIndex = 3;
            this.txtNumnuevo.Leave += new System.EventHandler(this.txtNumnuevo_Leave);
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(310, 35);
            this.label2.TabIndex = 41;
            this.label2.Text = "Número de parte actual";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnConvertir
            // 
            this.btnConvertir.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvertir.Location = new System.Drawing.Point(15, 247);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(311, 38);
            this.btnConvertir.TabIndex = 4;
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.UseVisualStyleBackColor = true;
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.btnPart);
            this.panel3.Controls.Add(this.btnVin);
            this.panel3.Controls.Add(this.txtParte);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.wbVista);
            this.panel3.Controls.Add(this.txtVin);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(389, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(475, 474);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(13, 373);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(449, 90);
            this.panel4.TabIndex = 52;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(10, 34);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(425, 50);
            this.label7.TabIndex = 1;
            this.label7.Tag = "";
            this.label7.Text = "El uso de esta herramienta pertenece a un servicio de terceros, por tanto, no nos" +
    " hacemos responsables por problemas en su funcionamiento o información errónea";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(10, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(425, 23);
            this.label6.TabIndex = 0;
            this.label6.Text = "¡ADVERTENCIA!";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPart
            // 
            this.btnPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPart.Location = new System.Drawing.Point(376, 85);
            this.btnPart.Name = "btnPart";
            this.btnPart.Size = new System.Drawing.Size(85, 23);
            this.btnPart.TabIndex = 9;
            this.btnPart.Text = "Buscar";
            this.btnPart.UseVisualStyleBackColor = true;
            this.btnPart.Click += new System.EventHandler(this.btnPart_Click);
            // 
            // btnVin
            // 
            this.btnVin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVin.Location = new System.Drawing.Point(376, 53);
            this.btnVin.Name = "btnVin";
            this.btnVin.Size = new System.Drawing.Size(85, 23);
            this.btnVin.TabIndex = 7;
            this.btnVin.Text = "Buscar";
            this.btnVin.UseVisualStyleBackColor = true;
            this.btnVin.Click += new System.EventHandler(this.btnVin_Click);
            // 
            // txtParte
            // 
            this.txtParte.BackColor = System.Drawing.Color.White;
            this.txtParte.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtParte.Location = new System.Drawing.Point(115, 85);
            this.txtParte.MaxLength = 17;
            this.txtParte.Name = "txtParte";
            this.txtParte.Size = new System.Drawing.Size(255, 20);
            this.txtParte.TabIndex = 8;
            this.txtParte.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParte_KeyPress);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 25);
            this.label1.TabIndex = 49;
            this.label1.Text = "No. Parte";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(449, 30);
            this.label5.TabIndex = 47;
            this.label5.Text = "Consultar número de parte";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // wbVista
            // 
            this.wbVista.Location = new System.Drawing.Point(13, 127);
            this.wbVista.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbVista.Name = "wbVista";
            this.wbVista.Size = new System.Drawing.Size(449, 234);
            this.wbVista.TabIndex = 46;
            this.wbVista.Visible = false;
            // 
            // txtVin
            // 
            this.txtVin.BackColor = System.Drawing.Color.White;
            this.txtVin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVin.Location = new System.Drawing.Point(115, 54);
            this.txtVin.MaxLength = 17;
            this.txtVin.Name = "txtVin";
            this.txtVin.Size = new System.Drawing.Size(255, 20);
            this.txtVin.TabIndex = 6;
            this.txtVin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVin_KeyPress);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 25);
            this.label3.TabIndex = 45;
            this.label3.Text = "VIN del auto";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // wbPrincipal
            // 
            this.wbPrincipal.Location = new System.Drawing.Point(980, 6);
            this.wbPrincipal.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbPrincipal.Name = "wbPrincipal";
            this.wbPrincipal.Size = new System.Drawing.Size(184, 315);
            this.wbPrincipal.TabIndex = 3;
            this.wbPrincipal.Visible = false;
            this.wbPrincipal.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.wbPrincipal_DocumentCompleted);
            // 
            // btnAcerca
            // 
            this.btnAcerca.BackColor = System.Drawing.Color.Transparent;
            this.btnAcerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcerca.ForeColor = System.Drawing.Color.Black;
            this.btnAcerca.Location = new System.Drawing.Point(13, 480);
            this.btnAcerca.Name = "btnAcerca";
            this.btnAcerca.Size = new System.Drawing.Size(120, 25);
            this.btnAcerca.TabIndex = 10;
            this.btnAcerca.Text = "Acerca de";
            this.btnAcerca.UseVisualStyleBackColor = false;
            this.btnAcerca.Click += new System.EventHandler(this.btnAcerca_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Transparent;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.Black;
            this.btnSalir.Location = new System.Drawing.Point(233, 480);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(120, 25);
            this.btnSalir.TabIndex = 11;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnMore
            // 
            this.btnMore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMore.Location = new System.Drawing.Point(870, 202);
            this.btnMore.Name = "btnMore";
            this.btnMore.Size = new System.Drawing.Size(22, 90);
            this.btnMore.TabIndex = 5;
            this.btnMore.Text = ">";
            this.btnMore.UseVisualStyleBackColor = true;
            this.btnMore.Visible = false;
            this.btnMore.Click += new System.EventHandler(this.btnMore_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "All Files|*.flpart";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuracionToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(378, 24);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // configuracionToolStripMenuItem
            // 
            this.configuracionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rutaDeCalibracionesToolStripMenuItem});
            this.configuracionToolStripMenuItem.Name = "configuracionToolStripMenuItem";
            this.configuracionToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.configuracionToolStripMenuItem.Text = "Configuracion";
            this.configuracionToolStripMenuItem.Click += new System.EventHandler(this.configuracionToolStripMenuItem_Click);
            // 
            // rutaDeCalibracionesToolStripMenuItem
            // 
            this.rutaDeCalibracionesToolStripMenuItem.Name = "rutaDeCalibracionesToolStripMenuItem";
            this.rutaDeCalibracionesToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.rutaDeCalibracionesToolStripMenuItem.Text = "Ruta de calibraciones";
            this.rutaDeCalibracionesToolStripMenuItem.Click += new System.EventHandler(this.rutaDeCalibracionesToolStripMenuItem_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(202)))), ((int)(((byte)(194)))));
            this.BackgroundImage = global::C3Converter.Properties.Resources.FrmPrincipal10;
            this.ClientSize = new System.Drawing.Size(378, 517);
            this.Controls.Add(this.btnMore);
            this.Controls.Add(this.btnAcerca);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.wbPrincipal);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "C3 Converter Plus";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmPrincipal_FormClosing);
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtNumoriginal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.TextBox txtNumnuevo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.TextBox txtVin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.WebBrowser wbVista;
        private System.Windows.Forms.WebBrowser wbPrincipal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAcerca;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtParte;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPart;
        private System.Windows.Forms.Button btnVin;
        private System.Windows.Forms.Button btnMore;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem configuracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rutaDeCalibracionesToolStripMenuItem;
    }
}