using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cookies_ASP
{
    public partial class ProductConfirmCookies : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Solo ejecutamos la lógica de carga inicial si NO es un PostBack
            // Esto evita que los datos se sobreescriban al hacer clic en botones
            if (!IsPostBack)
            {
                // --- 1. LÓGICA DE COOKIES ---
                if (Request.Cookies["strProduct"] != null)
                {
                    lblCategory.Text = Request.Cookies["ddlCategory"]?.Value;
                    lblSupplier.Text = Request.Cookies["ddlSupplier"]?.Value;
                    lblProduct.Text = Request.Cookies["strProduct"]?.Value;
                    lblDescription.Text = Request.Cookies["strDescription"]?.Value;

                    decimal decPrice;
                    if (Decimal.TryParse(Request.Cookies["decPrice"]?.Value, out decPrice))
                        lblPrice.Text = decPrice.ToString("c");

                    lblStock.Text = Request.Cookies["bytNumberInStock"]?.Value;
                    lblConfirm.Text = "Datos recuperados mediante Cookies.";
                }

                // --- 2. LÓGICA DE QUERY STRING ---
                if (Request.QueryString["prod"] != null)
                {
                    lblProduct.Text = Request.QueryString["prod"];
                    lblConfirm.Text = "Datos recuperados mediante Query String.";
                }

                // --- 3. LÓGICA DE SESIÓN (Matriz unidimensional) ---
                if (Session["ListaProductos"] != null)
                {
                    lblConfirm.Text = "Sesión activa. Usa el campo de índice para consultar el Array.";
                }
            }
        }

        // Evento para el botón de búsqueda (Figura 16-10 de tu guía)
         
        

        protected void btnLookup_Click(object sender, EventArgs e)
        {// 01. Verificamos que la sesión no esté vacía
            if (Session["DatosSesion"] != null)
            {
                // 02. Recuperamos la MATRIZ que guardamos en la página anterior
                string[] productos = (string[])Session["DatosSesion"];

                int indice;
                // 03. Intentamos convertir lo que escribiste en el cuadro a un número
                if (int.TryParse(txtIndex.Text, out indice))
                {
                    // 04. Validamos que el número exista en la matriz (que no sea un índice inválido)
                    if (indice >= 0 && indice < productos.Length)
                    {
                        // Mostramos el resultado
                        lblResultado.Text = "En el índice " + indice + " encontramos: " + productos[indice];
                    }
                    else
                    {
                        lblResultado.Text = "Error: El índice debe estar entre 0 y " + (productos.Length - 1);
                    }
                }
                else
                {
                    lblResultado.Text = "Por favor, ingresa un número válido.";
                }
            }
        }
    }
}