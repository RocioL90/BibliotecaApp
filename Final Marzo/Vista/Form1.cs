using Controlador;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Marzo.Vista
{
    public partial class Form1 : Form
    {

        private readonly PrestamoController _controller;
        private Socio _socioActual;
        private List<Libro> _librosSeleccionados = new List<Libro>();

        public Form1(PrestamoController controller)
        {
            InitializeComponent();
            _controller = controller;
        }

        private void btnBuscarSocio_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lblDNI.Text))
            {
                MessageBox.Show("Ingresá un DNI.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _socioActual = _controller.BuscarSocio(lblDNI.Text);

            if (_socioActual == null)
            {
                var resultado = MessageBox.Show(
                    "El socio no existe. ¿Querés crearlo?",
                    "Socio no encontrado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    // var formCrearSocio = new FormCrearSocio(_controller);
                    // formCrearSocio.ShowDialog();
                    _socioActual = _controller.BuscarSocio(lblDNI.Text);
                }
            }

            if (_socioActual != null)
            {
                var estrategia = _controller.ObtenerEstrategia(_socioActual.Tipo.Nombre);
                lblNombre.Text = $"Nombre: {_socioActual.NombreCompleto}";
                lblTipo.Text = $"Tipo: {_socioActual.Tipo.Nombre}";
                lblLimites.Text = $"Límites: {estrategia.MaximoLibros} libros, {estrategia.MaximoDias} días";
            }
        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            if (_socioActual == null)
            {
                MessageBox.Show("Primero buscá un socio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Ingresá un ISBN.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var estrategia = _controller.ObtenerEstrategia(_socioActual.Tipo.Nombre);

            if (_librosSeleccionados.Count >= estrategia.MaximoLibros)
            {
                MessageBox.Show($"El socio no puede llevar más de {estrategia.MaximoLibros} libros.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var libro = _controller.BuscarLibro(txtISBN.Text);

            if (libro == null)
            {
                var resultado = MessageBox.Show(
                    "El libro no existe. ¿Querés crearlo?",
                    "Libro no encontrado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    // var formCrearLibro = new FormCrearLibro(_controller);
                    // formCrearLibro.ShowDialog();
                    libro = _controller.BuscarLibro(txtISBN.Text);
                }
            }

            if (libro != null)
            {
                if (!libro.Disponible)
                {
                    MessageBox.Show("El libro no está disponible.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _librosSeleccionados.Add(libro);
                lstLibros.Items.Add($"{libro.ISBN} - {libro.Titulo}");
                txtISBN.Clear();
            }
        }

        private void btnConfirmarPrestamo_Click(object sender, EventArgs e)
        {
            if (_socioActual == null)
            {
                MessageBox.Show("Primero buscá un socio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_librosSeleccionados.Count == 0)
            {
                MessageBox.Show("Agregá al menos un libro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var prestamo = _controller.ConfirmarPrestamo(_socioActual, _librosSeleccionados);

                MessageBox.Show(
                    $"Préstamo confirmado!\n" +
                    $"Total: ${prestamo.CostoTotal}\n" +
                    $"Fecha de devolución: {prestamo.FechaDevolucion:dd/MM/yyyy}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Limpiar formulario
                _socioActual = null;
                _librosSeleccionados.Clear();
                lstLibros.Items.Clear();
                txtDNI.Clear();
                txtISBN.Clear();
                lblNombre.Text = "Nombre:";
                lblTipo.Text = "Tipo:";
                lblLimites.Text = "Límites:";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textDNI_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

