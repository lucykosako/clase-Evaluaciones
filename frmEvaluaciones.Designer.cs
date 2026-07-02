namespace GestorAcademico
{
  partial class frmEvaluaciones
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
      this.dtpFecha = new System.Windows.Forms.DateTimePicker();
      this.dgEvaluaciones = new System.Windows.Forms.DataGridView();
      this.nudCalificacion = new System.Windows.Forms.NumericUpDown();
      this.btnGuardar = new System.Windows.Forms.Button();
      this.cmbEstudiantes = new System.Windows.Forms.ComboBox();
      this.cmbCursos = new System.Windows.Forms.ComboBox();
      this.lblEstudiante = new System.Windows.Forms.Label();
      this.lblCurso = new System.Windows.Forms.Label();
      this.lblCalificacion = new System.Windows.Forms.Label();
      this.lblFecha = new System.Windows.Forms.Label();
      ((System.ComponentModel.ISupportInitialize)(this.dgEvaluaciones)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.nudCalificacion)).BeginInit();
      this.SuspendLayout();
      // 
      // dtpFecha
      // 
      this.dtpFecha.Location = new System.Drawing.Point(377, 184);
      this.dtpFecha.Name = "dtpFecha";
      this.dtpFecha.Size = new System.Drawing.Size(200, 20);
      this.dtpFecha.TabIndex = 0;
      // 
      // dgEvaluaciones
      // 
      this.dgEvaluaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgEvaluaciones.Location = new System.Drawing.Point(250, 275);
      this.dgEvaluaciones.Name = "dgEvaluaciones";
      this.dgEvaluaciones.Size = new System.Drawing.Size(240, 150);
      this.dgEvaluaciones.TabIndex = 1;
      // 
      // nudCalificacion
      // 
      this.nudCalificacion.Location = new System.Drawing.Point(417, 145);
      this.nudCalificacion.Name = "nudCalificacion";
      this.nudCalificacion.Size = new System.Drawing.Size(120, 20);
      this.nudCalificacion.TabIndex = 2;
      // 
      // btnGuardar
      // 
      this.btnGuardar.Location = new System.Drawing.Point(331, 231);
      this.btnGuardar.Name = "btnGuardar";
      this.btnGuardar.Size = new System.Drawing.Size(75, 23);
      this.btnGuardar.TabIndex = 3;
      this.btnGuardar.Text = "Guardar";
      this.btnGuardar.UseVisualStyleBackColor = true;
      // 
      // cmbEstudiantes
      // 
      this.cmbEstudiantes.FormattingEnabled = true;
      this.cmbEstudiantes.Location = new System.Drawing.Point(417, 29);
      this.cmbEstudiantes.Name = "cmbEstudiantes";
      this.cmbEstudiantes.Size = new System.Drawing.Size(121, 21);
      this.cmbEstudiantes.TabIndex = 4;
      // 
      // cmbCursos
      // 
      this.cmbCursos.FormattingEnabled = true;
      this.cmbCursos.Location = new System.Drawing.Point(417, 94);
      this.cmbCursos.Name = "cmbCursos";
      this.cmbCursos.Size = new System.Drawing.Size(121, 21);
      this.cmbCursos.TabIndex = 5;
      // 
      // lblEstudiante
      // 
      this.lblEstudiante.AutoSize = true;
      this.lblEstudiante.Location = new System.Drawing.Point(103, 29);
      this.lblEstudiante.Name = "lblEstudiante";
      this.lblEstudiante.Size = new System.Drawing.Size(57, 13);
      this.lblEstudiante.TabIndex = 6;
      this.lblEstudiante.Text = "Estudiante";
      // 
      // lblCurso
      // 
      this.lblCurso.AutoSize = true;
      this.lblCurso.Location = new System.Drawing.Point(103, 66);
      this.lblCurso.Name = "lblCurso";
      this.lblCurso.Size = new System.Drawing.Size(34, 13);
      this.lblCurso.TabIndex = 7;
      this.lblCurso.Text = "Curso";
      // 
      // lblCalificacion
      // 
      this.lblCalificacion.AutoSize = true;
      this.lblCalificacion.Location = new System.Drawing.Point(103, 127);
      this.lblCalificacion.Name = "lblCalificacion";
      this.lblCalificacion.Size = new System.Drawing.Size(61, 13);
      this.lblCalificacion.TabIndex = 8;
      this.lblCalificacion.Text = "Calificacion";
      // 
      // lblFecha
      // 
      this.lblFecha.AutoSize = true;
      this.lblFecha.Location = new System.Drawing.Point(103, 184);
      this.lblFecha.Name = "lblFecha";
      this.lblFecha.Size = new System.Drawing.Size(37, 13);
      this.lblFecha.TabIndex = 9;
      this.lblFecha.Text = "Fecha";
      // 
      // frmEvaluaciones
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.lblFecha);
      this.Controls.Add(this.lblCalificacion);
      this.Controls.Add(this.lblCurso);
      this.Controls.Add(this.lblEstudiante);
      this.Controls.Add(this.cmbCursos);
      this.Controls.Add(this.cmbEstudiantes);
      this.Controls.Add(this.btnGuardar);
      this.Controls.Add(this.nudCalificacion);
      this.Controls.Add(this.dgEvaluaciones);
      this.Controls.Add(this.dtpFecha);
      this.Name = "frmEvaluaciones";
      this.Text = "frmEvaluaciones";
      ((System.ComponentModel.ISupportInitialize)(this.dgEvaluaciones)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.nudCalificacion)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DateTimePicker dtpFecha;
    private System.Windows.Forms.DataGridView dgEvaluaciones;
    private System.Windows.Forms.NumericUpDown nudCalificacion;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.ComboBox cmbEstudiantes;
    private System.Windows.Forms.ComboBox cmbCursos;
    private System.Windows.Forms.Label lblEstudiante;
    private System.Windows.Forms.Label lblCurso;
    private System.Windows.Forms.Label lblCalificacion;
    private System.Windows.Forms.Label lblFecha;
  }
}