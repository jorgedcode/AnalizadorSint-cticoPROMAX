namespace ArchivoDeTokens
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tabControlPrincipal = new System.Windows.Forms.TabControl();
            this.tabPageAnalizador = new System.Windows.Forms.TabPage();
            this.rtxtAnSintSINO = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.rtxtAnSint = new System.Windows.Forms.RichTextBox();
            this.lblAnSint = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtgErrsSint = new System.Windows.Forms.DataGridView();
            this.LineaSintáctico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ErrorSintáctico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCodigoIntermedio = new System.Windows.Forms.Button();
            this.btnAnalizadorSintactico = new System.Windows.Forms.Button();
            this.DgvSimbolos = new System.Windows.Forms.DataGridView();
            this.numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipodedato = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.DgvErrores = new System.Windows.Forms.DataGridView();
            this.linea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.error = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.rtxTokens = new System.Windows.Forms.RichTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rtxtTokens = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCE = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rtxLineasCodigo = new System.Windows.Forms.RichTextBox();
            this.rtxtCodigo = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEquipo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnGuardarArchTokens = new System.Windows.Forms.Button();
            this.btnGuardarProg = new System.Windows.Forms.Button();
            this.btnEditarProg = new System.Windows.Forms.Button();
            this.btnCargarProg = new System.Windows.Forms.Button();
            this.btnLexico = new System.Windows.Forms.Button();
            this.tabPageNotaciones = new System.Windows.Forms.TabPage();
            this.lblModoRepresentacion = new System.Windows.Forms.Label();
            this.cmbModoRepresentacion = new System.Windows.Forms.ComboBox();
            this.btnExportarCI = new System.Windows.Forms.Button();
            this.lblTablaNotaciones = new System.Windows.Forms.Label();
            this.dgvNotaciones = new System.Windows.Forms.DataGridView();
            this.lblTokensPost = new System.Windows.Forms.Label();
            this.rtxtTokensPost = new System.Windows.Forms.RichTextBox();
            this.tabPageTriplos = new System.Windows.Forms.TabPage();
            this.lblFiltroTriplos = new System.Windows.Forms.Label();
            this.cmbFiltroTriplos = new System.Windows.Forms.ComboBox();
            this.dgvTriplos = new System.Windows.Forms.DataGridView();
            this.colTriGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriDatoObjeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriDatoFuente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOperador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPageCuadruplos = new System.Windows.Forms.TabPage();
            this.lblFiltroCuadruplos = new System.Windows.Forms.Label();
            this.cmbFiltroCuadruplos = new System.Windows.Forms.ComboBox();
            this.dgvCuadruplos = new System.Windows.Forms.DataGridView();
            this.colCuaGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaDatoObjeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaDatoFuente1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaDatoFuente2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOperacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPageEsquemaCodigoP = new System.Windows.Forms.TabPage();
            this.lblTablaIdsCI = new System.Windows.Forms.Label();
            this.dgvIdentificadoresCI = new System.Windows.Forms.DataGridView();
            this.colIdIndice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdContenido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTablaConstCI = new System.Windows.Forms.Label();
            this.dgvConstantesCI = new System.Windows.Forms.DataGridView();
            this.colConstIndice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConstToken = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConstValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConstTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTrazaP1P6 = new System.Windows.Forms.Label();
            this.rtxtTrazaP1P6 = new System.Windows.Forms.RichTextBox();
            this.lblCodigoP = new System.Windows.Forms.Label();
            this.rtxtCodigoP = new System.Windows.Forms.RichTextBox();
            this.lblEnsambladorOculto = new System.Windows.Forms.Label();
            this.rtxtEnsambladorOculto = new System.Windows.Forms.RichTextBox();
            this.colNotLinea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotInfija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPrefija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPostfija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPostTokens = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControlPrincipal.SuspendLayout();
            this.tabPageAnalizador.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgErrsSint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvSimbolos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvErrores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabPageNotaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotaciones)).BeginInit();
            this.tabPageTriplos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriplos)).BeginInit();
            this.tabPageCuadruplos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuadruplos)).BeginInit();
            this.tabPageEsquemaCodigoP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIdentificadoresCI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstantesCI)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlPrincipal
            // 
            this.tabControlPrincipal.Controls.Add(this.tabPageAnalizador);
            this.tabControlPrincipal.Controls.Add(this.tabPageNotaciones);
            this.tabControlPrincipal.Controls.Add(this.tabPageTriplos);
            this.tabControlPrincipal.Controls.Add(this.tabPageCuadruplos);
            this.tabControlPrincipal.Controls.Add(this.tabPageEsquemaCodigoP);
            this.tabControlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tabControlPrincipal.Name = "tabControlPrincipal";
            this.tabControlPrincipal.SelectedIndex = 0;
            this.tabControlPrincipal.Size = new System.Drawing.Size(2019, 1240);
            this.tabControlPrincipal.TabIndex = 0;
            this.tabControlPrincipal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tabControl1_KeyDown);
            // 
            // tabPageAnalizador
            // 
            this.tabPageAnalizador.Controls.Add(this.rtxtAnSintSINO);
            this.tabPageAnalizador.Controls.Add(this.label8);
            this.tabPageAnalizador.Controls.Add(this.rtxtAnSint);
            this.tabPageAnalizador.Controls.Add(this.lblAnSint);
            this.tabPageAnalizador.Controls.Add(this.label7);
            this.tabPageAnalizador.Controls.Add(this.dtgErrsSint);
            this.tabPageAnalizador.Controls.Add(this.btnCodigoIntermedio);
            this.tabPageAnalizador.Controls.Add(this.btnAnalizadorSintactico);
            this.tabPageAnalizador.Controls.Add(this.DgvSimbolos);
            this.tabPageAnalizador.Controls.Add(this.label4);
            this.tabPageAnalizador.Controls.Add(this.DgvErrores);
            this.tabPageAnalizador.Controls.Add(this.label3);
            this.tabPageAnalizador.Controls.Add(this.rtxTokens);
            this.tabPageAnalizador.Controls.Add(this.label5);
            this.tabPageAnalizador.Controls.Add(this.rtxtTokens);
            this.tabPageAnalizador.Controls.Add(this.label6);
            this.tabPageAnalizador.Controls.Add(this.lblCE);
            this.tabPageAnalizador.Controls.Add(this.label2);
            this.tabPageAnalizador.Controls.Add(this.rtxLineasCodigo);
            this.tabPageAnalizador.Controls.Add(this.rtxtCodigo);
            this.tabPageAnalizador.Controls.Add(this.label1);
            this.tabPageAnalizador.Controls.Add(this.lblEquipo);
            this.tabPageAnalizador.Controls.Add(this.pictureBox1);
            this.tabPageAnalizador.Controls.Add(this.btnGuardarArchTokens);
            this.tabPageAnalizador.Controls.Add(this.btnGuardarProg);
            this.tabPageAnalizador.Controls.Add(this.btnEditarProg);
            this.tabPageAnalizador.Controls.Add(this.btnCargarProg);
            this.tabPageAnalizador.Controls.Add(this.btnLexico);
            this.tabPageAnalizador.Location = new System.Drawing.Point(4, 29);
            this.tabPageAnalizador.Name = "tabPageAnalizador";
            this.tabPageAnalizador.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAnalizador.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageAnalizador.TabIndex = 0;
            this.tabPageAnalizador.Text = "1. Analizador Léxico, Sintáctico y Semántico";
            this.tabPageAnalizador.UseVisualStyleBackColor = true;
            // 
            // rtxtAnSintSINO
            // 
            this.rtxtAnSintSINO.Location = new System.Drawing.Point(1452, 962);
            this.rtxtAnSintSINO.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rtxtAnSintSINO.Name = "rtxtAnSintSINO";
            this.rtxtAnSintSINO.ReadOnly = true;
            this.rtxtAnSintSINO.Size = new System.Drawing.Size(530, 230);
            this.rtxtAnSintSINO.TabIndex = 27;
            this.rtxtAnSintSINO.Text = "";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1449, 938);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(223, 20);
            this.label8.TabIndex = 26;
            this.label8.Text = "Análisis Sintáctico de SI-SINO";
            // 
            // rtxtAnSint
            // 
            this.rtxtAnSint.Location = new System.Drawing.Point(857, 962);
            this.rtxtAnSint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rtxtAnSint.Name = "rtxtAnSint";
            this.rtxtAnSint.ReadOnly = true;
            this.rtxtAnSint.Size = new System.Drawing.Size(577, 230);
            this.rtxtAnSint.TabIndex = 25;
            this.rtxtAnSint.Text = "";
            // 
            // lblAnSint
            // 
            this.lblAnSint.AutoSize = true;
            this.lblAnSint.Location = new System.Drawing.Point(854, 938);
            this.lblAnSint.Name = "lblAnSint";
            this.lblAnSint.Size = new System.Drawing.Size(137, 20);
            this.lblAnSint.TabIndex = 24;
            this.lblAnSint.Text = "Análisis Sintáctico";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(32, 938);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 20);
            this.label7.TabIndex = 23;
            this.label7.Text = "Tabla de Errores";
            // 
            // dtgErrsSint
            // 
            this.dtgErrsSint.AllowUserToAddRows = false;
            this.dtgErrsSint.AllowUserToDeleteRows = false;
            this.dtgErrsSint.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgErrsSint.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LineaSintáctico,
            this.ErrorSintáctico});
            this.dtgErrsSint.Location = new System.Drawing.Point(27, 962);
            this.dtgErrsSint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtgErrsSint.Name = "dtgErrsSint";
            this.dtgErrsSint.ReadOnly = true;
            this.dtgErrsSint.RowHeadersWidth = 51;
            this.dtgErrsSint.RowTemplate.Height = 24;
            this.dtgErrsSint.Size = new System.Drawing.Size(824, 230);
            this.dtgErrsSint.TabIndex = 22;
            // 
            // LineaSintáctico
            // 
            this.LineaSintáctico.HeaderText = "Línea";
            this.LineaSintáctico.MinimumWidth = 6;
            this.LineaSintáctico.Name = "LineaSintáctico";
            this.LineaSintáctico.ReadOnly = true;
            this.LineaSintáctico.Width = 125;
            // 
            // ErrorSintáctico
            // 
            this.ErrorSintáctico.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ErrorSintáctico.HeaderText = "Error";
            this.ErrorSintáctico.MinimumWidth = 6;
            this.ErrorSintáctico.Name = "ErrorSintáctico";
            this.ErrorSintáctico.ReadOnly = true;
            // 
            // btnCodigoIntermedio
            // 
            this.btnCodigoIntermedio.Location = new System.Drawing.Point(1506, 555);
            this.btnCodigoIntermedio.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCodigoIntermedio.Name = "btnCodigoIntermedio";
            this.btnCodigoIntermedio.Size = new System.Drawing.Size(117, 85);
            this.btnCodigoIntermedio.TabIndex = 28;
            this.btnCodigoIntermedio.TabStop = false;
            this.btnCodigoIntermedio.Text = "Código Intermedio";
            this.btnCodigoIntermedio.UseVisualStyleBackColor = true;
            this.btnCodigoIntermedio.Click += new System.EventHandler(this.btnCodigoIntermedio_Click);
            // 
            // btnAnalizadorSintactico
            // 
            this.btnAnalizadorSintactico.Location = new System.Drawing.Point(1506, 460);
            this.btnAnalizadorSintactico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAnalizadorSintactico.Name = "btnAnalizadorSintactico";
            this.btnAnalizadorSintactico.Size = new System.Drawing.Size(117, 85);
            this.btnAnalizadorSintactico.TabIndex = 21;
            this.btnAnalizadorSintactico.TabStop = false;
            this.btnAnalizadorSintactico.Text = "Analizador Sintáctico";
            this.btnAnalizadorSintactico.UseVisualStyleBackColor = true;
            this.btnAnalizadorSintactico.Click += new System.EventHandler(this.btnAnalizadorSintactico_Click);
            // 
            // DgvSimbolos
            // 
            this.DgvSimbolos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvSimbolos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.numero,
            this.nombre,
            this.tipodedato,
            this.valor});
            this.DgvSimbolos.Enabled = false;
            this.DgvSimbolos.Location = new System.Drawing.Point(749, 691);
            this.DgvSimbolos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DgvSimbolos.Name = "DgvSimbolos";
            this.DgvSimbolos.ReadOnly = true;
            this.DgvSimbolos.RowHeadersWidth = 51;
            this.DgvSimbolos.Size = new System.Drawing.Size(1152, 241);
            this.DgvSimbolos.TabIndex = 6;
            this.DgvSimbolos.TabStop = false;
            // 
            // numero
            // 
            this.numero.HeaderText = "Número";
            this.numero.MinimumWidth = 6;
            this.numero.Name = "numero";
            this.numero.ReadOnly = true;
            this.numero.Width = 125;
            // 
            // nombre
            // 
            this.nombre.HeaderText = "Nombre";
            this.nombre.MinimumWidth = 6;
            this.nombre.Name = "nombre";
            this.nombre.ReadOnly = true;
            this.nombre.Width = 125;
            // 
            // tipodedato
            // 
            this.tipodedato.HeaderText = "Tipo De Dato";
            this.tipodedato.MinimumWidth = 6;
            this.tipodedato.Name = "tipodedato";
            this.tipodedato.ReadOnly = true;
            this.tipodedato.Width = 125;
            // 
            // valor
            // 
            this.valor.HeaderText = "Valor";
            this.valor.MinimumWidth = 6;
            this.valor.Name = "valor";
            this.valor.ReadOnly = true;
            this.valor.Width = 125;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(746, 664);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Tabla de Símbolos";
            // 
            // DgvErrores
            // 
            this.DgvErrores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvErrores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.linea,
            this.error});
            this.DgvErrores.Enabled = false;
            this.DgvErrores.Location = new System.Drawing.Point(27, 691);
            this.DgvErrores.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DgvErrores.Name = "DgvErrores";
            this.DgvErrores.RowHeadersWidth = 51;
            this.DgvErrores.Size = new System.Drawing.Size(705, 241);
            this.DgvErrores.TabIndex = 5;
            this.DgvErrores.TabStop = false;
            // 
            // linea
            // 
            this.linea.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.linea.HeaderText = "Línea";
            this.linea.MinimumWidth = 6;
            this.linea.Name = "linea";
            this.linea.ReadOnly = true;
            this.linea.Width = 84;
            // 
            // error
            // 
            this.error.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.error.HeaderText = "Error";
            this.error.MinimumWidth = 6;
            this.error.Name = "error";
            this.error.ReadOnly = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 666);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(183, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tabla de Errores Léxicos";
            // 
            // rtxTokens
            // 
            this.rtxTokens.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.rtxTokens.Location = new System.Drawing.Point(619, 34);
            this.rtxTokens.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxTokens.Name = "rtxTokens";
            this.rtxTokens.ReadOnly = true;
            this.rtxTokens.Size = new System.Drawing.Size(36, 622);
            this.rtxTokens.TabIndex = 16;
            this.rtxTokens.TabStop = false;
            this.rtxTokens.Text = "";
            this.rtxTokens.WordWrap = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(88, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "Código";
            // 
            // rtxtTokens
            // 
            this.rtxtTokens.AcceptsTab = true;
            this.rtxtTokens.Location = new System.Drawing.Point(666, 34);
            this.rtxtTokens.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxtTokens.Name = "rtxtTokens";
            this.rtxtTokens.ReadOnly = true;
            this.rtxtTokens.Size = new System.Drawing.Size(812, 622);
            this.rtxtTokens.TabIndex = 4;
            this.rtxtTokens.TabStop = false;
            this.rtxtTokens.Text = "";
            this.rtxtTokens.WordWrap = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(627, 4);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "No";
            // 
            // lblCE
            // 
            this.lblCE.AutoSize = true;
            this.lblCE.Location = new System.Drawing.Point(1504, 650);
            this.lblCE.Name = "lblCE";
            this.lblCE.Size = new System.Drawing.Size(0, 20);
            this.lblCE.TabIndex = 20;
            this.lblCE.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(675, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "Archivo de Tokens";
            // 
            // rtxLineasCodigo
            // 
            this.rtxLineasCodigo.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.rtxLineasCodigo.Location = new System.Drawing.Point(27, 34);
            this.rtxLineasCodigo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxLineasCodigo.Name = "rtxLineasCodigo";
            this.rtxLineasCodigo.ReadOnly = true;
            this.rtxLineasCodigo.Size = new System.Drawing.Size(36, 622);
            this.rtxLineasCodigo.TabIndex = 13;
            this.rtxLineasCodigo.TabStop = false;
            this.rtxLineasCodigo.Text = "";
            this.rtxLineasCodigo.WordWrap = false;
            // 
            // rtxtCodigo
            // 
            this.rtxtCodigo.AcceptsTab = true;
            this.rtxtCodigo.Location = new System.Drawing.Point(73, 34);
            this.rtxtCodigo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxtCodigo.Name = "rtxtCodigo";
            this.rtxtCodigo.Size = new System.Drawing.Size(487, 622);
            this.rtxtCodigo.TabIndex = 3;
            this.rtxtCodigo.TabStop = false;
            this.rtxtCodigo.Text = "";
            this.rtxtCodigo.WordWrap = false;
            this.rtxtCodigo.VScroll += new System.EventHandler(this.rtxtCodigo_VScroll);
            this.rtxtCodigo.TextChanged += new System.EventHandler(this.rtxtCodigo_TextChanged);
            this.rtxtCodigo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rtxtCodigo_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "No";
            // 
            // lblEquipo
            // 
            this.lblEquipo.AutoSize = true;
            this.lblEquipo.Location = new System.Drawing.Point(1709, 309);
            this.lblEquipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEquipo.Name = "lblEquipo";
            this.lblEquipo.Size = new System.Drawing.Size(42, 20);
            this.lblEquipo.TabIndex = 17;
            this.lblEquipo.Text = "label";
            this.lblEquipo.Click += new System.EventHandler(this.lblEquipo_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(1699, 42);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(246, 238);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // btnGuardarArchTokens
            // 
            this.btnGuardarArchTokens.Location = new System.Drawing.Point(1506, 349);
            this.btnGuardarArchTokens.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardarArchTokens.Name = "btnGuardarArchTokens";
            this.btnGuardarArchTokens.Size = new System.Drawing.Size(117, 85);
            this.btnGuardarArchTokens.TabIndex = 11;
            this.btnGuardarArchTokens.TabStop = false;
            this.btnGuardarArchTokens.Text = "Guardar Archivo de Tokens";
            this.btnGuardarArchTokens.UseVisualStyleBackColor = true;
            this.btnGuardarArchTokens.Click += new System.EventHandler(this.btnGuardarArchTokens_Click);
            // 
            // btnGuardarProg
            // 
            this.btnGuardarProg.Location = new System.Drawing.Point(1508, 276);
            this.btnGuardarProg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardarProg.Name = "btnGuardarProg";
            this.btnGuardarProg.Size = new System.Drawing.Size(117, 66);
            this.btnGuardarProg.TabIndex = 10;
            this.btnGuardarProg.TabStop = false;
            this.btnGuardarProg.Text = "Guardar Programa";
            this.btnGuardarProg.UseVisualStyleBackColor = true;
            this.btnGuardarProg.Click += new System.EventHandler(this.btnGuardarProg_Click);
            // 
            // btnEditarProg
            // 
            this.btnEditarProg.Location = new System.Drawing.Point(1508, 208);
            this.btnEditarProg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditarProg.Name = "btnEditarProg";
            this.btnEditarProg.Size = new System.Drawing.Size(117, 62);
            this.btnEditarProg.TabIndex = 9;
            this.btnEditarProg.TabStop = false;
            this.btnEditarProg.Text = "Editar Programa";
            this.btnEditarProg.UseVisualStyleBackColor = true;
            this.btnEditarProg.Click += new System.EventHandler(this.btnEditarProg_Click);
            // 
            // btnCargarProg
            // 
            this.btnCargarProg.Location = new System.Drawing.Point(1508, 121);
            this.btnCargarProg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCargarProg.Name = "btnCargarProg";
            this.btnCargarProg.Size = new System.Drawing.Size(117, 80);
            this.btnCargarProg.TabIndex = 8;
            this.btnCargarProg.TabStop = false;
            this.btnCargarProg.Text = "Cargar Programa";
            this.btnCargarProg.UseVisualStyleBackColor = true;
            this.btnCargarProg.Click += new System.EventHandler(this.btnCargarProg_Click);
            // 
            // btnLexico
            // 
            this.btnLexico.Location = new System.Drawing.Point(1506, 44);
            this.btnLexico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLexico.Name = "btnLexico";
            this.btnLexico.Size = new System.Drawing.Size(117, 71);
            this.btnLexico.TabIndex = 1;
            this.btnLexico.TabStop = false;
            this.btnLexico.Text = "Analizador Léxico";
            this.btnLexico.UseVisualStyleBackColor = true;
            this.btnLexico.Click += new System.EventHandler(this.btnLexico_Click);
            // 
            // tabPageNotaciones
            // 
            this.tabPageNotaciones.Controls.Add(this.lblModoRepresentacion);
            this.tabPageNotaciones.Controls.Add(this.cmbModoRepresentacion);
            this.tabPageNotaciones.Controls.Add(this.btnExportarCI);
            this.tabPageNotaciones.Controls.Add(this.lblTablaNotaciones);
            this.tabPageNotaciones.Controls.Add(this.dgvNotaciones);
            this.tabPageNotaciones.Controls.Add(this.lblTokensPost);
            this.tabPageNotaciones.Controls.Add(this.rtxtTokensPost);
            this.tabPageNotaciones.Location = new System.Drawing.Point(4, 29);
            this.tabPageNotaciones.Name = "tabPageNotaciones";
            this.tabPageNotaciones.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageNotaciones.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageNotaciones.TabIndex = 1;
            this.tabPageNotaciones.Text = "2. Notaciones (Prefija, Infija, Postfija y POST)";
            this.tabPageNotaciones.UseVisualStyleBackColor = true;
            // 
            // lblModoRepresentacion
            // 
            this.lblModoRepresentacion.AutoSize = true;
            this.lblModoRepresentacion.Location = new System.Drawing.Point(27, 22);
            this.lblModoRepresentacion.Name = "lblModoRepresentacion";
            this.lblModoRepresentacion.Size = new System.Drawing.Size(192, 20);
            this.lblModoRepresentacion.TabIndex = 0;
            this.lblModoRepresentacion.Text = "Modo de Representación:";
            // 
            // cmbModoRepresentacion
            // 
            this.cmbModoRepresentacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModoRepresentacion.FormattingEnabled = true;
            this.cmbModoRepresentacion.Items.AddRange(new object[] {
            "Ambos: Fuente + Tokens (Recomendado)",
            "Lenguaje Fuente (@x, 24, +, =)",
            "Lenguaje de Tokens (IDENT1, CE01, OA1, opa)"});
            this.cmbModoRepresentacion.Location = new System.Drawing.Point(255, 18);
            this.cmbModoRepresentacion.Name = "cmbModoRepresentacion";
            this.cmbModoRepresentacion.Size = new System.Drawing.Size(340, 28);
            this.cmbModoRepresentacion.TabIndex = 1;
            this.cmbModoRepresentacion.SelectedIndexChanged += new System.EventHandler(this.cmbModoRepresentacion_SelectedIndexChanged);
            // 
            // btnExportarCI
            // 
            this.btnExportarCI.Location = new System.Drawing.Point(615, 14);
            this.btnExportarCI.Name = "btnExportarCI";
            this.btnExportarCI.Size = new System.Drawing.Size(210, 36);
            this.btnExportarCI.TabIndex = 2;
            this.btnExportarCI.Text = "Guardar Reporte .TXT";
            this.btnExportarCI.UseVisualStyleBackColor = true;
            this.btnExportarCI.Click += new System.EventHandler(this.btnExportarCI_Click);
            // 
            // lblTablaNotaciones
            // 
            this.lblTablaNotaciones.AutoSize = true;
            this.lblTablaNotaciones.Location = new System.Drawing.Point(27, 60);
            this.lblTablaNotaciones.Name = "lblTablaNotaciones";
            this.lblTablaNotaciones.Size = new System.Drawing.Size(523, 20);
            this.lblTablaNotaciones.TabIndex = 3;
            this.lblTablaNotaciones.Text = "Conversión de Expresiones entre Notaciones (Infija, Prefija y Postfija):";
            // 
            // dgvNotaciones
            // 
            this.dgvNotaciones.AllowUserToAddRows = false;
            this.dgvNotaciones.AllowUserToDeleteRows = false;
            this.dgvNotaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNotLinea,
            this.colNotTipo,
            this.colNotInfija,
            this.colNotPrefija,
            this.colNotPostfija,
            this.colNotPostTokens});
            this.dgvNotaciones.Location = new System.Drawing.Point(27, 86);
            this.dgvNotaciones.Name = "dgvNotaciones";
            this.dgvNotaciones.ReadOnly = true;
            this.dgvNotaciones.RowHeadersWidth = 51;
            this.dgvNotaciones.Size = new System.Drawing.Size(1950, 520);
            this.dgvNotaciones.TabIndex = 4;
            // 
            // lblTokensPost
            // 
            this.lblTokensPost.AutoSize = true;
            this.lblTokensPost.Location = new System.Drawing.Point(27, 622);
            this.lblTokensPost.Name = "lblTokensPost";
            this.lblTokensPost.Size = new System.Drawing.Size(447, 20);
            this.lblTokensPost.TabIndex = 5;
            this.lblTokensPost.Text = "Archivo de Tokens con Delimitadores Bandera POST ... POST:";
            // 
            // rtxtTokensPost
            // 
            this.rtxtTokensPost.Font = new System.Drawing.Font("Consolas", 10.2F);
            this.rtxtTokensPost.Location = new System.Drawing.Point(27, 648);
            this.rtxtTokensPost.Name = "rtxtTokensPost";
            this.rtxtTokensPost.ReadOnly = true;
            this.rtxtTokensPost.Size = new System.Drawing.Size(1950, 520);
            this.rtxtTokensPost.TabIndex = 6;
            this.rtxtTokensPost.Text = "";
            this.rtxtTokensPost.WordWrap = false;
            // 
            // tabPageTriplos
            // 
            this.tabPageTriplos.Controls.Add(this.lblFiltroTriplos);
            this.tabPageTriplos.Controls.Add(this.cmbFiltroTriplos);
            this.tabPageTriplos.Controls.Add(this.dgvTriplos);
            this.tabPageTriplos.Location = new System.Drawing.Point(4, 29);
            this.tabPageTriplos.Name = "tabPageTriplos";
            this.tabPageTriplos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTriplos.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageTriplos.TabIndex = 2;
            this.tabPageTriplos.Text = "3. Triplos";
            this.tabPageTriplos.UseVisualStyleBackColor = true;
            // 
            // lblFiltroTriplos
            // 
            this.lblFiltroTriplos.AutoSize = true;
            this.lblFiltroTriplos.Location = new System.Drawing.Point(27, 22);
            this.lblFiltroTriplos.Name = "lblFiltroTriplos";
            this.lblFiltroTriplos.Size = new System.Drawing.Size(258, 20);
            this.lblFiltroTriplos.TabIndex = 0;
            this.lblFiltroTriplos.Text = "Filtrar Lista Encadenada de Triplos:";
            // 
            // cmbFiltroTriplos
            // 
            this.cmbFiltroTriplos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroTriplos.FormattingEnabled = true;
            this.cmbFiltroTriplos.Location = new System.Drawing.Point(300, 18);
            this.cmbFiltroTriplos.Name = "cmbFiltroTriplos";
            this.cmbFiltroTriplos.Size = new System.Drawing.Size(380, 28);
            this.cmbFiltroTriplos.TabIndex = 1;
            this.cmbFiltroTriplos.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroTriplos_SelectedIndexChanged);
            // 
            // dgvTriplos
            // 
            this.dgvTriplos.AllowUserToAddRows = false;
            this.dgvTriplos.AllowUserToDeleteRows = false;
            this.dgvTriplos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTriplos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTriplos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTriGrupo,
            this.colTriNum,
            this.colTriDatoObjeto,
            this.colTriDatoFuente,
            this.colTriOperador,
            this.colTriDescripcion});
            this.dgvTriplos.Location = new System.Drawing.Point(27, 60);
            this.dgvTriplos.Name = "dgvTriplos";
            this.dgvTriplos.ReadOnly = true;
            this.dgvTriplos.RowHeadersWidth = 51;
            this.dgvTriplos.Size = new System.Drawing.Size(1950, 1110);
            this.dgvTriplos.TabIndex = 2;
            // 
            // colTriGrupo
            // 
            this.colTriGrupo.FillWeight = 70F;
            this.colTriGrupo.HeaderText = "Tabla / Lista Encadenada";
            this.colTriGrupo.MinimumWidth = 8;
            this.colTriGrupo.Name = "colTriGrupo";
            this.colTriGrupo.ReadOnly = true;
            // 
            // colTriNum
            // 
            this.colTriNum.FillWeight = 35F;
            this.colTriNum.HeaderText = "# Registro";
            this.colTriNum.MinimumWidth = 8;
            this.colTriNum.Name = "colTriNum";
            this.colTriNum.ReadOnly = true;
            // 
            // colTriDatoObjeto
            // 
            this.colTriDatoObjeto.FillWeight = 70F;
            this.colTriDatoObjeto.HeaderText = "Dato Objeto";
            this.colTriDatoObjeto.MinimumWidth = 8;
            this.colTriDatoObjeto.Name = "colTriDatoObjeto";
            this.colTriDatoObjeto.ReadOnly = true;
            // 
            // colTriDatoFuente
            // 
            this.colTriDatoFuente.FillWeight = 80F;
            this.colTriDatoFuente.HeaderText = "Dato Fuente";
            this.colTriDatoFuente.MinimumWidth = 8;
            this.colTriDatoFuente.Name = "colTriDatoFuente";
            this.colTriDatoFuente.ReadOnly = true;
            // 
            // colTriOperador
            // 
            this.colTriOperador.FillWeight = 60F;
            this.colTriOperador.HeaderText = "Operador";
            this.colTriOperador.MinimumWidth = 8;
            this.colTriOperador.Name = "colTriOperador";
            this.colTriOperador.ReadOnly = true;
            // 
            // colTriDescripcion
            // 
            this.colTriDescripcion.FillWeight = 160F;
            this.colTriDescripcion.HeaderText = "Descripción";
            this.colTriDescripcion.MinimumWidth = 8;
            this.colTriDescripcion.Name = "colTriDescripcion";
            this.colTriDescripcion.ReadOnly = true;
            // 
            // tabPageCuadruplos
            // 
            this.tabPageCuadruplos.Controls.Add(this.lblFiltroCuadruplos);
            this.tabPageCuadruplos.Controls.Add(this.cmbFiltroCuadruplos);
            this.tabPageCuadruplos.Controls.Add(this.dgvCuadruplos);
            this.tabPageCuadruplos.Location = new System.Drawing.Point(4, 29);
            this.tabPageCuadruplos.Name = "tabPageCuadruplos";
            this.tabPageCuadruplos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCuadruplos.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageCuadruplos.TabIndex = 3;
            this.tabPageCuadruplos.Text = "4. Cuádruplos";
            this.tabPageCuadruplos.UseVisualStyleBackColor = true;
            // 
            // lblFiltroCuadruplos
            // 
            this.lblFiltroCuadruplos.AutoSize = true;
            this.lblFiltroCuadruplos.Location = new System.Drawing.Point(27, 22);
            this.lblFiltroCuadruplos.Name = "lblFiltroCuadruplos";
            this.lblFiltroCuadruplos.Size = new System.Drawing.Size(293, 20);
            this.lblFiltroCuadruplos.TabIndex = 0;
            this.lblFiltroCuadruplos.Text = "Filtrar Lista Encadenada de Cuádruplos:";
            // 
            // cmbFiltroCuadruplos
            // 
            this.cmbFiltroCuadruplos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroCuadruplos.FormattingEnabled = true;
            this.cmbFiltroCuadruplos.Location = new System.Drawing.Point(325, 18);
            this.cmbFiltroCuadruplos.Name = "cmbFiltroCuadruplos";
            this.cmbFiltroCuadruplos.Size = new System.Drawing.Size(380, 28);
            this.cmbFiltroCuadruplos.TabIndex = 1;
            this.cmbFiltroCuadruplos.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroCuadruplos_SelectedIndexChanged);
            // 
            // dgvCuadruplos
            // 
            this.dgvCuadruplos.AllowUserToAddRows = false;
            this.dgvCuadruplos.AllowUserToDeleteRows = false;
            this.dgvCuadruplos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuadruplos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuadruplos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCuaGrupo,
            this.colCuaNum,
            this.colCuaDatoObjeto,
            this.colCuaDatoFuente1,
            this.colCuaDatoFuente2,
            this.colCuaOperacion,
            this.colCuaDescripcion});
            this.dgvCuadruplos.Location = new System.Drawing.Point(27, 60);
            this.dgvCuadruplos.Name = "dgvCuadruplos";
            this.dgvCuadruplos.ReadOnly = true;
            this.dgvCuadruplos.RowHeadersWidth = 51;
            this.dgvCuadruplos.Size = new System.Drawing.Size(1950, 1110);
            this.dgvCuadruplos.TabIndex = 2;
            // 
            // colCuaGrupo
            // 
            this.colCuaGrupo.FillWeight = 70F;
            this.colCuaGrupo.HeaderText = "Tabla / Lista Encadenada";
            this.colCuaGrupo.MinimumWidth = 8;
            this.colCuaGrupo.Name = "colCuaGrupo";
            this.colCuaGrupo.ReadOnly = true;
            // 
            // colCuaNum
            // 
            this.colCuaNum.FillWeight = 35F;
            this.colCuaNum.HeaderText = "# Registro";
            this.colCuaNum.MinimumWidth = 8;
            this.colCuaNum.Name = "colCuaNum";
            this.colCuaNum.ReadOnly = true;
            // 
            // colCuaDatoObjeto
            // 
            this.colCuaDatoObjeto.FillWeight = 65F;
            this.colCuaDatoObjeto.HeaderText = "Dato Objeto";
            this.colCuaDatoObjeto.MinimumWidth = 8;
            this.colCuaDatoObjeto.Name = "colCuaDatoObjeto";
            this.colCuaDatoObjeto.ReadOnly = true;
            // 
            // colCuaDatoFuente1
            // 
            this.colCuaDatoFuente1.FillWeight = 70F;
            this.colCuaDatoFuente1.HeaderText = "Dato Fuente 1";
            this.colCuaDatoFuente1.MinimumWidth = 8;
            this.colCuaDatoFuente1.Name = "colCuaDatoFuente1";
            this.colCuaDatoFuente1.ReadOnly = true;
            // 
            // colCuaDatoFuente2
            // 
            this.colCuaDatoFuente2.FillWeight = 70F;
            this.colCuaDatoFuente2.HeaderText = "Dato Fuente 2";
            this.colCuaDatoFuente2.MinimumWidth = 8;
            this.colCuaDatoFuente2.Name = "colCuaDatoFuente2";
            this.colCuaDatoFuente2.ReadOnly = true;
            // 
            // colCuaOperacion
            // 
            this.colCuaOperacion.FillWeight = 55F;
            this.colCuaOperacion.HeaderText = "Operación";
            this.colCuaOperacion.MinimumWidth = 8;
            this.colCuaOperacion.Name = "colCuaOperacion";
            this.colCuaOperacion.ReadOnly = true;
            // 
            // colCuaDescripcion
            // 
            this.colCuaDescripcion.FillWeight = 150F;
            this.colCuaDescripcion.HeaderText = "Descripción";
            this.colCuaDescripcion.MinimumWidth = 8;
            this.colCuaDescripcion.Name = "colCuaDescripcion";
            this.colCuaDescripcion.ReadOnly = true;
            // 
            // tabPageEsquemaCodigoP
            // 
            this.tabPageEsquemaCodigoP.Controls.Add(this.lblTablaIdsCI);
            this.tabPageEsquemaCodigoP.Controls.Add(this.dgvIdentificadoresCI);
            this.tabPageEsquemaCodigoP.Controls.Add(this.lblTablaConstCI);
            this.tabPageEsquemaCodigoP.Controls.Add(this.dgvConstantesCI);
            this.tabPageEsquemaCodigoP.Controls.Add(this.lblTrazaP1P6);
            this.tabPageEsquemaCodigoP.Controls.Add(this.rtxtTrazaP1P6);
            this.tabPageEsquemaCodigoP.Controls.Add(this.lblCodigoP);
            this.tabPageEsquemaCodigoP.Controls.Add(this.rtxtCodigoP);
            this.tabPageEsquemaCodigoP.Controls.Add(this.lblEnsambladorOculto);
            this.tabPageEsquemaCodigoP.Controls.Add(this.rtxtEnsambladorOculto);
            this.tabPageEsquemaCodigoP.Location = new System.Drawing.Point(4, 29);
            this.tabPageEsquemaCodigoP.Name = "tabPageEsquemaCodigoP";
            this.tabPageEsquemaCodigoP.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageEsquemaCodigoP.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageEsquemaCodigoP.TabIndex = 4;
            this.tabPageEsquemaCodigoP.Text = "5. Esquema P1-P6 y Código P";
            this.tabPageEsquemaCodigoP.UseVisualStyleBackColor = true;
            // 
            // lblTablaIdsCI
            // 
            this.lblTablaIdsCI.AutoSize = true;
            this.lblTablaIdsCI.Location = new System.Drawing.Point(27, 16);
            this.lblTablaIdsCI.Name = "lblTablaIdsCI";
            this.lblTablaIdsCI.Size = new System.Drawing.Size(183, 20);
            this.lblTablaIdsCI.TabIndex = 0;
            this.lblTablaIdsCI.Text = "Tabla de Identificadores:";
            // 
            // dgvIdentificadoresCI
            // 
            this.dgvIdentificadoresCI.AllowUserToAddRows = false;
            this.dgvIdentificadoresCI.AllowUserToDeleteRows = false;
            this.dgvIdentificadoresCI.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIdentificadoresCI.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIdentificadoresCI.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdIndice,
            this.colIdNombre,
            this.colIdTipo,
            this.colIdContenido});
            this.dgvIdentificadoresCI.Location = new System.Drawing.Point(27, 42);
            this.dgvIdentificadoresCI.Name = "dgvIdentificadoresCI";
            this.dgvIdentificadoresCI.ReadOnly = true;
            this.dgvIdentificadoresCI.RowHeadersWidth = 51;
            this.dgvIdentificadoresCI.Size = new System.Drawing.Size(950, 260);
            this.dgvIdentificadoresCI.TabIndex = 1;
            // 
            // colIdIndice
            // 
            this.colIdIndice.HeaderText = "Índice (Token)";
            this.colIdIndice.MinimumWidth = 8;
            this.colIdIndice.Name = "colIdIndice";
            this.colIdIndice.ReadOnly = true;
            // 
            // colIdNombre
            // 
            this.colIdNombre.HeaderText = "Nombre";
            this.colIdNombre.MinimumWidth = 8;
            this.colIdNombre.Name = "colIdNombre";
            this.colIdNombre.ReadOnly = true;
            // 
            // colIdTipo
            // 
            this.colIdTipo.HeaderText = "Tipo de Dato";
            this.colIdTipo.MinimumWidth = 8;
            this.colIdTipo.Name = "colIdTipo";
            this.colIdTipo.ReadOnly = true;
            // 
            // colIdContenido
            // 
            this.colIdContenido.HeaderText = "Contenido / Valor";
            this.colIdContenido.MinimumWidth = 8;
            this.colIdContenido.Name = "colIdContenido";
            this.colIdContenido.ReadOnly = true;
            // 
            // lblTablaConstCI
            // 
            this.lblTablaConstCI.AutoSize = true;
            this.lblTablaConstCI.Location = new System.Drawing.Point(1005, 16);
            this.lblTablaConstCI.Name = "lblTablaConstCI";
            this.lblTablaConstCI.Size = new System.Drawing.Size(314, 20);
            this.lblTablaConstCI.TabIndex = 2;
            this.lblTablaConstCI.Text = "Tabla de Constantes Numéricas y Literales:";
            // 
            // dgvConstantesCI
            // 
            this.dgvConstantesCI.AllowUserToAddRows = false;
            this.dgvConstantesCI.AllowUserToDeleteRows = false;
            this.dgvConstantesCI.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConstantesCI.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConstantesCI.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colConstIndice,
            this.colConstToken,
            this.colConstValor,
            this.colConstTipo});
            this.dgvConstantesCI.Location = new System.Drawing.Point(1005, 42);
            this.dgvConstantesCI.Name = "dgvConstantesCI";
            this.dgvConstantesCI.ReadOnly = true;
            this.dgvConstantesCI.RowHeadersWidth = 51;
            this.dgvConstantesCI.Size = new System.Drawing.Size(972, 260);
            this.dgvConstantesCI.TabIndex = 3;
            // 
            // colConstIndice
            // 
            this.colConstIndice.HeaderText = "Índice";
            this.colConstIndice.MinimumWidth = 8;
            this.colConstIndice.Name = "colConstIndice";
            this.colConstIndice.ReadOnly = true;
            // 
            // colConstToken
            // 
            this.colConstToken.HeaderText = "Token (CE)";
            this.colConstToken.MinimumWidth = 8;
            this.colConstToken.Name = "colConstToken";
            this.colConstToken.ReadOnly = true;
            // 
            // colConstValor
            // 
            this.colConstValor.HeaderText = "Constante";
            this.colConstValor.MinimumWidth = 8;
            this.colConstValor.Name = "colConstValor";
            this.colConstValor.ReadOnly = true;
            // 
            // colConstTipo
            // 
            this.colConstTipo.HeaderText = "Tipo de Dato";
            this.colConstTipo.MinimumWidth = 8;
            this.colConstTipo.Name = "colConstTipo";
            this.colConstTipo.ReadOnly = true;
            // 
            // lblTrazaP1P6
            // 
            this.lblTrazaP1P6.AutoSize = true;
            this.lblTrazaP1P6.Location = new System.Drawing.Point(27, 315);
            this.lblTrazaP1P6.Name = "lblTrazaP1P6";
            this.lblTrazaP1P6.Size = new System.Drawing.Size(423, 20);
            this.lblTrazaP1P6.TabIndex = 4;
            this.lblTrazaP1P6.Text = "Esquema de Generación Paso a Paso (Algoritmo P1 a P6):";
            // 
            // rtxtTrazaP1P6
            // 
            this.rtxtTrazaP1P6.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtxtTrazaP1P6.Location = new System.Drawing.Point(27, 342);
            this.rtxtTrazaP1P6.Name = "rtxtTrazaP1P6";
            this.rtxtTrazaP1P6.ReadOnly = true;
            this.rtxtTrazaP1P6.Size = new System.Drawing.Size(1180, 830);
            this.rtxtTrazaP1P6.TabIndex = 5;
            this.rtxtTrazaP1P6.Text = "";
            this.rtxtTrazaP1P6.WordWrap = false;
            // 
            // lblCodigoP
            // 
            this.lblCodigoP.AutoSize = true;
            this.lblCodigoP.Location = new System.Drawing.Point(1225, 315);
            this.lblCodigoP.Name = "lblCodigoP";
            this.lblCodigoP.Size = new System.Drawing.Size(305, 20);
            this.lblCodigoP.TabIndex = 6;
            this.lblCodigoP.Text = "Representación en Código P (Máquina P):";
            // 
            // rtxtCodigoP
            // 
            this.rtxtCodigoP.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtxtCodigoP.Location = new System.Drawing.Point(1225, 342);
            this.rtxtCodigoP.Name = "rtxtCodigoP";
            this.rtxtCodigoP.ReadOnly = true;
            this.rtxtCodigoP.Size = new System.Drawing.Size(752, 830);
            this.rtxtCodigoP.TabIndex = 7;
            this.rtxtCodigoP.Text = "";
            this.rtxtCodigoP.WordWrap = false;
            // 
            // lblEnsambladorOculto
            // 
            this.lblEnsambladorOculto.AutoSize = true;
            this.lblEnsambladorOculto.Location = new System.Drawing.Point(1225, 900);
            this.lblEnsambladorOculto.Name = "lblEnsambladorOculto";
            this.lblEnsambladorOculto.Size = new System.Drawing.Size(161, 20);
            this.lblEnsambladorOculto.TabIndex = 8;
            this.lblEnsambladorOculto.Text = "Código Ensamblador:";
            this.lblEnsambladorOculto.Visible = false;
            // 
            // rtxtEnsambladorOculto
            // 
            this.rtxtEnsambladorOculto.Location = new System.Drawing.Point(1225, 925);
            this.rtxtEnsambladorOculto.Name = "rtxtEnsambladorOculto";
            this.rtxtEnsambladorOculto.ReadOnly = true;
            this.rtxtEnsambladorOculto.Size = new System.Drawing.Size(752, 240);
            this.rtxtEnsambladorOculto.TabIndex = 9;
            this.rtxtEnsambladorOculto.Text = "";
            this.rtxtEnsambladorOculto.Visible = false;
            // 
            // colNotLinea
            // 
            this.colNotLinea.FillWeight = 35F;
            this.colNotLinea.HeaderText = "Línea";
            this.colNotLinea.MinimumWidth = 8;
            this.colNotLinea.Name = "colNotLinea";
            this.colNotLinea.ReadOnly = true;
            // 
            // colNotTipo
            // 
            this.colNotTipo.FillWeight = 75F;
            this.colNotTipo.HeaderText = "Tipo de Instrucción";
            this.colNotTipo.MinimumWidth = 8;
            this.colNotTipo.Name = "colNotTipo";
            this.colNotTipo.ReadOnly = true;
            // 
            // colNotInfija
            // 
            this.colNotInfija.HeaderText = "Notación Infija";
            this.colNotInfija.MinimumWidth = 8;
            this.colNotInfija.Name = "colNotInfija";
            this.colNotInfija.ReadOnly = true;
            // 
            // colNotPrefija
            // 
            this.colNotPrefija.HeaderText = "Notación Prefija (Polaca)";
            this.colNotPrefija.MinimumWidth = 8;
            this.colNotPrefija.Name = "colNotPrefija";
            this.colNotPrefija.ReadOnly = true;
            // 
            // colNotPostfija
            // 
            this.colNotPostfija.HeaderText = "Notación Postfija (Polaca Inversa)";
            this.colNotPostfija.MinimumWidth = 8;
            this.colNotPostfija.Name = "colNotPostfija";
            this.colNotPostfija.ReadOnly = true;
            // 
            // colNotPostTokens
            // 
            this.colNotPostTokens.HeaderText = "Postfija en Tokens";
            this.colNotPostTokens.MinimumWidth = 8;
            this.colNotPostTokens.Name = "colNotPostTokens";
            this.colNotPostTokens.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(2019, 1240);
            this.Controls.Add(this.tabControlPrincipal);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Analizador Léxico, Sintáctico, Semántico y Código Intermedio";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.tabControlPrincipal.ResumeLayout(false);
            this.tabPageAnalizador.ResumeLayout(false);
            this.tabPageAnalizador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgErrsSint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvSimbolos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvErrores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabPageNotaciones.ResumeLayout(false);
            this.tabPageNotaciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotaciones)).EndInit();
            this.tabPageTriplos.ResumeLayout(false);
            this.tabPageTriplos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriplos)).EndInit();
            this.tabPageCuadruplos.ResumeLayout(false);
            this.tabPageCuadruplos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuadruplos)).EndInit();
            this.tabPageEsquemaCodigoP.ResumeLayout(false);
            this.tabPageEsquemaCodigoP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIdentificadoresCI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConstantesCI)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControlPrincipal;
        private System.Windows.Forms.TabPage tabPageAnalizador;
        private System.Windows.Forms.TabPage tabPageNotaciones;
        private System.Windows.Forms.TabPage tabPageTriplos;
        private System.Windows.Forms.TabPage tabPageCuadruplos;
        private System.Windows.Forms.TabPage tabPageEsquemaCodigoP;
        private System.Windows.Forms.Button btnLexico;
        private System.Windows.Forms.RichTextBox rtxtCodigo;
        private System.Windows.Forms.Button btnCargarProg;
        private System.Windows.Forms.Button btnEditarProg;
        private System.Windows.Forms.Button btnGuardarProg;
        private System.Windows.Forms.Button btnGuardarArchTokens;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblEquipo;
        private System.Windows.Forms.Label lblCE;
        private System.Windows.Forms.RichTextBox rtxLineasCodigo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtxtTokens;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox rtxTokens;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView DgvErrores;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView DgvSimbolos;
        private System.Windows.Forms.DataGridViewTextBoxColumn numero;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipodedato;
        private System.Windows.Forms.DataGridViewTextBoxColumn valor;
        private System.Windows.Forms.Button btnAnalizadorSintactico;
        private System.Windows.Forms.Button btnCodigoIntermedio;
        private System.Windows.Forms.DataGridView dtgErrsSint;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblAnSint;
        private System.Windows.Forms.RichTextBox rtxtAnSint;
        private System.Windows.Forms.DataGridViewTextBoxColumn linea;
        private System.Windows.Forms.DataGridViewTextBoxColumn error;
        private System.Windows.Forms.DataGridViewTextBoxColumn LineaSintáctico;
        private System.Windows.Forms.DataGridViewTextBoxColumn ErrorSintáctico;
        private System.Windows.Forms.RichTextBox rtxtAnSintSINO;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblModoRepresentacion;
        private System.Windows.Forms.ComboBox cmbModoRepresentacion;
        private System.Windows.Forms.Button btnExportarCI;
        private System.Windows.Forms.Label lblTablaNotaciones;
        private System.Windows.Forms.DataGridView dgvNotaciones;
        private System.Windows.Forms.Label lblTokensPost;
        private System.Windows.Forms.RichTextBox rtxtTokensPost;
        private System.Windows.Forms.Label lblFiltroTriplos;
        private System.Windows.Forms.ComboBox cmbFiltroTriplos;
        private System.Windows.Forms.DataGridView dgvTriplos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriDatoObjeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriDatoFuente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOperador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriDescripcion;
        private System.Windows.Forms.Label lblFiltroCuadruplos;
        private System.Windows.Forms.ComboBox cmbFiltroCuadruplos;
        private System.Windows.Forms.DataGridView dgvCuadruplos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaDatoObjeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaDatoFuente1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaDatoFuente2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOperacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaDescripcion;
        private System.Windows.Forms.Label lblTablaIdsCI;
        private System.Windows.Forms.DataGridView dgvIdentificadoresCI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdIndice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdContenido;
        private System.Windows.Forms.Label lblTablaConstCI;
        private System.Windows.Forms.DataGridView dgvConstantesCI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConstIndice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConstToken;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConstValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConstTipo;
        private System.Windows.Forms.Label lblTrazaP1P6;
        private System.Windows.Forms.RichTextBox rtxtTrazaP1P6;
        private System.Windows.Forms.Label lblCodigoP;
        private System.Windows.Forms.RichTextBox rtxtCodigoP;
        private System.Windows.Forms.Label lblEnsambladorOculto;
        private System.Windows.Forms.RichTextBox rtxtEnsambladorOculto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotLinea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotInfija;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotPrefija;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotPostfija;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotPostTokens;
    }
}
