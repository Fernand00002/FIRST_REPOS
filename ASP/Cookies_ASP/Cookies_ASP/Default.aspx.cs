using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cookies_ASP
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
          
        }

        protected void btnConfirm_Click1(object sender, EventArgs e)
        {
            // Guardar cookies
            Response.Cookies["ddlCategory"].Value = ddlCategory.SelectedValue;
            Response.Cookies["ddlSupplier"].Value = ddlSupplier.SelectedValue;
            Response.Cookies["strProduct"].Value = txtProduct.Text;
            Response.Cookies["strDescription"].Value = txtDescription.Text;
            Response.Cookies["strImage"].Value = txtImage.Text;
            Response.Cookies["decPrice"].Value = txtPrice.Text;
            Response.Cookies["bytNumberInStock"].Value = txtStock.Text;
            Response.Cookies["bytNumberOnOrder"].Value = txtOrder.Text;
            Response.Cookies["bytReorderLevel"].Value = txtReorder.Text;

            // Ir a la página de confirmación
            Response.Redirect("ProductConfirmCookies.aspx");
        }

        protected void btnQueryString_Click(object sender, EventArgs e)
        {
            // Construimos la URL con los parámetros necesarios
            string url = "ProductConfirmCookies.aspx?" +
                         "prod=" + Server.UrlEncode(txtProduct.Text) +
                         "&price=" + Server.UrlEncode(txtPrice.Text);

            Response.Redirect(url);
        }

        protected void btnSession_Click1(object sender, EventArgs e)
        {// 1. Declarar y cargar la matriz con los datos del formulario
            string[] datosProducto = {
        txtProduct.Text,
        txtPrice.Text,
        ddlCategory.SelectedValue,
        "Extra 1",
        "Extra 2"
    };

            // 2. Guardar la matriz en la variable de sesión
            Session["DatosSesion"] = datosProducto;

            // 3. Manejo de la variable de Aplicación (contador global)
            Application.Lock();
            Application["ContadorVisitas"] = (int)Application["ContadorVisitas"] + 1;
            Application.UnLock();

            // 4. Redirigir a la página de confirmación
            // Asegúrate de usar el nombre correcto del archivo: ProductConfirmCookies.aspx
            Response.Redirect("ProductConfirmCookies.aspx");
        }
    }
}