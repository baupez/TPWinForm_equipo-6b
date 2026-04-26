using System;
using System.Windows.Forms;
using CatalogoApp.Services;
using CatalogoApp.Models;

namespace CatalogoApp
{
    public partial class FrmPrincipal : Form
    {
        private ArticuloService _articuloService;
        private MarcaService _marcaService;
        private CategoriaService _categoriaService;

        public FrmPrincipal()
        {
            InitializeComponent();
            _articuloService = new ArticuloService();
            _marcaService = new MarcaService();
            _categoriaService = new CategoriaService();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            CargarFiltros();
        }

        private void CargarGrilla()
        {
            try
            {
                var articulos = _articuloService.ListarTodos();
                dgvArticulos.DataSource = null;
                dgvArticulos.DataSource = articulos;

                // Ocultar columnas de IDs
                if (dgvArticulos.Columns["Id"] != null)
                    dgvArticulos.Columns["Id"].Visible = false;
                if (dgvArticulos.Columns["IdMarca"] != null)
                    dgvArticulos.Columns["IdMarca"].Visible = false;
                if (dgvArticulos.Columns["IdCategoria"] != null)
                    dgvArticulos.Columns["IdCategoria"].Visible = false;
                if (dgvArticulos.Columns["Imagenes"] != null)
                    dgvArticulos.Columns["Imagenes"].Visible = false;

                // Ajustar ancho de columnas
                dgvArticulos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar artículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFiltros()
        {
            try
            {
                // Cargar marcas
                var marcas = _marcaService.ListarTodas();
                marcas.Insert(0, new Marca { Id = 0, Descripcion = "Todas" });
                cboFiltroMarca.DataSource = null;
                cboFiltroMarca.DataSource = marcas;
                cboFiltroMarca.DisplayMember = "Descripcion";
                cboFiltroMarca.ValueMember = "Id";

                // Cargar categorías
                var categorias = _categoriaService.ListarTodas();
                categorias.Insert(0, new Categoria { Id = 0, Descripcion = "Todas" });
                cboFiltroCategoria.DataSource = null;
                cboFiltroCategoria.DataSource = categorias;
                cboFiltroCategoria.DisplayMember = "Descripcion";
                cboFiltroCategoria.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar filtros: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Forms.FrmArticuloEdicion frm = new Forms.FrmArticuloEdicion();
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo para modificar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = (int)dgvArticulos.CurrentRow.Cells["Id"].Value;
            Forms.FrmArticuloEdicion frm = new Forms.FrmArticuloEdicion(id);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo para eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resultado = MessageBox.Show("¿Estás seguro de eliminar este artículo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                int id = (int)dgvArticulos.CurrentRow.Cells["Id"].Value;
                _articuloService.Eliminar(id);
                CargarGrilla();
                MessageBox.Show("Artículo eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text;
            int? idMarca = null;
            int? idCategoria = null;

            if (cboFiltroMarca.SelectedValue != null && (int)cboFiltroMarca.SelectedValue != 0)
                idMarca = (int)cboFiltroMarca.SelectedValue;

            if (cboFiltroCategoria.SelectedValue != null && (int)cboFiltroCategoria.SelectedValue != 0)
                idCategoria = (int)cboFiltroCategoria.SelectedValue;

            var resultados = _articuloService.Buscar(texto, idMarca, idCategoria);
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = resultados;
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            Forms.FrmArticuloEdicion frm = new Forms.FrmArticuloEdicion();
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo para modificar", "Aviso");
                return;
            }
            int id = (int)dgvArticulos.CurrentRow.Cells["Id"].Value;
            Forms.FrmArticuloEdicion frm = new Forms.FrmArticuloEdicion(id);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo para eliminar", "Aviso");
                return;
            }
            DialogResult resultado = MessageBox.Show("¿Estás seguro de eliminar este artículo?", "Confirmar", MessageBoxButtons.YesNo);
            if (resultado == DialogResult.Yes)
            {
                int id = (int)dgvArticulos.CurrentRow.Cells["Id"].Value;
                _articuloService.Eliminar(id);
                CargarGrilla();
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text;
            int? idMarca = null;
            int? idCategoria = null;

            if (cboFiltroMarca.SelectedValue != null && (int)cboFiltroMarca.SelectedValue != 0)
                idMarca = (int)cboFiltroMarca.SelectedValue;

            if (cboFiltroCategoria.SelectedValue != null && (int)cboFiltroCategoria.SelectedValue != 0)
                idCategoria = (int)cboFiltroCategoria.SelectedValue;

            var resultados = _articuloService.Buscar(texto, idMarca, idCategoria);
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = resultados;
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text;
            int? idMarca = null;
            int? idCategoria = null;

            if (cboFiltroMarca.SelectedValue != null && (int)cboFiltroMarca.SelectedValue != 0)
                idMarca = (int)cboFiltroMarca.SelectedValue;

            if (cboFiltroCategoria.SelectedValue != null && (int)cboFiltroCategoria.SelectedValue != 0)
                idCategoria = (int)cboFiltroCategoria.SelectedValue;

            var resultados = _articuloService.Buscar(texto, idMarca, idCategoria);
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = resultados;
        }
        private void btnDetalles_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo para ver el detalle", "Aviso");
                return;
            }
            int id = (int)dgvArticulos.CurrentRow.Cells["Id"].Value;
            // TODO: crear FrmDetalleArticulo
            MessageBox.Show("Detalle del artículo ID: " + id, "En construcción");
        }
        private void btnAdminMarcas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad en construcción", "Marcas");
        }

        private void btnAdminCategorias_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad en construcción", "Categorías");
        }
    }
}