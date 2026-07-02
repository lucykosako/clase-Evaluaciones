using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestorAcademico
{
  public partial class frmEvaluaciones : Form
  {
    public frmEvaluaciones()
    {
      InitializeComponent();

    }
    private void CargarEstudiantes()
    {
      cmbEstudiantes.Items.Clear();
      using (var conn = new ConexionBD().ObtenerConexion())
      {
        conn.Open();
        var cmd = new SqlCommand("SELECT IdEstudiante," + "Nombre FROM Estudiantes", conn);
        var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cmbEstudiantes.Items.Add(new
          {
            id = reader.GetInt32(0),
            Nombre = reader.GetString(1),
          }
          );
        }
      }
    }
  }
}