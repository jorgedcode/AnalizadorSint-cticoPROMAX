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
            this.btnOptimizacion = new System.Windows.Forms.Button();
            this.btnCodigoObjeto = new System.Windows.Forms.Button();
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
            this.colNotLinea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotInfija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPrefija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPostfija = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotPostTokens = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.tabPageOptimizacion = new System.Windows.Forms.TabPage();
            this.lblFiltroOptimizacion = new System.Windows.Forms.Label();
            this.cmbFiltroOptimizacion = new System.Windows.Forms.ComboBox();
            this.btnEjecutarOptimizacion = new System.Windows.Forms.Button();
            this.btnCargarCodigoOpt = new System.Windows.Forms.Button();
            this.btnExportarOpt = new System.Windows.Forms.Button();
            this.lblLogOptimizaciones = new System.Windows.Forms.Label();
            this.dgvOptimizaciones = new System.Windows.Forms.DataGridView();
            this.colOptNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptTec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptUbic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptAntes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptDespues = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptJust = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCodigoFuenteOpt = new System.Windows.Forms.Label();
            this.rtxtCodigoFuenteOpt = new System.Windows.Forms.RichTextBox();
            this.lblCodigoPOpt = new System.Windows.Forms.Label();
            this.rtxtCodigoPOpt = new System.Windows.Forms.RichTextBox();
            this.lblCuadruplosOpt = new System.Windows.Forms.Label();
            this.dgvCuadruplosOpt = new System.Windows.Forms.DataGridView();
            this.colCuaOptGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptObj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptF1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptF2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptOp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCuaOptDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTriplosOpt = new System.Windows.Forms.Label();
            this.dgvTriplosOpt = new System.Windows.Forms.DataGridView();
            this.colTriOptGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOptNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOptObj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOptFte = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOptOp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTriOptDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPageCostosFlujo = new System.Windows.Forms.TabPage();
            this.lblCostosEjecucion = new System.Windows.Forms.Label();
            this.dgvCostosEjecucion = new System.Windows.Forms.DataGridView();
            this.colCostoConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostoAntes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostoDespues = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostoAhorro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostoMejora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostoDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCriteriosMejora = new System.Windows.Forms.Label();
            this.dgvCriteriosMejora = new System.Windows.Forms.DataGridView();
            this.colCritNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCritEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCritDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTablaFlujoDatos = new System.Windows.Forms.Label();
            this.dgvFlujoDatos = new System.Windows.Forms.DataGridView();
            this.colFlujoBloque = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoPred = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoSuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoDef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoUse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlujoOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGrafoCFG = new System.Windows.Forms.Label();
            this.rtxtGrafoCFG = new System.Windows.Forms.RichTextBox();
            this.tabPageCodigoObjeto = new System.Windows.Forms.TabPage();
            this.lblArqObjeto = new System.Windows.Forms.Label();
            this.btnGenerarObjeto = new System.Windows.Forms.Button();
            this.btnExportarAsm = new System.Windows.Forms.Button();
            this.lblDescriptorReg = new System.Windows.Forms.Label();
            this.dgvDescriptorRegistros = new System.Windows.Forms.DataGridView();
            this.colRegNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegTamano = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegRol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegContenido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegUsos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBitacoraReg = new System.Windows.Forms.Label();
            this.dgvBitacoraRegistros = new System.Windows.Forms.DataGridView();
            this.colBitPaso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitOrigen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitContenido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitAccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBitExplicacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEnsambladorX64 = new System.Windows.Forms.Label();
            this.rtxtEnsambladorX64 = new System.Windows.Forms.RichTextBox();
            this.lblResumenObjeto = new System.Windows.Forms.Label();
            this.rtxtResumenObjeto = new System.Windows.Forms.RichTextBox();
            this.tabPageMaquinaMemoria = new System.Windows.Forms.TabPage();
            this.lblInfoEjecutableX64 = new System.Windows.Forms.Label();
            this.btnEjecutarExeX64 = new System.Windows.Forms.Button();
            this.btnAbrirConsolaExeX64 = new System.Windows.Forms.Button();
            this.btnGuardarExeX64 = new System.Windows.Forms.Button();
            this.lblLenguajeMaquinaX64 = new System.Windows.Forms.Label();
            this.dgvLenguajeMaquina = new System.Windows.Forms.DataGridView();
            this.colMaqNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqDir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqEtiq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqAsm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqHex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqBin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaqTam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblConsolaSalidaX64 = new System.Windows.Forms.Label();
            this.rtxtConsolaSalidaX64 = new System.Windows.Forms.RichTextBox();
            this.lblSegmentosMemoriaX64 = new System.Windows.Forms.Label();
            this.dgvSegmentosMemoria = new System.Windows.Forms.DataGridView();
            this.colSegNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSegInicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSegUsado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSegPermisos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSegProposito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAsignacionesMemoriaX64 = new System.Windows.Forms.Label();
            this.dgvAsignacionesMemoria = new System.Windows.Forms.DataGridView();
            this.colMemSimbolo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemAmbito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemSegmento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemUbicacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemDir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemTam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblMapaMemoriaX64 = new System.Windows.Forms.Label();
            this.rtxtResumenMemoriaX64 = new System.Windows.Forms.RichTextBox();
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
            this.tabPageOptimizacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOptimizaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuadruplosOpt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriplosOpt)).BeginInit();
            this.tabPageCostosFlujo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCostosEjecucion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteriosMejora)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlujoDatos)).BeginInit();
            this.tabPageCodigoObjeto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDescriptorRegistros)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBitacoraRegistros)).BeginInit();
            this.tabPageMaquinaMemoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLenguajeMaquina)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegmentosMemoria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignacionesMemoria)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlPrincipal
            // 
            this.tabControlPrincipal.Controls.Add(this.tabPageAnalizador);
            this.tabControlPrincipal.Controls.Add(this.tabPageNotaciones);
            this.tabControlPrincipal.Controls.Add(this.tabPageTriplos);
            this.tabControlPrincipal.Controls.Add(this.tabPageCuadruplos);
            this.tabControlPrincipal.Controls.Add(this.tabPageEsquemaCodigoP);
            this.tabControlPrincipal.Controls.Add(this.tabPageOptimizacion);
            this.tabControlPrincipal.Controls.Add(this.tabPageCostosFlujo);
            this.tabControlPrincipal.Controls.Add(this.tabPageCodigoObjeto);
            this.tabControlPrincipal.Controls.Add(this.tabPageMaquinaMemoria);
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
            this.tabPageAnalizador.Controls.Add(this.btnOptimizacion);
            this.tabPageAnalizador.Controls.Add(this.btnCodigoObjeto);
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
            // btnOptimizacion
            // 
            this.btnOptimizacion.Location = new System.Drawing.Point(1699, 555);
            this.btnOptimizacion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOptimizacion.Name = "btnOptimizacion";
            this.btnOptimizacion.Size = new System.Drawing.Size(140, 85);
            this.btnOptimizacion.TabIndex = 29;
            this.btnOptimizacion.TabStop = false;
            this.btnOptimizacion.Text = "Optimización y Costos";
            this.btnOptimizacion.UseVisualStyleBackColor = true;
            this.btnOptimizacion.Click += new System.EventHandler(this.btnOptimizacion_Click);
            // 
            // btnCodigoObjeto
            // 
            this.btnCodigoObjeto.Location = new System.Drawing.Point(1855, 555);
            this.btnCodigoObjeto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCodigoObjeto.Name = "btnCodigoObjeto";
            this.btnCodigoObjeto.Size = new System.Drawing.Size(135, 85);
            this.btnCodigoObjeto.TabIndex = 30;
            this.btnCodigoObjeto.TabStop = false;
            this.btnCodigoObjeto.Text = "Código Objeto (x64)";
            this.btnCodigoObjeto.UseVisualStyleBackColor = true;
            this.btnCodigoObjeto.Click += new System.EventHandler(this.btnCodigoObjeto_Click);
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
            "Ambos: Fuente + Tokens",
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
            this.lblTablaNotaciones.Size = new System.Drawing.Size(497, 20);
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
            // tabPageOptimizacion
            // 
            this.tabPageOptimizacion.Controls.Add(this.lblFiltroOptimizacion);
            this.tabPageOptimizacion.Controls.Add(this.cmbFiltroOptimizacion);
            this.tabPageOptimizacion.Controls.Add(this.btnEjecutarOptimizacion);
            this.tabPageOptimizacion.Controls.Add(this.btnCargarCodigoOpt);
            this.tabPageOptimizacion.Controls.Add(this.btnExportarOpt);
            this.tabPageOptimizacion.Controls.Add(this.lblLogOptimizaciones);
            this.tabPageOptimizacion.Controls.Add(this.dgvOptimizaciones);
            this.tabPageOptimizacion.Controls.Add(this.lblCodigoFuenteOpt);
            this.tabPageOptimizacion.Controls.Add(this.rtxtCodigoFuenteOpt);
            this.tabPageOptimizacion.Controls.Add(this.lblCodigoPOpt);
            this.tabPageOptimizacion.Controls.Add(this.rtxtCodigoPOpt);
            this.tabPageOptimizacion.Controls.Add(this.lblCuadruplosOpt);
            this.tabPageOptimizacion.Controls.Add(this.dgvCuadruplosOpt);
            this.tabPageOptimizacion.Controls.Add(this.lblTriplosOpt);
            this.tabPageOptimizacion.Controls.Add(this.dgvTriplosOpt);
            this.tabPageOptimizacion.Location = new System.Drawing.Point(4, 29);
            this.tabPageOptimizacion.Name = "tabPageOptimizacion";
            this.tabPageOptimizacion.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOptimizacion.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageOptimizacion.TabIndex = 5;
            this.tabPageOptimizacion.Text = "6. Optimización (Local, Ciclos, Global y Mirilla)";
            this.tabPageOptimizacion.UseVisualStyleBackColor = true;
            // 
            // lblFiltroOptimizacion
            // 
            this.lblFiltroOptimizacion.AutoSize = true;
            this.lblFiltroOptimizacion.Location = new System.Drawing.Point(27, 22);
            this.lblFiltroOptimizacion.Name = "lblFiltroOptimizacion";
            this.lblFiltroOptimizacion.Size = new System.Drawing.Size(204, 20);
            this.lblFiltroOptimizacion.TabIndex = 0;
            this.lblFiltroOptimizacion.Text = "Filtrar Tipo de Optimización:";
            // 
            // cmbFiltroOptimizacion
            // 
            this.cmbFiltroOptimizacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroOptimizacion.FormattingEnabled = true;
            this.cmbFiltroOptimizacion.Items.AddRange(new object[] {
            "Todas las Optimizaciones",
            "Local",
            "Ciclos",
            "Global",
            "Mirilla",
            "Criterio / Seguridad"});
            this.cmbFiltroOptimizacion.Location = new System.Drawing.Point(255, 18);
            this.cmbFiltroOptimizacion.Name = "cmbFiltroOptimizacion";
            this.cmbFiltroOptimizacion.Size = new System.Drawing.Size(300, 28);
            this.cmbFiltroOptimizacion.TabIndex = 1;
            this.cmbFiltroOptimizacion.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroOptimizacion_SelectedIndexChanged);
            // 
            // btnEjecutarOptimizacion
            // 
            this.btnEjecutarOptimizacion.Location = new System.Drawing.Point(575, 14);
            this.btnEjecutarOptimizacion.Name = "btnEjecutarOptimizacion";
            this.btnEjecutarOptimizacion.Size = new System.Drawing.Size(200, 36);
            this.btnEjecutarOptimizacion.TabIndex = 2;
            this.btnEjecutarOptimizacion.Text = "Ejecutar Optimización";
            this.btnEjecutarOptimizacion.UseVisualStyleBackColor = true;
            this.btnEjecutarOptimizacion.Visible = false;
            this.btnEjecutarOptimizacion.Click += new System.EventHandler(this.btnOptimizacion_Click);
            // 
            // btnCargarCodigoOpt
            // 
            this.btnCargarCodigoOpt.Location = new System.Drawing.Point(790, 14);
            this.btnCargarCodigoOpt.Name = "btnCargarCodigoOpt";
            this.btnCargarCodigoOpt.Size = new System.Drawing.Size(290, 36);
            this.btnCargarCodigoOpt.TabIndex = 3;
            this.btnCargarCodigoOpt.Text = "Cargar Código Optimizado al Editor";
            this.btnCargarCodigoOpt.UseVisualStyleBackColor = true;
            this.btnCargarCodigoOpt.Click += new System.EventHandler(this.btnCargarCodigoOpt_Click);
            // 
            // btnExportarOpt
            // 
            this.btnExportarOpt.Location = new System.Drawing.Point(1095, 14);
            this.btnExportarOpt.Name = "btnExportarOpt";
            this.btnExportarOpt.Size = new System.Drawing.Size(270, 36);
            this.btnExportarOpt.TabIndex = 4;
            this.btnExportarOpt.Text = "Guardar Reporte Optimización .TXT";
            this.btnExportarOpt.UseVisualStyleBackColor = true;
            this.btnExportarOpt.Click += new System.EventHandler(this.btnExportarOpt_Click);
            // 
            // lblLogOptimizaciones
            // 
            this.lblLogOptimizaciones.AutoSize = true;
            this.lblLogOptimizaciones.Location = new System.Drawing.Point(27, 60);
            this.lblLogOptimizaciones.Name = "lblLogOptimizaciones";
            this.lblLogOptimizaciones.Size = new System.Drawing.Size(489, 20);
            this.lblLogOptimizaciones.TabIndex = 5;
            this.lblLogOptimizaciones.Text = "Bitácora de Optimizaciones Aplicadas (Local, Ciclos, Global y Mirilla):";
            // 
            // dgvOptimizaciones
            // 
            this.dgvOptimizaciones.AllowUserToAddRows = false;
            this.dgvOptimizaciones.AllowUserToDeleteRows = false;
            this.dgvOptimizaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOptimizaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOptimizaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOptNum,
            this.colOptCat,
            this.colOptTec,
            this.colOptUbic,
            this.colOptAntes,
            this.colOptDespues,
            this.colOptJust});
            this.dgvOptimizaciones.Location = new System.Drawing.Point(27, 86);
            this.dgvOptimizaciones.Name = "dgvOptimizaciones";
            this.dgvOptimizaciones.ReadOnly = true;
            this.dgvOptimizaciones.RowHeadersWidth = 51;
            this.dgvOptimizaciones.Size = new System.Drawing.Size(1140, 480);
            this.dgvOptimizaciones.TabIndex = 6;
            // 
            // colOptNum
            // 
            this.colOptNum.FillWeight = 25F;
            this.colOptNum.HeaderText = "#";
            this.colOptNum.MinimumWidth = 8;
            this.colOptNum.Name = "colOptNum";
            this.colOptNum.ReadOnly = true;
            // 
            // colOptCat
            // 
            this.colOptCat.FillWeight = 55F;
            this.colOptCat.HeaderText = "Tipo";
            this.colOptCat.MinimumWidth = 8;
            this.colOptCat.Name = "colOptCat";
            this.colOptCat.ReadOnly = true;
            // 
            // colOptTec
            // 
            this.colOptTec.FillWeight = 95F;
            this.colOptTec.HeaderText = "Técnica";
            this.colOptTec.MinimumWidth = 8;
            this.colOptTec.Name = "colOptTec";
            this.colOptTec.ReadOnly = true;
            // 
            // colOptUbic
            // 
            this.colOptUbic.FillWeight = 85F;
            this.colOptUbic.HeaderText = "Ubicación";
            this.colOptUbic.MinimumWidth = 8;
            this.colOptUbic.Name = "colOptUbic";
            this.colOptUbic.ReadOnly = true;
            // 
            // colOptAntes
            // 
            this.colOptAntes.HeaderText = "Antes";
            this.colOptAntes.MinimumWidth = 8;
            this.colOptAntes.Name = "colOptAntes";
            this.colOptAntes.ReadOnly = true;
            // 
            // colOptDespues
            // 
            this.colOptDespues.HeaderText = "Después";
            this.colOptDespues.MinimumWidth = 8;
            this.colOptDespues.Name = "colOptDespues";
            this.colOptDespues.ReadOnly = true;
            // 
            // colOptJust
            // 
            this.colOptJust.FillWeight = 140F;
            this.colOptJust.HeaderText = "Justificación";
            this.colOptJust.MinimumWidth = 8;
            this.colOptJust.Name = "colOptJust";
            this.colOptJust.ReadOnly = true;
            // 
            // lblCodigoFuenteOpt
            // 
            this.lblCodigoFuenteOpt.AutoSize = true;
            this.lblCodigoFuenteOpt.Location = new System.Drawing.Point(1190, 60);
            this.lblCodigoFuenteOpt.Name = "lblCodigoFuenteOpt";
            this.lblCodigoFuenteOpt.Size = new System.Drawing.Size(338, 20);
            this.lblCodigoFuenteOpt.TabIndex = 7;
            this.lblCodigoFuenteOpt.Text = "Código Fuente Optimizado (Gramática Válida):";
            // 
            // rtxtCodigoFuenteOpt
            // 
            this.rtxtCodigoFuenteOpt.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtxtCodigoFuenteOpt.Location = new System.Drawing.Point(1190, 86);
            this.rtxtCodigoFuenteOpt.Name = "rtxtCodigoFuenteOpt";
            this.rtxtCodigoFuenteOpt.ReadOnly = true;
            this.rtxtCodigoFuenteOpt.Size = new System.Drawing.Size(385, 480);
            this.rtxtCodigoFuenteOpt.TabIndex = 8;
            this.rtxtCodigoFuenteOpt.Text = "";
            this.rtxtCodigoFuenteOpt.WordWrap = false;
            // 
            // lblCodigoPOpt
            // 
            this.lblCodigoPOpt.AutoSize = true;
            this.lblCodigoPOpt.Location = new System.Drawing.Point(1592, 60);
            this.lblCodigoPOpt.Name = "lblCodigoPOpt";
            this.lblCodigoPOpt.Size = new System.Drawing.Size(214, 20);
            this.lblCodigoPOpt.TabIndex = 9;
            this.lblCodigoPOpt.Text = "Código P Optimizado (Mirilla):";
            // 
            // rtxtCodigoPOpt
            // 
            this.rtxtCodigoPOpt.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtxtCodigoPOpt.Location = new System.Drawing.Point(1592, 86);
            this.rtxtCodigoPOpt.Name = "rtxtCodigoPOpt";
            this.rtxtCodigoPOpt.ReadOnly = true;
            this.rtxtCodigoPOpt.Size = new System.Drawing.Size(385, 480);
            this.rtxtCodigoPOpt.TabIndex = 10;
            this.rtxtCodigoPOpt.Text = "";
            this.rtxtCodigoPOpt.WordWrap = false;
            // 
            // lblCuadruplosOpt
            // 
            this.lblCuadruplosOpt.AutoSize = true;
            this.lblCuadruplosOpt.Location = new System.Drawing.Point(27, 582);
            this.lblCuadruplosOpt.Name = "lblCuadruplosOpt";
            this.lblCuadruplosOpt.Size = new System.Drawing.Size(186, 20);
            this.lblCuadruplosOpt.TabIndex = 11;
            this.lblCuadruplosOpt.Text = "Cuádruplos Optimizados:";
            // 
            // dgvCuadruplosOpt
            // 
            this.dgvCuadruplosOpt.AllowUserToAddRows = false;
            this.dgvCuadruplosOpt.AllowUserToDeleteRows = false;
            this.dgvCuadruplosOpt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuadruplosOpt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuadruplosOpt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCuaOptGrupo,
            this.colCuaOptNum,
            this.colCuaOptObj,
            this.colCuaOptF1,
            this.colCuaOptF2,
            this.colCuaOptOp,
            this.colCuaOptDesc});
            this.dgvCuadruplosOpt.Location = new System.Drawing.Point(27, 608);
            this.dgvCuadruplosOpt.Name = "dgvCuadruplosOpt";
            this.dgvCuadruplosOpt.ReadOnly = true;
            this.dgvCuadruplosOpt.RowHeadersWidth = 51;
            this.dgvCuadruplosOpt.Size = new System.Drawing.Size(965, 560);
            this.dgvCuadruplosOpt.TabIndex = 12;
            // 
            // colCuaOptGrupo
            // 
            this.colCuaOptGrupo.FillWeight = 75F;
            this.colCuaOptGrupo.HeaderText = "Tabla";
            this.colCuaOptGrupo.MinimumWidth = 8;
            this.colCuaOptGrupo.Name = "colCuaOptGrupo";
            this.colCuaOptGrupo.ReadOnly = true;
            // 
            // colCuaOptNum
            // 
            this.colCuaOptNum.FillWeight = 30F;
            this.colCuaOptNum.HeaderText = "#";
            this.colCuaOptNum.MinimumWidth = 8;
            this.colCuaOptNum.Name = "colCuaOptNum";
            this.colCuaOptNum.ReadOnly = true;
            // 
            // colCuaOptObj
            // 
            this.colCuaOptObj.FillWeight = 60F;
            this.colCuaOptObj.HeaderText = "Objeto";
            this.colCuaOptObj.MinimumWidth = 8;
            this.colCuaOptObj.Name = "colCuaOptObj";
            this.colCuaOptObj.ReadOnly = true;
            // 
            // colCuaOptF1
            // 
            this.colCuaOptF1.FillWeight = 65F;
            this.colCuaOptF1.HeaderText = "Fuente 1";
            this.colCuaOptF1.MinimumWidth = 8;
            this.colCuaOptF1.Name = "colCuaOptF1";
            this.colCuaOptF1.ReadOnly = true;
            // 
            // colCuaOptF2
            // 
            this.colCuaOptF2.FillWeight = 65F;
            this.colCuaOptF2.HeaderText = "Fuente 2";
            this.colCuaOptF2.MinimumWidth = 8;
            this.colCuaOptF2.Name = "colCuaOptF2";
            this.colCuaOptF2.ReadOnly = true;
            // 
            // colCuaOptOp
            // 
            this.colCuaOptOp.FillWeight = 45F;
            this.colCuaOptOp.HeaderText = "Op.";
            this.colCuaOptOp.MinimumWidth = 8;
            this.colCuaOptOp.Name = "colCuaOptOp";
            this.colCuaOptOp.ReadOnly = true;
            // 
            // colCuaOptDesc
            // 
            this.colCuaOptDesc.FillWeight = 140F;
            this.colCuaOptDesc.HeaderText = "Descripción";
            this.colCuaOptDesc.MinimumWidth = 8;
            this.colCuaOptDesc.Name = "colCuaOptDesc";
            this.colCuaOptDesc.ReadOnly = true;
            // 
            // lblTriplosOpt
            // 
            this.lblTriplosOpt.AutoSize = true;
            this.lblTriplosOpt.Location = new System.Drawing.Point(1012, 582);
            this.lblTriplosOpt.Name = "lblTriplosOpt";
            this.lblTriplosOpt.Size = new System.Drawing.Size(151, 20);
            this.lblTriplosOpt.TabIndex = 13;
            this.lblTriplosOpt.Text = "Triplos Optimizados:";
            // 
            // dgvTriplosOpt
            // 
            this.dgvTriplosOpt.AllowUserToAddRows = false;
            this.dgvTriplosOpt.AllowUserToDeleteRows = false;
            this.dgvTriplosOpt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTriplosOpt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTriplosOpt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTriOptGrupo,
            this.colTriOptNum,
            this.colTriOptObj,
            this.colTriOptFte,
            this.colTriOptOp,
            this.colTriOptDesc});
            this.dgvTriplosOpt.Location = new System.Drawing.Point(1012, 608);
            this.dgvTriplosOpt.Name = "dgvTriplosOpt";
            this.dgvTriplosOpt.ReadOnly = true;
            this.dgvTriplosOpt.RowHeadersWidth = 51;
            this.dgvTriplosOpt.Size = new System.Drawing.Size(965, 560);
            this.dgvTriplosOpt.TabIndex = 14;
            // 
            // colTriOptGrupo
            // 
            this.colTriOptGrupo.FillWeight = 75F;
            this.colTriOptGrupo.HeaderText = "Tabla";
            this.colTriOptGrupo.MinimumWidth = 8;
            this.colTriOptGrupo.Name = "colTriOptGrupo";
            this.colTriOptGrupo.ReadOnly = true;
            // 
            // colTriOptNum
            // 
            this.colTriOptNum.FillWeight = 30F;
            this.colTriOptNum.HeaderText = "#";
            this.colTriOptNum.MinimumWidth = 8;
            this.colTriOptNum.Name = "colTriOptNum";
            this.colTriOptNum.ReadOnly = true;
            // 
            // colTriOptObj
            // 
            this.colTriOptObj.FillWeight = 65F;
            this.colTriOptObj.HeaderText = "Objeto";
            this.colTriOptObj.MinimumWidth = 8;
            this.colTriOptObj.Name = "colTriOptObj";
            this.colTriOptObj.ReadOnly = true;
            // 
            // colTriOptFte
            // 
            this.colTriOptFte.FillWeight = 75F;
            this.colTriOptFte.HeaderText = "Fuente";
            this.colTriOptFte.MinimumWidth = 8;
            this.colTriOptFte.Name = "colTriOptFte";
            this.colTriOptFte.ReadOnly = true;
            // 
            // colTriOptOp
            // 
            this.colTriOptOp.FillWeight = 50F;
            this.colTriOptOp.HeaderText = "Op.";
            this.colTriOptOp.MinimumWidth = 8;
            this.colTriOptOp.Name = "colTriOptOp";
            this.colTriOptOp.ReadOnly = true;
            // 
            // colTriOptDesc
            // 
            this.colTriOptDesc.FillWeight = 145F;
            this.colTriOptDesc.HeaderText = "Descripción";
            this.colTriOptDesc.MinimumWidth = 8;
            this.colTriOptDesc.Name = "colTriOptDesc";
            this.colTriOptDesc.ReadOnly = true;
            // 
            // tabPageCostosFlujo
            // 
            this.tabPageCostosFlujo.Controls.Add(this.lblCostosEjecucion);
            this.tabPageCostosFlujo.Controls.Add(this.dgvCostosEjecucion);
            this.tabPageCostosFlujo.Controls.Add(this.lblCriteriosMejora);
            this.tabPageCostosFlujo.Controls.Add(this.dgvCriteriosMejora);
            this.tabPageCostosFlujo.Controls.Add(this.lblTablaFlujoDatos);
            this.tabPageCostosFlujo.Controls.Add(this.dgvFlujoDatos);
            this.tabPageCostosFlujo.Controls.Add(this.lblGrafoCFG);
            this.tabPageCostosFlujo.Controls.Add(this.rtxtGrafoCFG);
            this.tabPageCostosFlujo.Location = new System.Drawing.Point(4, 29);
            this.tabPageCostosFlujo.Name = "tabPageCostosFlujo";
            this.tabPageCostosFlujo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCostosFlujo.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageCostosFlujo.TabIndex = 6;
            this.tabPageCostosFlujo.Text = "7. Costos y Flujo de Datos";
            this.tabPageCostosFlujo.UseVisualStyleBackColor = true;
            // 
            // lblCostosEjecucion
            // 
            this.lblCostosEjecucion.AutoSize = true;
            this.lblCostosEjecucion.Location = new System.Drawing.Point(27, 16);
            this.lblCostosEjecucion.Name = "lblCostosEjecucion";
            this.lblCostosEjecucion.Size = new System.Drawing.Size(553, 20);
            this.lblCostosEjecucion.TabIndex = 0;
            this.lblCostosEjecucion.Text = "Costos de Ejecución (Memoria, Registros, Pilas y Ciclos - Antes vs. Después):";
            // 
            // dgvCostosEjecucion
            // 
            this.dgvCostosEjecucion.AllowUserToAddRows = false;
            this.dgvCostosEjecucion.AllowUserToDeleteRows = false;
            this.dgvCostosEjecucion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCostosEjecucion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCostosEjecucion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCostoConcepto,
            this.colCostoAntes,
            this.colCostoDespues,
            this.colCostoAhorro,
            this.colCostoMejora,
            this.colCostoDetalle});
            this.dgvCostosEjecucion.Location = new System.Drawing.Point(27, 42);
            this.dgvCostosEjecucion.Name = "dgvCostosEjecucion";
            this.dgvCostosEjecucion.ReadOnly = true;
            this.dgvCostosEjecucion.RowHeadersWidth = 51;
            this.dgvCostosEjecucion.Size = new System.Drawing.Size(1050, 410);
            this.dgvCostosEjecucion.TabIndex = 1;
            // 
            // colCostoConcepto
            // 
            this.colCostoConcepto.FillWeight = 115F;
            this.colCostoConcepto.HeaderText = "Métrica / Recurso";
            this.colCostoConcepto.MinimumWidth = 8;
            this.colCostoConcepto.Name = "colCostoConcepto";
            this.colCostoConcepto.ReadOnly = true;
            // 
            // colCostoAntes
            // 
            this.colCostoAntes.FillWeight = 45F;
            this.colCostoAntes.HeaderText = "Antes";
            this.colCostoAntes.MinimumWidth = 8;
            this.colCostoAntes.Name = "colCostoAntes";
            this.colCostoAntes.ReadOnly = true;
            // 
            // colCostoDespues
            // 
            this.colCostoDespues.FillWeight = 45F;
            this.colCostoDespues.HeaderText = "Después";
            this.colCostoDespues.MinimumWidth = 8;
            this.colCostoDespues.Name = "colCostoDespues";
            this.colCostoDespues.ReadOnly = true;
            // 
            // colCostoAhorro
            // 
            this.colCostoAhorro.FillWeight = 45F;
            this.colCostoAhorro.HeaderText = "Ahorro";
            this.colCostoAhorro.MinimumWidth = 8;
            this.colCostoAhorro.Name = "colCostoAhorro";
            this.colCostoAhorro.ReadOnly = true;
            // 
            // colCostoMejora
            // 
            this.colCostoMejora.FillWeight = 50F;
            this.colCostoMejora.HeaderText = "% Mejora";
            this.colCostoMejora.MinimumWidth = 8;
            this.colCostoMejora.Name = "colCostoMejora";
            this.colCostoMejora.ReadOnly = true;
            // 
            // colCostoDetalle
            // 
            this.colCostoDetalle.FillWeight = 160F;
            this.colCostoDetalle.HeaderText = "Detalle del Cálculo";
            this.colCostoDetalle.MinimumWidth = 8;
            this.colCostoDetalle.Name = "colCostoDetalle";
            this.colCostoDetalle.ReadOnly = true;
            // 
            // lblCriteriosMejora
            // 
            this.lblCriteriosMejora.AutoSize = true;
            this.lblCriteriosMejora.Location = new System.Drawing.Point(1100, 16);
            this.lblCriteriosMejora.Name = "lblCriteriosMejora";
            this.lblCriteriosMejora.Size = new System.Drawing.Size(405, 20);
            this.lblCriteriosMejora.TabIndex = 2;
            this.lblCriteriosMejora.Text = "Criterios para Mejorar el Código y Prevención de Errores:";
            // 
            // dgvCriteriosMejora
            // 
            this.dgvCriteriosMejora.AllowUserToAddRows = false;
            this.dgvCriteriosMejora.AllowUserToDeleteRows = false;
            this.dgvCriteriosMejora.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCriteriosMejora.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCriteriosMejora.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCritNombre,
            this.colCritEstado,
            this.colCritDetalle});
            this.dgvCriteriosMejora.Location = new System.Drawing.Point(1100, 42);
            this.dgvCriteriosMejora.Name = "dgvCriteriosMejora";
            this.dgvCriteriosMejora.ReadOnly = true;
            this.dgvCriteriosMejora.RowHeadersWidth = 51;
            this.dgvCriteriosMejora.Size = new System.Drawing.Size(877, 410);
            this.dgvCriteriosMejora.TabIndex = 3;
            // 
            // colCritNombre
            // 
            this.colCritNombre.FillWeight = 95F;
            this.colCritNombre.HeaderText = "Criterio";
            this.colCritNombre.MinimumWidth = 8;
            this.colCritNombre.Name = "colCritNombre";
            this.colCritNombre.ReadOnly = true;
            // 
            // colCritEstado
            // 
            this.colCritEstado.FillWeight = 60F;
            this.colCritEstado.HeaderText = "Estado";
            this.colCritEstado.MinimumWidth = 8;
            this.colCritEstado.Name = "colCritEstado";
            this.colCritEstado.ReadOnly = true;
            // 
            // colCritDetalle
            // 
            this.colCritDetalle.FillWeight = 180F;
            this.colCritDetalle.HeaderText = "Verificación en el Programa";
            this.colCritDetalle.MinimumWidth = 8;
            this.colCritDetalle.Name = "colCritDetalle";
            this.colCritDetalle.ReadOnly = true;
            // 
            // lblTablaFlujoDatos
            // 
            this.lblTablaFlujoDatos.AutoSize = true;
            this.lblTablaFlujoDatos.Location = new System.Drawing.Point(27, 472);
            this.lblTablaFlujoDatos.Name = "lblTablaFlujoDatos";
            this.lblTablaFlujoDatos.Size = new System.Drawing.Size(680, 20);
            this.lblTablaFlujoDatos.TabIndex = 4;
            this.lblTablaFlujoDatos.Text = "Herramientas para el Análisis del Flujo de Datos (Bloques Básicos, CFG, DEF, USE," +
    " IN y OUT):";
            // 
            // dgvFlujoDatos
            // 
            this.dgvFlujoDatos.AllowUserToAddRows = false;
            this.dgvFlujoDatos.AllowUserToDeleteRows = false;
            this.dgvFlujoDatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlujoDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFlujoDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFlujoBloque,
            this.colFlujoGrupo,
            this.colFlujoPred,
            this.colFlujoSuc,
            this.colFlujoDef,
            this.colFlujoUse,
            this.colFlujoIn,
            this.colFlujoOut});
            this.dgvFlujoDatos.Location = new System.Drawing.Point(27, 498);
            this.dgvFlujoDatos.Name = "dgvFlujoDatos";
            this.dgvFlujoDatos.ReadOnly = true;
            this.dgvFlujoDatos.RowHeadersWidth = 51;
            this.dgvFlujoDatos.Size = new System.Drawing.Size(1140, 670);
            this.dgvFlujoDatos.TabIndex = 5;
            // 
            // colFlujoBloque
            // 
            this.colFlujoBloque.FillWeight = 40F;
            this.colFlujoBloque.HeaderText = "Bloque";
            this.colFlujoBloque.MinimumWidth = 8;
            this.colFlujoBloque.Name = "colFlujoBloque";
            this.colFlujoBloque.ReadOnly = true;
            // 
            // colFlujoGrupo
            // 
            this.colFlujoGrupo.FillWeight = 95F;
            this.colFlujoGrupo.HeaderText = "Tabla / Rango";
            this.colFlujoGrupo.MinimumWidth = 8;
            this.colFlujoGrupo.Name = "colFlujoGrupo";
            this.colFlujoGrupo.ReadOnly = true;
            // 
            // colFlujoPred
            // 
            this.colFlujoPred.FillWeight = 55F;
            this.colFlujoPred.HeaderText = "Pred.";
            this.colFlujoPred.MinimumWidth = 8;
            this.colFlujoPred.Name = "colFlujoPred";
            this.colFlujoPred.ReadOnly = true;
            // 
            // colFlujoSuc
            // 
            this.colFlujoSuc.FillWeight = 55F;
            this.colFlujoSuc.HeaderText = "Suc.";
            this.colFlujoSuc.MinimumWidth = 8;
            this.colFlujoSuc.Name = "colFlujoSuc";
            this.colFlujoSuc.ReadOnly = true;
            // 
            // colFlujoDef
            // 
            this.colFlujoDef.FillWeight = 75F;
            this.colFlujoDef.HeaderText = "DEF";
            this.colFlujoDef.MinimumWidth = 8;
            this.colFlujoDef.Name = "colFlujoDef";
            this.colFlujoDef.ReadOnly = true;
            // 
            // colFlujoUse
            // 
            this.colFlujoUse.FillWeight = 75F;
            this.colFlujoUse.HeaderText = "USE";
            this.colFlujoUse.MinimumWidth = 8;
            this.colFlujoUse.Name = "colFlujoUse";
            this.colFlujoUse.ReadOnly = true;
            // 
            // colFlujoIn
            // 
            this.colFlujoIn.FillWeight = 80F;
            this.colFlujoIn.HeaderText = "IN (Vivas)";
            this.colFlujoIn.MinimumWidth = 8;
            this.colFlujoIn.Name = "colFlujoIn";
            this.colFlujoIn.ReadOnly = true;
            // 
            // colFlujoOut
            // 
            this.colFlujoOut.FillWeight = 80F;
            this.colFlujoOut.HeaderText = "OUT (Vivas)";
            this.colFlujoOut.MinimumWidth = 8;
            this.colFlujoOut.Name = "colFlujoOut";
            this.colFlujoOut.ReadOnly = true;
            // 
            // lblGrafoCFG
            // 
            this.lblGrafoCFG.AutoSize = true;
            this.lblGrafoCFG.Location = new System.Drawing.Point(1190, 472);
            this.lblGrafoCFG.Name = "lblGrafoCFG";
            this.lblGrafoCFG.Size = new System.Drawing.Size(434, 20);
            this.lblGrafoCFG.TabIndex = 6;
            this.lblGrafoCFG.Text = "Grafo de Flujo de Control (CFG) y Ecuaciones de Punto Fijo:";
            // 
            // rtxtGrafoCFG
            // 
            this.rtxtGrafoCFG.Font = new System.Drawing.Font("Consolas", 9.8F);
            this.rtxtGrafoCFG.Location = new System.Drawing.Point(1190, 498);
            this.rtxtGrafoCFG.Name = "rtxtGrafoCFG";
            this.rtxtGrafoCFG.ReadOnly = true;
            this.rtxtGrafoCFG.Size = new System.Drawing.Size(787, 670);
            this.rtxtGrafoCFG.TabIndex = 7;
            this.rtxtGrafoCFG.Text = "";
            this.rtxtGrafoCFG.WordWrap = false;
            // 
            // tabPageCodigoObjeto
            // 
            this.tabPageCodigoObjeto.Controls.Add(this.lblArqObjeto);
            this.tabPageCodigoObjeto.Controls.Add(this.btnGenerarObjeto);
            this.tabPageCodigoObjeto.Controls.Add(this.btnExportarAsm);
            this.tabPageCodigoObjeto.Controls.Add(this.lblDescriptorReg);
            this.tabPageCodigoObjeto.Controls.Add(this.dgvDescriptorRegistros);
            this.tabPageCodigoObjeto.Controls.Add(this.lblBitacoraReg);
            this.tabPageCodigoObjeto.Controls.Add(this.dgvBitacoraRegistros);
            this.tabPageCodigoObjeto.Controls.Add(this.lblEnsambladorX64);
            this.tabPageCodigoObjeto.Controls.Add(this.rtxtEnsambladorX64);
            this.tabPageCodigoObjeto.Controls.Add(this.lblResumenObjeto);
            this.tabPageCodigoObjeto.Controls.Add(this.rtxtResumenObjeto);
            this.tabPageCodigoObjeto.Location = new System.Drawing.Point(4, 29);
            this.tabPageCodigoObjeto.Name = "tabPageCodigoObjeto";
            this.tabPageCodigoObjeto.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCodigoObjeto.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageCodigoObjeto.TabIndex = 7;
            this.tabPageCodigoObjeto.Text = "8. Código Objeto (x64)";
            this.tabPageCodigoObjeto.UseVisualStyleBackColor = true;
            // 
            // lblArqObjeto
            // 
            this.lblArqObjeto.AutoSize = true;
            this.lblArqObjeto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArqObjeto.Location = new System.Drawing.Point(27, 20);
            this.lblArqObjeto.Name = "lblArqObjeto";
            this.lblArqObjeto.Size = new System.Drawing.Size(570, 20);
            this.lblArqObjeto.TabIndex = 0;
            this.lblArqObjeto.Text = "Arquitectura destino: x86-64 (Windows 11 - 64 bits | ABI Microsoft x64)";
            // 
            // btnGenerarObjeto
            // 
            this.btnGenerarObjeto.Location = new System.Drawing.Point(1480, 12);
            this.btnGenerarObjeto.Name = "btnGenerarObjeto";
            this.btnGenerarObjeto.Size = new System.Drawing.Size(230, 34);
            this.btnGenerarObjeto.TabIndex = 1;
            this.btnGenerarObjeto.Text = "Generar Código Objeto (x64)";
            this.btnGenerarObjeto.UseVisualStyleBackColor = true;
            this.btnGenerarObjeto.Click += new System.EventHandler(this.btnCodigoObjeto_Click);
            // 
            // btnExportarAsm
            // 
            this.btnExportarAsm.Location = new System.Drawing.Point(1725, 12);
            this.btnExportarAsm.Name = "btnExportarAsm";
            this.btnExportarAsm.Size = new System.Drawing.Size(250, 34);
            this.btnExportarAsm.TabIndex = 2;
            this.btnExportarAsm.Text = "Exportar Ensamblador (.ASM)";
            this.btnExportarAsm.UseVisualStyleBackColor = true;
            this.btnExportarAsm.Click += new System.EventHandler(this.btnExportarAsm_Click);
            // 
            // lblDescriptorReg
            // 
            this.lblDescriptorReg.AutoSize = true;
            this.lblDescriptorReg.Location = new System.Drawing.Point(27, 58);
            this.lblDescriptorReg.Name = "lblDescriptorReg";
            this.lblDescriptorReg.Size = new System.Drawing.Size(440, 20);
            this.lblDescriptorReg.TabIndex = 3;
            this.lblDescriptorReg.Text = "Registros x86-64 (Descriptor de Registros de la CPU de 64 bits):";
            // 
            // dgvDescriptorRegistros
            // 
            this.dgvDescriptorRegistros.AllowUserToAddRows = false;
            this.dgvDescriptorRegistros.AllowUserToDeleteRows = false;
            this.dgvDescriptorRegistros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDescriptorRegistros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDescriptorRegistros.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegNombre,
            this.colRegTamano,
            this.colRegRol,
            this.colRegContenido,
            this.colRegEstado,
            this.colRegUsos});
            this.dgvDescriptorRegistros.Location = new System.Drawing.Point(27, 84);
            this.dgvDescriptorRegistros.Name = "dgvDescriptorRegistros";
            this.dgvDescriptorRegistros.ReadOnly = true;
            this.dgvDescriptorRegistros.RowHeadersWidth = 51;
            this.dgvDescriptorRegistros.Size = new System.Drawing.Size(960, 445);
            this.dgvDescriptorRegistros.TabIndex = 4;
            // 
            // colRegNombre
            // 
            this.colRegNombre.FillWeight = 45F;
            this.colRegNombre.HeaderText = "Registro";
            this.colRegNombre.MinimumWidth = 8;
            this.colRegNombre.Name = "colRegNombre";
            this.colRegNombre.ReadOnly = true;
            // 
            // colRegTamano
            // 
            this.colRegTamano.FillWeight = 55F;
            this.colRegTamano.HeaderText = "Tamaño";
            this.colRegTamano.MinimumWidth = 8;
            this.colRegTamano.Name = "colRegTamano";
            this.colRegTamano.ReadOnly = true;
            // 
            // colRegRol
            // 
            this.colRegRol.FillWeight = 160F;
            this.colRegRol.HeaderText = "Rol en Windows x64";
            this.colRegRol.MinimumWidth = 8;
            this.colRegRol.Name = "colRegRol";
            this.colRegRol.ReadOnly = true;
            // 
            // colRegContenido
            // 
            this.colRegContenido.FillWeight = 70F;
            this.colRegContenido.HeaderText = "Contenido";
            this.colRegContenido.MinimumWidth = 8;
            this.colRegContenido.Name = "colRegContenido";
            this.colRegContenido.ReadOnly = true;
            // 
            // colRegEstado
            // 
            this.colRegEstado.FillWeight = 65F;
            this.colRegEstado.HeaderText = "Estado";
            this.colRegEstado.MinimumWidth = 8;
            this.colRegEstado.Name = "colRegEstado";
            this.colRegEstado.ReadOnly = true;
            // 
            // colRegUsos
            // 
            this.colRegUsos.FillWeight = 35F;
            this.colRegUsos.HeaderText = "Usos";
            this.colRegUsos.MinimumWidth = 8;
            this.colRegUsos.Name = "colRegUsos";
            this.colRegUsos.ReadOnly = true;
            // 
            // lblBitacoraReg
            // 
            this.lblBitacoraReg.AutoSize = true;
            this.lblBitacoraReg.Location = new System.Drawing.Point(27, 545);
            this.lblBitacoraReg.Name = "lblBitacoraReg";
            this.lblBitacoraReg.Size = new System.Drawing.Size(510, 20);
            this.lblBitacoraReg.TabIndex = 5;
            this.lblBitacoraReg.Text = "Bitácora de Asignación de Registros (Reutilización, Asignación y Spill):";
            // 
            // dgvBitacoraRegistros
            // 
            this.dgvBitacoraRegistros.AllowUserToAddRows = false;
            this.dgvBitacoraRegistros.AllowUserToDeleteRows = false;
            this.dgvBitacoraRegistros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBitacoraRegistros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBitacoraRegistros.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBitPaso,
            this.colBitOrigen,
            this.colBitRegistro,
            this.colBitContenido,
            this.colBitAccion,
            this.colBitExplicacion});
            this.dgvBitacoraRegistros.Location = new System.Drawing.Point(27, 571);
            this.dgvBitacoraRegistros.Name = "dgvBitacoraRegistros";
            this.dgvBitacoraRegistros.ReadOnly = true;
            this.dgvBitacoraRegistros.RowHeadersWidth = 51;
            this.dgvBitacoraRegistros.Size = new System.Drawing.Size(960, 600);
            this.dgvBitacoraRegistros.TabIndex = 6;
            // 
            // colBitPaso
            // 
            this.colBitPaso.FillWeight = 30F;
            this.colBitPaso.HeaderText = "Paso";
            this.colBitPaso.MinimumWidth = 8;
            this.colBitPaso.Name = "colBitPaso";
            this.colBitPaso.ReadOnly = true;
            // 
            // colBitOrigen
            // 
            this.colBitOrigen.FillWeight = 95F;
            this.colBitOrigen.HeaderText = "Instrucción Origen";
            this.colBitOrigen.MinimumWidth = 8;
            this.colBitOrigen.Name = "colBitOrigen";
            this.colBitOrigen.ReadOnly = true;
            // 
            // colBitRegistro
            // 
            this.colBitRegistro.FillWeight = 45F;
            this.colBitRegistro.HeaderText = "Registro";
            this.colBitRegistro.MinimumWidth = 8;
            this.colBitRegistro.Name = "colBitRegistro";
            this.colBitRegistro.ReadOnly = true;
            // 
            // colBitContenido
            // 
            this.colBitContenido.FillWeight = 55F;
            this.colBitContenido.HeaderText = "Dato";
            this.colBitContenido.MinimumWidth = 8;
            this.colBitContenido.Name = "colBitContenido";
            this.colBitContenido.ReadOnly = true;
            // 
            // colBitAccion
            // 
            this.colBitAccion.FillWeight = 75F;
            this.colBitAccion.HeaderText = "Acción";
            this.colBitAccion.MinimumWidth = 8;
            this.colBitAccion.Name = "colBitAccion";
            this.colBitAccion.ReadOnly = true;
            // 
            // colBitExplicacion
            // 
            this.colBitExplicacion.FillWeight = 160F;
            this.colBitExplicacion.HeaderText = "Explicación";
            this.colBitExplicacion.MinimumWidth = 8;
            this.colBitExplicacion.Name = "colBitExplicacion";
            this.colBitExplicacion.ReadOnly = true;
            // 
            // lblEnsambladorX64
            // 
            this.lblEnsambladorX64.AutoSize = true;
            this.lblEnsambladorX64.Location = new System.Drawing.Point(1010, 58);
            this.lblEnsambladorX64.Name = "lblEnsambladorX64";
            this.lblEnsambladorX64.Size = new System.Drawing.Size(445, 20);
            this.lblEnsambladorX64.TabIndex = 7;
            this.lblEnsambladorX64.Text = "Lenguaje Ensamblador Generado (x86-64 Intel / MASM64 Windows 11):";
            // 
            // rtxtEnsambladorX64
            // 
            this.rtxtEnsambladorX64.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtxtEnsambladorX64.Location = new System.Drawing.Point(1010, 84);
            this.rtxtEnsambladorX64.Name = "rtxtEnsambladorX64";
            this.rtxtEnsambladorX64.ReadOnly = true;
            this.rtxtEnsambladorX64.Size = new System.Drawing.Size(965, 760);
            this.rtxtEnsambladorX64.TabIndex = 8;
            this.rtxtEnsambladorX64.Text = "";
            this.rtxtEnsambladorX64.WordWrap = false;
            // 
            // lblResumenObjeto
            // 
            this.lblResumenObjeto.AutoSize = true;
            this.lblResumenObjeto.Location = new System.Drawing.Point(1010, 860);
            this.lblResumenObjeto.Name = "lblResumenObjeto";
            this.lblResumenObjeto.Size = new System.Drawing.Size(420, 20);
            this.lblResumenObjeto.TabIndex = 9;
            this.lblResumenObjeto.Text = "Descriptor de Direcciones y Resumen de Asignación de Registros:";
            // 
            // rtxtResumenObjeto
            // 
            this.rtxtResumenObjeto.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.rtxtResumenObjeto.Location = new System.Drawing.Point(1010, 886);
            this.rtxtResumenObjeto.Name = "rtxtResumenObjeto";
            this.rtxtResumenObjeto.ReadOnly = true;
            this.rtxtResumenObjeto.Size = new System.Drawing.Size(965, 285);
            this.rtxtResumenObjeto.TabIndex = 10;
            this.rtxtResumenObjeto.Text = "";
            this.rtxtResumenObjeto.WordWrap = false;
            // 
            // tabPageMaquinaMemoria
            // 
            this.tabPageMaquinaMemoria.Controls.Add(this.lblInfoEjecutableX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.btnEjecutarExeX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.btnAbrirConsolaExeX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.btnGuardarExeX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.lblLenguajeMaquinaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.dgvLenguajeMaquina);
            this.tabPageMaquinaMemoria.Controls.Add(this.lblConsolaSalidaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.rtxtConsolaSalidaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.lblSegmentosMemoriaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.dgvSegmentosMemoria);
            this.tabPageMaquinaMemoria.Controls.Add(this.lblAsignacionesMemoriaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.dgvAsignacionesMemoria);
            this.tabPageMaquinaMemoria.Controls.Add(this.lblMapaMemoriaX64);
            this.tabPageMaquinaMemoria.Controls.Add(this.rtxtResumenMemoriaX64);
            this.tabPageMaquinaMemoria.Location = new System.Drawing.Point(4, 29);
            this.tabPageMaquinaMemoria.Name = "tabPageMaquinaMemoria";
            this.tabPageMaquinaMemoria.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMaquinaMemoria.Size = new System.Drawing.Size(2011, 1207);
            this.tabPageMaquinaMemoria.TabIndex = 8;
            this.tabPageMaquinaMemoria.Text = "9. Lenguaje Máquina y Memoria x64";
            this.tabPageMaquinaMemoria.UseVisualStyleBackColor = true;
            // 
            // lblInfoEjecutableX64
            // 
            this.lblInfoEjecutableX64.AutoSize = true;
            this.lblInfoEjecutableX64.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoEjecutableX64.Location = new System.Drawing.Point(27, 20);
            this.lblInfoEjecutableX64.Name = "lblInfoEjecutableX64";
            this.lblInfoEjecutableX64.Size = new System.Drawing.Size(560, 20);
            this.lblInfoEjecutableX64.TabIndex = 0;
            this.lblInfoEjecutableX64.Text = "Ejecutable Nativo: PE32+ x86-64 (Windows 11 - 64 bits | kernel32.dll)";
            // 
            // btnEjecutarExeX64
            // 
            this.btnEjecutarExeX64.Location = new System.Drawing.Point(1150, 12);
            this.btnEjecutarExeX64.Name = "btnEjecutarExeX64";
            this.btnEjecutarExeX64.Size = new System.Drawing.Size(250, 34);
            this.btnEjecutarExeX64.TabIndex = 1;
            this.btnEjecutarExeX64.Text = "Ejecutar .EXE (Consola Integrada)";
            this.btnEjecutarExeX64.UseVisualStyleBackColor = true;
            this.btnEjecutarExeX64.Click += new System.EventHandler(this.btnEjecutarExeX64_Click);
            // 
            // btnAbrirConsolaExeX64
            // 
            this.btnAbrirConsolaExeX64.Location = new System.Drawing.Point(1415, 12);
            this.btnAbrirConsolaExeX64.Name = "btnAbrirConsolaExeX64";
            this.btnAbrirConsolaExeX64.Size = new System.Drawing.Size(265, 34);
            this.btnAbrirConsolaExeX64.TabIndex = 2;
            this.btnAbrirConsolaExeX64.Text = "Abrir .EXE en Consola Windows";
            this.btnAbrirConsolaExeX64.UseVisualStyleBackColor = true;
            this.btnAbrirConsolaExeX64.Click += new System.EventHandler(this.btnAbrirConsolaExeX64_Click);
            // 
            // btnGuardarExeX64
            // 
            this.btnGuardarExeX64.Location = new System.Drawing.Point(1695, 12);
            this.btnGuardarExeX64.Name = "btnGuardarExeX64";
            this.btnGuardarExeX64.Size = new System.Drawing.Size(280, 34);
            this.btnGuardarExeX64.TabIndex = 3;
            this.btnGuardarExeX64.Text = "Guardar Ejecutable (.EXE 64 bits)";
            this.btnGuardarExeX64.UseVisualStyleBackColor = true;
            this.btnGuardarExeX64.Click += new System.EventHandler(this.btnGuardarExeX64_Click);
            // 
            // lblLenguajeMaquinaX64
            // 
            this.lblLenguajeMaquinaX64.AutoSize = true;
            this.lblLenguajeMaquinaX64.Location = new System.Drawing.Point(27, 58);
            this.lblLenguajeMaquinaX64.Name = "lblLenguajeMaquinaX64";
            this.lblLenguajeMaquinaX64.Size = new System.Drawing.Size(610, 20);
            this.lblLenguajeMaquinaX64.TabIndex = 4;
            this.lblLenguajeMaquinaX64.Text = "Lenguaje Máquina x86-64 (Dirección Virtual, Ensamblador, Hexadecimal y Binario):";
            // 
            // dgvLenguajeMaquina
            // 
            this.dgvLenguajeMaquina.AllowUserToAddRows = false;
            this.dgvLenguajeMaquina.AllowUserToDeleteRows = false;
            this.dgvLenguajeMaquina.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLenguajeMaquina.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLenguajeMaquina.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaqNum,
            this.colMaqDir,
            this.colMaqEtiq,
            this.colMaqAsm,
            this.colMaqHex,
            this.colMaqBin,
            this.colMaqTam});
            this.dgvLenguajeMaquina.Location = new System.Drawing.Point(27, 84);
            this.dgvLenguajeMaquina.Name = "dgvLenguajeMaquina";
            this.dgvLenguajeMaquina.ReadOnly = true;
            this.dgvLenguajeMaquina.RowHeadersWidth = 51;
            this.dgvLenguajeMaquina.Size = new System.Drawing.Size(1040, 660);
            this.dgvLenguajeMaquina.TabIndex = 5;
            // 
            // colMaqNum
            // 
            this.colMaqNum.FillWeight = 25F;
            this.colMaqNum.HeaderText = "#";
            this.colMaqNum.MinimumWidth = 8;
            this.colMaqNum.Name = "colMaqNum";
            this.colMaqNum.ReadOnly = true;
            // 
            // colMaqDir
            // 
            this.colMaqDir.FillWeight = 85F;
            this.colMaqDir.HeaderText = "Dirección Virtual";
            this.colMaqDir.MinimumWidth = 8;
            this.colMaqDir.Name = "colMaqDir";
            this.colMaqDir.ReadOnly = true;
            // 
            // colMaqEtiq
            // 
            this.colMaqEtiq.FillWeight = 65F;
            this.colMaqEtiq.HeaderText = "Etiqueta";
            this.colMaqEtiq.MinimumWidth = 8;
            this.colMaqEtiq.Name = "colMaqEtiq";
            this.colMaqEtiq.ReadOnly = true;
            // 
            // colMaqAsm
            // 
            this.colMaqAsm.FillWeight = 135F;
            this.colMaqAsm.HeaderText = "Ensamblador x86-64";
            this.colMaqAsm.MinimumWidth = 8;
            this.colMaqAsm.Name = "colMaqAsm";
            this.colMaqAsm.ReadOnly = true;
            // 
            // colMaqHex
            // 
            this.colMaqHex.FillWeight = 115F;
            this.colMaqHex.HeaderText = "Hexadecimal";
            this.colMaqHex.MinimumWidth = 8;
            this.colMaqHex.Name = "colMaqHex";
            this.colMaqHex.ReadOnly = true;
            // 
            // colMaqBin
            // 
            this.colMaqBin.FillWeight = 170F;
            this.colMaqBin.HeaderText = "Binario";
            this.colMaqBin.MinimumWidth = 8;
            this.colMaqBin.Name = "colMaqBin";
            this.colMaqBin.ReadOnly = true;
            // 
            // colMaqTam
            // 
            this.colMaqTam.FillWeight = 30F;
            this.colMaqTam.HeaderText = "Bytes";
            this.colMaqTam.MinimumWidth = 8;
            this.colMaqTam.Name = "colMaqTam";
            this.colMaqTam.ReadOnly = true;
            // 
            // lblConsolaSalidaX64
            // 
            this.lblConsolaSalidaX64.AutoSize = true;
            this.lblConsolaSalidaX64.Location = new System.Drawing.Point(27, 760);
            this.lblConsolaSalidaX64.Name = "lblConsolaSalidaX64";
            this.lblConsolaSalidaX64.Size = new System.Drawing.Size(560, 20);
            this.lblConsolaSalidaX64.TabIndex = 6;
            this.lblConsolaSalidaX64.Text = "Consola de Ejecución Real (Salida del Proceso Nativo .EXE de Windows 11 x64):";
            // 
            // rtxtConsolaSalidaX64
            // 
            this.rtxtConsolaSalidaX64.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(30)))));
            this.rtxtConsolaSalidaX64.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rtxtConsolaSalidaX64.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(238)))), ((int)(((byte)(144)))));
            this.rtxtConsolaSalidaX64.Location = new System.Drawing.Point(27, 786);
            this.rtxtConsolaSalidaX64.Name = "rtxtConsolaSalidaX64";
            this.rtxtConsolaSalidaX64.ReadOnly = true;
            this.rtxtConsolaSalidaX64.Size = new System.Drawing.Size(1040, 385);
            this.rtxtConsolaSalidaX64.TabIndex = 7;
            this.rtxtConsolaSalidaX64.Text = "";
            this.rtxtConsolaSalidaX64.WordWrap = false;
            // 
            // lblSegmentosMemoriaX64
            // 
            this.lblSegmentosMemoriaX64.AutoSize = true;
            this.lblSegmentosMemoriaX64.Location = new System.Drawing.Point(1090, 58);
            this.lblSegmentosMemoriaX64.Name = "lblSegmentosMemoriaX64";
            this.lblSegmentosMemoriaX64.Size = new System.Drawing.Size(610, 20);
            this.lblSegmentosMemoriaX64.TabIndex = 8;
            this.lblSegmentosMemoriaX64.Text = "Administración de Memoria - Segmentos PE32+ (.text, .rdata, .data, Stack):";
            // 
            // dgvSegmentosMemoria
            // 
            this.dgvSegmentosMemoria.AllowUserToAddRows = false;
            this.dgvSegmentosMemoria.AllowUserToDeleteRows = false;
            this.dgvSegmentosMemoria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSegmentosMemoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSegmentosMemoria.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSegNombre,
            this.colSegInicio,
            this.colSegUsado,
            this.colSegPermisos,
            this.colSegProposito});
            this.dgvSegmentosMemoria.Location = new System.Drawing.Point(1090, 84);
            this.dgvSegmentosMemoria.Name = "dgvSegmentosMemoria";
            this.dgvSegmentosMemoria.ReadOnly = true;
            this.dgvSegmentosMemoria.RowHeadersWidth = 51;
            this.dgvSegmentosMemoria.Size = new System.Drawing.Size(885, 250);
            this.dgvSegmentosMemoria.TabIndex = 9;
            // 
            // colSegNombre
            // 
            this.colSegNombre.FillWeight = 85F;
            this.colSegNombre.HeaderText = "Segmento";
            this.colSegNombre.MinimumWidth = 8;
            this.colSegNombre.Name = "colSegNombre";
            this.colSegNombre.ReadOnly = true;
            // 
            // colSegInicio
            // 
            this.colSegInicio.FillWeight = 85F;
            this.colSegInicio.HeaderText = "Dir. Inicio";
            this.colSegInicio.MinimumWidth = 8;
            this.colSegInicio.Name = "colSegInicio";
            this.colSegInicio.ReadOnly = true;
            // 
            // colSegUsado
            // 
            this.colSegUsado.FillWeight = 45F;
            this.colSegUsado.HeaderText = "Usado (B)";
            this.colSegUsado.MinimumWidth = 8;
            this.colSegUsado.Name = "colSegUsado";
            this.colSegUsado.ReadOnly = true;
            // 
            // colSegPermisos
            // 
            this.colSegPermisos.FillWeight = 75F;
            this.colSegPermisos.HeaderText = "Permisos";
            this.colSegPermisos.MinimumWidth = 8;
            this.colSegPermisos.Name = "colSegPermisos";
            this.colSegPermisos.ReadOnly = true;
            // 
            // colSegProposito
            // 
            this.colSegProposito.FillWeight = 155F;
            this.colSegProposito.HeaderText = "Propósito";
            this.colSegProposito.MinimumWidth = 8;
            this.colSegProposito.Name = "colSegProposito";
            this.colSegProposito.ReadOnly = true;
            // 
            // lblAsignacionesMemoriaX64
            // 
            this.lblAsignacionesMemoriaX64.AutoSize = true;
            this.lblAsignacionesMemoriaX64.Location = new System.Drawing.Point(1090, 350);
            this.lblAsignacionesMemoriaX64.Name = "lblAsignacionesMemoriaX64";
            this.lblAsignacionesMemoriaX64.Size = new System.Drawing.Size(610, 20);
            this.lblAsignacionesMemoriaX64.TabIndex = 10;
            this.lblAsignacionesMemoriaX64.Text = "Asignación de Variables en Memoria (.data RIP-relativo y Stack Frames [rbp - offset]):";
            // 
            // dgvAsignacionesMemoria
            // 
            this.dgvAsignacionesMemoria.AllowUserToAddRows = false;
            this.dgvAsignacionesMemoria.AllowUserToDeleteRows = false;
            this.dgvAsignacionesMemoria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAsignacionesMemoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsignacionesMemoria.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMemSimbolo,
            this.colMemTipo,
            this.colMemAmbito,
            this.colMemSegmento,
            this.colMemUbicacion,
            this.colMemDir,
            this.colMemTam});
            this.dgvAsignacionesMemoria.Location = new System.Drawing.Point(1090, 376);
            this.dgvAsignacionesMemoria.Name = "dgvAsignacionesMemoria";
            this.dgvAsignacionesMemoria.ReadOnly = true;
            this.dgvAsignacionesMemoria.RowHeadersWidth = 51;
            this.dgvAsignacionesMemoria.Size = new System.Drawing.Size(885, 368);
            this.dgvAsignacionesMemoria.TabIndex = 11;
            // 
            // colMemSimbolo
            // 
            this.colMemSimbolo.FillWeight = 60F;
            this.colMemSimbolo.HeaderText = "Símbolo";
            this.colMemSimbolo.MinimumWidth = 8;
            this.colMemSimbolo.Name = "colMemSimbolo";
            this.colMemSimbolo.ReadOnly = true;
            // 
            // colMemTipo
            // 
            this.colMemTipo.FillWeight = 45F;
            this.colMemTipo.HeaderText = "Tipo";
            this.colMemTipo.MinimumWidth = 8;
            this.colMemTipo.Name = "colMemTipo";
            this.colMemTipo.ReadOnly = true;
            // 
            // colMemAmbito
            // 
            this.colMemAmbito.FillWeight = 75F;
            this.colMemAmbito.HeaderText = "Ámbito";
            this.colMemAmbito.MinimumWidth = 8;
            this.colMemAmbito.Name = "colMemAmbito";
            this.colMemAmbito.ReadOnly = true;
            // 
            // colMemSegmento
            // 
            this.colMemSegmento.FillWeight = 60F;
            this.colMemSegmento.HeaderText = "Segmento";
            this.colMemSegmento.MinimumWidth = 8;
            this.colMemSegmento.Name = "colMemSegmento";
            this.colMemSegmento.ReadOnly = true;
            // 
            // colMemUbicacion
            // 
            this.colMemUbicacion.FillWeight = 80F;
            this.colMemUbicacion.HeaderText = "Ubicación";
            this.colMemUbicacion.MinimumWidth = 8;
            this.colMemUbicacion.Name = "colMemUbicacion";
            this.colMemUbicacion.ReadOnly = true;
            // 
            // colMemDir
            // 
            this.colMemDir.FillWeight = 115F;
            this.colMemDir.HeaderText = "Dirección / Offset";
            this.colMemDir.MinimumWidth = 8;
            this.colMemDir.Name = "colMemDir";
            this.colMemDir.ReadOnly = true;
            // 
            // colMemTam
            // 
            this.colMemTam.FillWeight = 35F;
            this.colMemTam.HeaderText = "Bytes";
            this.colMemTam.MinimumWidth = 8;
            this.colMemTam.Name = "colMemTam";
            this.colMemTam.ReadOnly = true;
            // 
            // lblMapaMemoriaX64
            // 
            this.lblMapaMemoriaX64.AutoSize = true;
            this.lblMapaMemoriaX64.Location = new System.Drawing.Point(1090, 760);
            this.lblMapaMemoriaX64.Name = "lblMapaMemoriaX64";
            this.lblMapaMemoriaX64.Size = new System.Drawing.Size(550, 20);
            this.lblMapaMemoriaX64.TabIndex = 12;
            this.lblMapaMemoriaX64.Text = "Resumen de Administración de Memoria, Marcos de Pila y Convención ABI x64:";
            // 
            // rtxtResumenMemoriaX64
            // 
            this.rtxtResumenMemoriaX64.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.rtxtResumenMemoriaX64.Location = new System.Drawing.Point(1090, 786);
            this.rtxtResumenMemoriaX64.Name = "rtxtResumenMemoriaX64";
            this.rtxtResumenMemoriaX64.ReadOnly = true;
            this.rtxtResumenMemoriaX64.Size = new System.Drawing.Size(885, 385);
            this.rtxtResumenMemoriaX64.TabIndex = 13;
            this.rtxtResumenMemoriaX64.Text = "";
            this.rtxtResumenMemoriaX64.WordWrap = false;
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
            this.Text = "Analizador Léxico, Sintáctico, Semántico, Código Intermedio, Optimización y Código Objeto";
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
            this.tabPageOptimizacion.ResumeLayout(false);
            this.tabPageOptimizacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOptimizaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuadruplosOpt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriplosOpt)).EndInit();
            this.tabPageCostosFlujo.ResumeLayout(false);
            this.tabPageCostosFlujo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCostosEjecucion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriteriosMejora)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlujoDatos)).EndInit();
            this.tabPageCodigoObjeto.ResumeLayout(false);
            this.tabPageCodigoObjeto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDescriptorRegistros)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBitacoraRegistros)).EndInit();
            this.tabPageMaquinaMemoria.ResumeLayout(false);
            this.tabPageMaquinaMemoria.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLenguajeMaquina)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegmentosMemoria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignacionesMemoria)).EndInit();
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
        private System.Windows.Forms.Button btnOptimizacion;
        private System.Windows.Forms.TabPage tabPageOptimizacion;
        private System.Windows.Forms.Label lblFiltroOptimizacion;
        private System.Windows.Forms.ComboBox cmbFiltroOptimizacion;
        private System.Windows.Forms.Button btnEjecutarOptimizacion;
        private System.Windows.Forms.Button btnCargarCodigoOpt;
        private System.Windows.Forms.Button btnExportarOpt;
        private System.Windows.Forms.Label lblLogOptimizaciones;
        private System.Windows.Forms.DataGridView dgvOptimizaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptCat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptTec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptUbic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptAntes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptDespues;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptJust;
        private System.Windows.Forms.Label lblCodigoFuenteOpt;
        private System.Windows.Forms.RichTextBox rtxtCodigoFuenteOpt;
        private System.Windows.Forms.Label lblCodigoPOpt;
        private System.Windows.Forms.RichTextBox rtxtCodigoPOpt;
        private System.Windows.Forms.Label lblCuadruplosOpt;
        private System.Windows.Forms.DataGridView dgvCuadruplosOpt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptObj;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptF1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptF2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptOp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCuaOptDesc;
        private System.Windows.Forms.Label lblTriplosOpt;
        private System.Windows.Forms.DataGridView dgvTriplosOpt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptObj;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptFte;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptOp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTriOptDesc;
        private System.Windows.Forms.TabPage tabPageCostosFlujo;
        private System.Windows.Forms.Label lblCostosEjecucion;
        private System.Windows.Forms.DataGridView dgvCostosEjecucion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoAntes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoDespues;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoAhorro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoMejora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostoDetalle;
        private System.Windows.Forms.Label lblCriteriosMejora;
        private System.Windows.Forms.DataGridView dgvCriteriosMejora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCritNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCritEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCritDetalle;
        private System.Windows.Forms.Label lblTablaFlujoDatos;
        private System.Windows.Forms.DataGridView dgvFlujoDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoBloque;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoPred;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoSuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoDef;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoUse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlujoOut;
        private System.Windows.Forms.Label lblGrafoCFG;
        private System.Windows.Forms.RichTextBox rtxtGrafoCFG;
        private System.Windows.Forms.Button btnCodigoObjeto;
        private System.Windows.Forms.TabPage tabPageCodigoObjeto;
        private System.Windows.Forms.Label lblArqObjeto;
        private System.Windows.Forms.Button btnGenerarObjeto;
        private System.Windows.Forms.Button btnExportarAsm;
        private System.Windows.Forms.Label lblDescriptorReg;
        private System.Windows.Forms.DataGridView dgvDescriptorRegistros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegTamano;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegRol;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegContenido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegUsos;
        private System.Windows.Forms.Label lblBitacoraReg;
        private System.Windows.Forms.DataGridView dgvBitacoraRegistros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitPaso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitOrigen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitRegistro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitContenido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitAccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBitExplicacion;
        private System.Windows.Forms.Label lblEnsambladorX64;
        private System.Windows.Forms.RichTextBox rtxtEnsambladorX64;
        private System.Windows.Forms.Label lblResumenObjeto;
        private System.Windows.Forms.RichTextBox rtxtResumenObjeto;
        private System.Windows.Forms.TabPage tabPageMaquinaMemoria;
        private System.Windows.Forms.Label lblInfoEjecutableX64;
        private System.Windows.Forms.Button btnEjecutarExeX64;
        private System.Windows.Forms.Button btnAbrirConsolaExeX64;
        private System.Windows.Forms.Button btnGuardarExeX64;
        private System.Windows.Forms.Label lblLenguajeMaquinaX64;
        private System.Windows.Forms.DataGridView dgvLenguajeMaquina;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqDir;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqEtiq;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqAsm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqHex;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqBin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaqTam;
        private System.Windows.Forms.Label lblConsolaSalidaX64;
        private System.Windows.Forms.RichTextBox rtxtConsolaSalidaX64;
        private System.Windows.Forms.Label lblSegmentosMemoriaX64;
        private System.Windows.Forms.DataGridView dgvSegmentosMemoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSegNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSegInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSegUsado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSegPermisos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSegProposito;
        private System.Windows.Forms.Label lblAsignacionesMemoriaX64;
        private System.Windows.Forms.DataGridView dgvAsignacionesMemoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemSimbolo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemAmbito;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemSegmento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemUbicacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemDir;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemTam;
        private System.Windows.Forms.Label lblMapaMemoriaX64;
        private System.Windows.Forms.RichTextBox rtxtResumenMemoriaX64;
    }
}
