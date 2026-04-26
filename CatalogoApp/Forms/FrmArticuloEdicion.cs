using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CatalogoApp.Models;
using CatalogoApp.Services;

namespace CatalogoApp.Forms
{
    public partial class FrmArticuloEdicion : Form
    {
        private Articulo _articulo;
        private bool _esEdicion;
        private List<string> _imagenesTemporales;

        private ArticuloService _articuloService;
        private MarcaService _marcaService;
        private CategoriaService _categoriaService;

        // Constructor para NUEVO artículo
        public FrmArticuloEdicion()
        {
            InitializeComponent();
            _articulo = new Articulo();
            _esEdicion = false;
            _imagenesTemporales = new List<string>();
            InicializarServicios();
        }

        // Constructor para EDITAR artículo (recibe ID)
        public FrmArticuloEdicion(int id)
        {
            InitializeComponent();
            _esEdicion = true;
            _imagenesTemporales = new List<string>();
            InicializarServicios();
            CargarArticulo(id);
        }

        private void InicializarServicios()
        {
            _articuloService = new ArticuloService();
            _marcaService = new MarcaService();
            _categoriaService = new CategoriaService();
        }

        private void CargarArticulo(int id)
        {
            _articulo = _articuloService.ObtenerPorId(id);
            if (_articulo != null)
            {
                txtCodigo.Text = _articulo.Codigo;
                txtNombre.Text = _articulo.Nombre;
                txtDescripcion.Text = _articulo.Descripcion;
                txtPrecio.Text = _articulo.Precio.ToString();

                // Cargar imágenes existentes
                foreach (var img in _articulo.Imagenes)
                {
                    _imagenesTemporales.Add(img.ImagenUrl);
                    lstImagenes.Items.Add(img.ImagenUrl);
                }
            }
        }

        private void FrmArticuloEdicion_Load(object sender, EventArgs e)
        {
            CargarCombos();
            this.Text = _esEdicion ? "Modificar Artículo" : "Nuevo Artículo";

            if (_esEdicion && _articulo != null)
            {
                // Seleccionar marca y categoría actuales
                cboMarca.SelectedValue = _articulo.IdMarca;
                cboCategoria.SelectedValue = _articulo.IdCategoria;
            }
        }

        private void CargarCombos()
        {
            // Cargar Marcas
            var marcas = _marcaService.ListarTodas();
            cboMarca.DataSource = null;
            cboMarca.DataSource = marcas;
            cboMarca.DisplayMember = "Descripcion";
            cboMarca.ValueMember = "Id";

            // Cargar Categorías
            var categorias = _categoriaService.ListarTodas();
            cboCategoria.DataSource = null;
            cboCategoria.DataSource = categorias;
            cboCategoria.DisplayMember = "Descripcion";
            cboCategoria.ValueMember = "Id";
        }

        private void btnAgregarImagen_Click(object sender, EventArgs e)
        {
            string url = txtImagenesUrl.Text.Trim();
            if (!string.IsNullOrEmpty(url))
            {
                _imagenesTemporales.Add(url);
                lstImagenes.Items.Add(url);
                txtImagenesUrl.Clear();

                // Mostrar vista previa de la última imagen
                picVistaPrevia.LoadAsync(url);
            }
            else
            {
                MessageBox.Show("Ingresá una URL de imagen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnQuitarImagen_Click(object sender, EventArgs e)
        {
            if (lstImagenes.SelectedIndex >= 0)
            {
                int idx = lstImagenes.SelectedIndex;
                _imagenesTemporales.RemoveAt(idx);
                lstImagenes.Items.RemoveAt(idx);
                picVistaPrevia.Image = null;
            }
            else
            {
                MessageBox.Show("Seleccioná una imagen para quitar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lstImagenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstImagenes.SelectedIndex >= 0)
            {
                string url = _imagenesTemporales[lstImagenes.SelectedIndex];
                picVistaPrevia.LoadAsync(url);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido. Ingresá un número mayor a 0", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (cboMarca.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná una marca", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná una categoría", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cargar datos
            _articulo.Codigo = txtCodigo.Text;
            _articulo.Nombre = txtNombre.Text;
            _articulo.Descripcion = txtDescripcion.Text;
            _articulo.Precio = precio;
            _articulo.IdMarca = (int)cboMarca.SelectedValue;
            _articulo.IdCategoria = (int)cboCategoria.SelectedValue;

            if (_esEdicion)
            {
                _articuloService.Actualizar(_articulo, _imagenesTemporales);
                MessageBox.Show("Artículo modificado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _articuloService.Insertar(_articulo, _imagenesTemporales);
                MessageBox.Show("Artículo agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnAgregarImagen_Click_1(object sender, EventArgs e)
        {
            string url = txtImagenesUrl.Text.Trim();
            if (!string.IsNullOrEmpty(url))
            {
                _imagenesTemporales.Add(url);
                lstImagenes.Items.Add(url);
                txtImagenesUrl.Clear();
                picVistaPrevia.LoadAsync(url);
            }
            else
            {
                MessageBox.Show("Ingresá una URL de imagen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnQuitarImagen_Click_1(object sender, EventArgs e)
        {
            if (lstImagenes.SelectedIndex >= 0)
            {
                int idx = lstImagenes.SelectedIndex;
                _imagenesTemporales.RemoveAt(idx);
                lstImagenes.Items.RemoveAt(idx);
                picVistaPrevia.Image = null;
            }
            else
            {
                MessageBox.Show("Seleccioná una imagen para quitar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido. Ingresá un número mayor a 0", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (cboMarca.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná una marca", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná una categoría", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cargar datos
            _articulo.Codigo = txtCodigo.Text;
            _articulo.Nombre = txtNombre.Text;
            _articulo.Descripcion = txtDescripcion.Text;
            _articulo.Precio = precio;
            _articulo.IdMarca = (int)cboMarca.SelectedValue;
            _articulo.IdCategoria = (int)cboCategoria.SelectedValue;

            if (_esEdicion)
            {
                _articuloService.Actualizar(_articulo, _imagenesTemporales);
                MessageBox.Show("Artículo modificado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _articuloService.Insertar(_articulo, _imagenesTemporales);
                MessageBox.Show("Artículo agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lstImagenes_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstImagenes.SelectedIndex >= 0)
            {
                string url = _imagenesTemporales[lstImagenes.SelectedIndex];
                picVistaPrevia.LoadAsync(url);
            }
        }
    }
}