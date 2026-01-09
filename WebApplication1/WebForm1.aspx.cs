using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace WebApplication1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        // Lista estática para simular una base de datos de citas
        private static List<Cita> citasRegistradas = new List<Cita>();
        
        protected void Page_Load(object sender, EventArgs e)
        {
            // Configurar validación no intrusiva
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            
            if (!IsPostBack)
            {
                // Inicializar la página
                MostrarCitasRegistradas();
            }
        }

        // Evento cuando se selecciona una fecha en el calendario
        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = Calendar1.SelectedDate;
            
            // Configurar cultura en español
            CultureInfo cultura = new CultureInfo("es-ES");
            
            // Actualizar el label con la fecha seleccionada
            lblFechaSeleccionada.Text = fechaSeleccionada.ToString("dddd, dd 'de' MMMM 'de' yyyy", cultura);
            
            // Buscar el label de fecha en el DetailsView y actualizarlo
            Label lblFechaCita = (Label)DetailsView1.FindControl("lblFechaCita");
            if (lblFechaCita != null)
            {
                lblFechaCita.Text = fechaSeleccionada.ToString("dd/MM/yyyy");
                lblFechaCita.ForeColor = System.Drawing.Color.Black;
            }
            
            // Validar que la fecha no sea anterior a hoy
            if (fechaSeleccionada < DateTime.Today)
            {
                lblFechaSeleccionada.Text += " - ATENCION: Fecha anterior a hoy";
                lblFechaSeleccionada.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblFechaSeleccionada.ForeColor = System.Drawing.Color.Blue;
            }
        }

        // Evento cuando se intenta insertar una nueva cita
        protected void DetailsView1_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            try
            {
                // Validar que se haya seleccionado una fecha
                if (Calendar1.SelectedDate == DateTime.MinValue)
                {
                    // Agregar error personalizado al ValidationSummary
                    Page.ModelState.AddModelError("FechaRequerida", "Debe seleccionar una fecha en el calendario");
                    e.Cancel = true;
                    return;
                }
                
                // Validar que la fecha no sea anterior a hoy
                if (Calendar1.SelectedDate < DateTime.Today)
                {
                    Page.ModelState.AddModelError("FechaInvalida", "No se puede registrar una cita en una fecha anterior a hoy");
                    e.Cancel = true;
                    return;
                }

                // Obtener los controles del DetailsView
                TextBox txtNombre = (TextBox)DetailsView1.FindControl("txtNombre");
                TextBox txtMotivo = (TextBox)DetailsView1.FindControl("txtMotivo");
                TextBox txtTelefono = (TextBox)DetailsView1.FindControl("txtTelefono");

                // Verificar que los controles existan
                if (txtNombre == null || txtMotivo == null || txtTelefono == null)
                {
                    Page.ModelState.AddModelError("ErrorSistema", "Error del sistema: No se pudieron encontrar los controles");
                    e.Cancel = true;
                    return;
                }

                // Crear nueva cita
                Cita nuevaCita = new Cita
                {
                    Nombre = txtNombre.Text.Trim(),
                    Motivo = txtMotivo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    FechaCita = Calendar1.SelectedDate,
                    FechaRegistro = DateTime.Now
                };

                // Validar que no haya otra cita el mismo día para la misma persona
                bool citaExistente = citasRegistradas.Any(c => 
                    c.FechaCita.Date == nuevaCita.FechaCita.Date && 
                    c.Nombre.Equals(nuevaCita.Nombre, StringComparison.OrdinalIgnoreCase));

                if (citaExistente)
                {
                    Page.ModelState.AddModelError("CitaDuplicada", 
                        "Ya existe una cita registrada para esta persona en la fecha seleccionada");
                    e.Cancel = true;
                    return;
                }

                // Si llegamos aquí, todo está bien - guardar la cita
                citasRegistradas.Add(nuevaCita);

                // Limpiar el formulario
                LimpiarFormulario();
                
                // Mostrar mensaje de éxito usando string.Format
                string mensaje = string.Format("alert('Cita registrada exitosamente!\\n\\nNombre: {0}\\nFecha: {1}\\nMotivo: {2}');", 
                    nuevaCita.Nombre, 
                    nuevaCita.FechaCita.ToString("dd/MM/yyyy"), 
                    nuevaCita.Motivo);
                
                ClientScript.RegisterStartupScript(this.GetType(), "alert", mensaje, true);

                // Actualizar la lista de citas
                MostrarCitasRegistradas();

                // Cancelar la inserción normal del DetailsView
                e.Cancel = true;
            }
            catch (Exception ex)
            {
                Page.ModelState.AddModelError("ErrorGeneral", "Error inesperado: " + ex.Message);
                e.Cancel = true;
            }
        }

        // Método para limpiar el formulario
        private void LimpiarFormulario()
        {
            TextBox txtNombre = (TextBox)DetailsView1.FindControl("txtNombre");
            TextBox txtMotivo = (TextBox)DetailsView1.FindControl("txtMotivo");
            TextBox txtTelefono = (TextBox)DetailsView1.FindControl("txtTelefono");
            Label lblFechaCita = (Label)DetailsView1.FindControl("lblFechaCita");

            if (txtNombre != null) txtNombre.Text = "";
            if (txtMotivo != null) txtMotivo.Text = "";
            if (txtTelefono != null) txtTelefono.Text = "";
            if (lblFechaCita != null)
            {
                lblFechaCita.Text = "Seleccione una fecha en el calendario";
                lblFechaCita.ForeColor = System.Drawing.Color.Gray;
            }

            // Limpiar selección del calendario
            Calendar1.SelectedDates.Clear();
            lblFechaSeleccionada.Text = "Ninguna fecha seleccionada";
            lblFechaSeleccionada.ForeColor = System.Drawing.Color.Blue;
        }

        // Método para mostrar las citas registradas
        private void MostrarCitasRegistradas()
        {
            if (citasRegistradas.Count == 0)
            {
                lblCitasRegistradas.Text = "No hay citas registradas aún.";
                lblCitasRegistradas.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                string listaCitas = "<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 100%;'>";
                listaCitas += "<tr style='background-color: #333333; color: white; font-weight: bold;'>";
                listaCitas += "<th>Nombre</th><th>Fecha Cita</th><th>Motivo</th><th>Teléfono</th><th>Registrado</th>";
                listaCitas += "</tr>";

                foreach (var cita in citasRegistradas.OrderBy(c => c.FechaCita))
                {
                    string colorFila = cita.FechaCita.Date == DateTime.Today.Date ? 
                        "background-color: #ffffcc;" : "";
                    
                    listaCitas += string.Format("<tr style='{0}'>", colorFila);
                    listaCitas += string.Format("<td>{0}</td>", cita.Nombre);
                    listaCitas += string.Format("<td>{0}</td>", cita.FechaCita.ToString("dd/MM/yyyy"));
                    listaCitas += string.Format("<td>{0}</td>", cita.Motivo);
                    listaCitas += string.Format("<td>{0}</td>", cita.Telefono);
                    listaCitas += string.Format("<td>{0}</td>", cita.FechaRegistro.ToString("dd/MM/yyyy HH:mm"));
                    listaCitas += "</tr>";
                }
                
                listaCitas += "</table>";
                listaCitas += string.Format("<p style='margin-top: 10px; color: #666;'><strong>Total de citas: {0}</strong></p>", citasRegistradas.Count);
                
                lblCitasRegistradas.Text = listaCitas;
                lblCitasRegistradas.ForeColor = System.Drawing.Color.Black;
            }
        }
    }

    // Clase para representar una cita
    public class Cita
    {
        public string Nombre { get; set; }
        public string Motivo { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaCita { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}