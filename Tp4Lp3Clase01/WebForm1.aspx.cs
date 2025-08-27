using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tp4Lp3Clase01
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DropDownList1.Items.Add(new ListItem("Seleccione un pais", "0"));
                DropDownList1.Items.Add(new ListItem("Argentina", "arg"));
                DropDownList1.Items.Add(new ListItem("Chile", "chl"));
            }
        }

        private string obtenerRadios()
        {
            string result = string.Empty;
            if (RadioButton1.Checked) {
                result = RadioButton1.Text;
            }
            else
            {
                result = RadioButton2.Text;
            }
            return result;
        }
        private string getNivelEducativo()
        {
            string result = string.Empty;
            if (CheckBox1.Checked)
            {
                result += " "+ CheckBox1.Text;
            }
            if (CheckBox2.Checked)
            {
                result += " " + CheckBox2.Text;
            }
            if (CheckBox3.Checked)
            {
                //result = result + " " + CheckBox3.Text;
                result += " " + CheckBox3.Text;
            }
            return result;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            DateTime fecha;
            if (!DateTime.TryParse(tbNacimiento.Text, out fecha))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alerta", "alert('Error en la fecha.');", true);
            }
            else
            {
                string pais = DropDownList1.SelectedItem.Text;
                Label1.Text = $@"Apellido: {tbApellido.Text} - Nombre: {tbNombre.Text} <br/>
                Estado Civil: {obtenerRadios()} <br/>
                Fecha de nacimiento: {fecha.ToString("dd/MM/yyyy")} <br/>
                Niveles educativos: {getNivelEducativo()} <br/>
                Pais de origen {pais} <br/>
                Ciudades Selecionadas: {obtenerCiudades()}";
            }
        }
        private string obtenerCiudades()
        {
            string resultado = " <br/>";
            foreach(ListItem item in ListBox1.Items)
            {
                if (item.Selected)
                {
                    resultado += item.Text + "<br/>";
                }
            }
            return resultado;
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string codPais = DropDownList1.SelectedValue;
            ListBox1.Items.Clear();
            switch (codPais)
            {
                case "arg":
                    ListBox1.Items.Add(new ListItem("Cordoba", "cba"));
                    ListBox1.Items.Add(new ListItem("CABA", "caba"));
                    ListBox1.Items.Add(new ListItem("Mendoza", "mdz"));
                    break;
                case "chl":
                    ListBox1.Items.Add(new ListItem("Santiago", "sgo"));
                    ListBox1.Items.Add(new ListItem("Valparaiso", "val"));
                    ListBox1.Items.Add(new ListItem("Punta Arenas", "pta"));
                    break;
            }
        }
    }
}