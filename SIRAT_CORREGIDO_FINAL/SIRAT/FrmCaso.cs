using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace SIRAT
{
    public partial class FrmCaso : Form
    {
        private PrintDocument documento = new PrintDocument();
        private int IdCasoSeleccionado = 0;
        public FrmCaso()
        {
            InitializeComponent();
            documento.PrintPage += Documento_PrintPAge;
        }
        private void FrmCaso_Load(object sender, EventArgs e)
        {
            lblModo.BringToFront();
            if (Sesion.Rol == "ADMINISTRADOR")
            {
                btnModificar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            dgvCasos.AutoGenerateColumns = true;
            LlenarCombo(cmbMenor, "SELECT ID_Menor, Nombres + ' ' + ApellidoP AS Nombres FROM M_DESAPARECIDO", "Nombres", "ID_Menor");
            LlenarCombo(cmbDenunciante, "SELECT ID_Denunciante, Nombres + ' ' + ApellidoP AS Nombres FROM DENUNCIANTE", "Nombres", "ID_Denunciante");
            LlenarCombo(cmbEncargado, "SELECT ID_Personal, Nombres + ' ' + ApellidoP AS Nombres FROM PERSONAL WHERE Estado = 'Activo'", "Nombres", "ID_Personal");
            cmbFiltro.SelectedIndex = 0;
        }
        private void LlenarCombo(ComboBox combo, string sql, string mostrar, string valor)
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                combo.DisplayMember = mostrar;
                combo.ValueMember = valor;
                combo.DataSource = tabla;
                combo.SelectedIndex = -1;
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private int BuscarIdEstado(SqlConnection con, string nombre)
        {
            SqlCommand cmd = new SqlCommand("SELECT ID_Estado FROM ESTADO_CASO WHERE Nombre_Estado = @nombre", con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                return 0;
            }

            return Convert.ToInt32(resultado);
        }
        private void Limpiar()
        {
            txtNumeroCaso.Text = "";
            cmbMenor.SelectedIndex = -1;
            cmbDenunciante.SelectedIndex = -1;
            dtpFechaDenuncia.Value = DateTime.Today;
            dtpFechaDesaparicion.Value = DateTime.Today;
            cmbDepartamento.SelectedIndex = 0; 
            txtLugar.Text = "";
            cmbEstado.SelectedIndex = 0;        
            cmbEncargado.SelectedIndex = -1;
            rtbDescripcion.Text = "";
            lblModo.Text = "NUEVO REGISTRO";
        }
        private bool DatosCorrectos()
        {
            if (txtNumeroCaso.Text.Trim() == "" || txtLugar.Text.Trim() == "")
            {
                MessageBox.Show("Complete el número de caso y el lugar");
                return false;
            }

            if (cmbMenor.SelectedIndex == -1 || cmbDenunciante.SelectedIndex == -1 ||
                cmbEstado.SelectedIndex == -1 || cmbDepartamento.SelectedIndex == -1 ||
                cmbEncargado.SelectedIndex == -1)
            {
                MessageBox.Show("Elija el menor, el denunciante, el estado, el departamento y el encargado");
                return false;
            }

            if (dtpFechaDesaparicion.Value.Date > dtpFechaDenuncia.Value.Date)
            {
                MessageBox.Show("La fecha de desaparición no puede ser posterior a la de la denuncia");
                return false;
            }

            return true;
        }
        private void CargarCasos()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT c.ID_Caso AS ID, c.Numero_Caso AS NUMERO, m.Nombres + ' ' + m.ApellidoP AS MENOR, " +
              "d.Nombres + ' ' + d.ApellidoP AS DENUNCIANTE, m.Fecha_Desaparicion AS FECHA, " +
              "e.Nombre_Estado AS ESTADO, p.Nombres + ' ' + p.ApellidoP AS ENCARGADO " +
              "FROM CASO c " +
              "LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso " +
              "LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso " +
              "LEFT JOIN DENUNCIANTE d ON d.ID_Denunciante = r.ID_Denunciante " +
              "LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso " +
              "LEFT JOIN PERSONAL p ON p.ID_Personal = en.ID_Personal " +
              "LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado " +
              "WHERE (c.Numero_Caso LIKE @buscar OR m.Nombres LIKE @buscar OR d.Nombres LIKE @buscar) " +
              "AND (@estado = 'Todos' OR e.Nombre_Estado = @estado)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscar.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@estado", cmbFiltro.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                dgvCasos.DataSource = tabla;

                lblTotal.Text = tabla.Rows.Count + " casos";
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private int BuscarIdCaso(SqlConnection con, string numero)
        {
            SqlCommand cmd = new SqlCommand("SELECT ID_Caso FROM CASO WHERE Numero_Caso = @numero", con);
            cmd.Parameters.AddWithValue("@numero", numero);
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                return 0;
            }

            return Convert.ToInt32(resultado);
        }
        private void EjecutarConId(SqlConnection con, string sql, int idCaso)
        {
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", idCaso);
            cmd.ExecuteNonQuery();
        }
        private void GuardarVinculos(SqlConnection con, int idCaso)
        {
            EjecutarConId(con, "UPDATE M_DESAPARECIDO SET ID_Caso = NULL WHERE ID_Caso = @id", idCaso);
            EjecutarConId(con, "DELETE FROM REPORTA WHERE ID_Caso = @id", idCaso);
            EjecutarConId(con, "DELETE FROM ENCARGADO WHERE ID_Caso = @id", idCaso);
            SqlCommand cmdMenor = new SqlCommand("UPDATE M_DESAPARECIDO SET ID_Caso = @id, Fecha_Desaparicion = @fecha WHERE ID_Menor = @menor", con);
            cmdMenor.Parameters.AddWithValue("@id", idCaso);
            cmdMenor.Parameters.AddWithValue("@fecha", dtpFechaDesaparicion.Value.Date);
            cmdMenor.Parameters.AddWithValue("@menor", Convert.ToInt32(cmbMenor.SelectedValue));
            cmdMenor.ExecuteNonQuery();
            SqlCommand cmdReporta = new SqlCommand("INSERT INTO REPORTA (ID_Denunciante, ID_Caso, Hora, Fecha_de_Reporte) VALUES (@den, @id, @hora, @fecha)", con);
            cmdReporta.Parameters.AddWithValue("@den", Convert.ToInt32(cmbDenunciante.SelectedValue));
            cmdReporta.Parameters.AddWithValue("@id", idCaso);
            cmdReporta.Parameters.AddWithValue("@hora", DateTime.Now.TimeOfDay);
            cmdReporta.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
            cmdReporta.ExecuteNonQuery();
            SqlCommand cmdEncargado = new SqlCommand("INSERT INTO ENCARGADO (ID_Personal, ID_Caso) VALUES (@per, @id)", con);
            cmdEncargado.Parameters.AddWithValue("@per", Convert.ToInt32(cmbEncargado.SelectedValue));
            cmdEncargado.Parameters.AddWithValue("@id", idCaso);
            cmdEncargado.ExecuteNonQuery();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                int idCaso = BuscarIdCaso(con, txtNumeroCaso.Text.Trim());
                int idEstado = BuscarIdEstado(con, cmbEstado.Text);

                if (idEstado == 0)
                {
                    con.Close();
                    MessageBox.Show("El estado " + cmbEstado.Text + " no existe en ESTADO_CASO.");
                    return;
                }

                if (idCaso > 0)
                {
                  
                    string sqlUp = "UPDATE CASO SET Relato = @relato, Fecha_Caso = @fecha, " +
                                   "Lugar_D = @lugar, ID_Estado = @estado, Departamento = @departamento " +
                                   "WHERE ID_Caso = @idcaso";
                    SqlCommand cmdUp = new SqlCommand(sqlUp, con);
                    cmdUp.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                    cmdUp.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                    cmdUp.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                    cmdUp.Parameters.AddWithValue("@estado", idEstado);
                    cmdUp.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                    cmdUp.Parameters.AddWithValue("@idcaso", idCaso);
                    cmdUp.ExecuteNonQuery();
                }
                else
                {
              
                    SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(ID_Caso),0)+1 FROM CASO", con);
                    idCaso = Convert.ToInt32(cmdId.ExecuteScalar());

                    string sql = "INSERT INTO CASO (ID_Caso, Numero_Caso, Relato, Fecha_Caso, Lugar_D, ID_Estado, Departamento) " +
                                 "VALUES (@idcaso, @numero, @relato, @fecha, @lugar, @estado, @departamento)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@idcaso", idCaso);
                    cmd.Parameters.AddWithValue("@numero", txtNumeroCaso.Text.Trim());
                    cmd.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                    cmd.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                    cmd.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                    cmd.Parameters.AddWithValue("@estado", idEstado);
                    cmd.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                    cmd.ExecuteNonQuery();
                }

                GuardarVinculos(con, idCaso);
                con.Close();

                MessageBox.Show("Caso guardado correctamente");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idCaso = IdCasoSeleccionado;

                if (idCaso == 0)
                {
                    MessageBox.Show("Selecciona un caso de la lista antes de modificarlo.");
                    return;
                }

                if (idCaso == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un caso con ese número. Elíjalo de la lista");
                    return;
                }

                int idEstado = BuscarIdEstado(con, cmbEstado.Text);

                if (idEstado == 0)
                {
                    con.Close();
                    MessageBox.Show("El estado " + cmbEstado.Text + " no existe en ESTADO_CASO. Ejecute el script BaseDatos_SIRAT_Completa.sql");
                    return;
                }
                string verificar = @"SELECT COUNT(*)
                     FROM CASO
                     WHERE Numero_Caso = @numero
                     AND ID_Caso <> @id";

                using (SqlCommand cmdVerificar = new SqlCommand(verificar, con))
                {
                    cmdVerificar.Parameters.AddWithValue(
                        "@numero", txtNumeroCaso.Text.Trim());

                    cmdVerificar.Parameters.AddWithValue("@id", idCaso);

                    int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                    if (existe > 0)
                    {
                        MessageBox.Show("Ese número de caso ya está registrado.");
                        return;
                    }
                }

                string sql = "UPDATE CASO SET Numero_Caso = @numero, Relato = @relato, Fecha_Caso = @fecha, Lugar_D = @lugar, " +
                             "ID_Estado = @estado, Departamento = @departamento WHERE ID_Caso = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                cmd.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                cmd.Parameters.AddWithValue("@estado", idEstado);
                cmd.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                cmd.Parameters.AddWithValue("@id", idCaso);
                cmd.Parameters.AddWithValue("@numero", txtNumeroCaso.Text.Trim());
                cmd.ExecuteNonQuery();

                GuardarVinculos(con, idCaso);
                con.Close();

                MessageBox.Show("Caso modificado correctamente");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtNumeroCaso.Text.Trim() == "")
            {
                MessageBox.Show("Elija un caso de la lista");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Eliminar este caso?", "Confirmar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idCaso = BuscarIdCaso(con, txtNumeroCaso.Text.Trim());

                if (idCaso == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un caso con ese número");
                    return;
                }
                EjecutarConId(con, "UPDATE M_DESAPARECIDO SET ID_Caso = NULL WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM REPORTA WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM ENCARGADO WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM CASO WHERE ID_Caso = @id", idCaso);
                con.Close();

                MessageBox.Show("Caso eliminado");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnVolvermenu_Click(object sender, EventArgs e)
        {
    
        }
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarCasos();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCasos();
        }
        private void dgvCasos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            IdCasoSeleccionado = Convert.ToInt32(dgvCasos.Rows[e.RowIndex].Cells["ID"].Value);

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                string sql = "SELECT c.Numero_Caso, c.Relato, c.Fecha_Caso, c.Lugar_D, c.Departamento, e.Nombre_Estado, " +
                             "m.ID_Menor, m.Fecha_Desaparicion, r.ID_Denunciante, en.ID_Personal " +
                             "FROM CASO c " +
                             "LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado " +
                             "WHERE c.ID_Caso = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", IdCasoSeleccionado);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cmbMenor.SelectedValue = dr["ID_Menor"];
                    cmbDenunciante.SelectedValue = dr["ID_Denunciante"];
                    cmbEncargado.SelectedValue = dr["ID_Personal"];
                    cmbEstado.Text = dr["Nombre_Estado"].ToString();
                    cmbDepartamento.Text = dr["Departamento"].ToString();
                    txtNumeroCaso.Text = dr["Numero_Caso"].ToString();
                    txtLugar.Text = dr["Lugar_D"].ToString();
                    rtbDescripcion.Text = dr["Relato"].ToString();
                    dtpFechaDenuncia.Value = Convert.ToDateTime(dr["Fecha_Caso"]);
                    dtpFechaDesaparicion.Value = Convert.ToDateTime(dr["Fecha_Desaparicion"]);
                    lblModo.Text = "EDITANDO";
                }

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
            

        private void cmbPrioridad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblPrioridad_Click(object sender, EventArgs e)
        {

        }

        private void dtpFechaDesaparicion_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbMenor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            int idMenor;
            if (cmb.SelectedValue == null || !int.TryParse(cmb.SelectedValue.ToString(), out idMenor))
                return;

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT c.Numero_Caso FROM M_DESAPARECIDO m " +
                    "INNER JOIN CASO c ON c.ID_Caso = m.ID_Caso WHERE m.ID_Menor = @id", con);
                cmd.Parameters.AddWithValue("@id", idMenor);
                object r = cmd.ExecuteScalar();

                if (r != null && r != DBNull.Value)
                {
                    txtNumeroCaso.Text = r.ToString();
                }
                else
                {
                
                    SqlCommand cmd2 = new SqlCommand("SELECT ISNULL(MAX(ID_Caso),0)+1 FROM CASO", con);
                    int sig = Convert.ToInt32(cmd2.ExecuteScalar());
                    txtNumeroCaso.Text = "C-" + sig.ToString().PadLeft(4, '0');
                }
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error al buscar el número de caso: " + ex.Message);
            }
        }

        private void txtNumeroCaso_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbDenunciante_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpFechaDenuncia_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rtbDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvCasos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumeroCaso.Text))
            {
                MessageBox.Show("Seleccione o registre un caso primero.");
                return;
            }

            using (PrintPreviewDialog vista = new PrintPreviewDialog())
            {
                vista.Document = documento;
                vista.Width = 900;
                vista.Height = 700;
                vista.ShowDialog();
            }

        }
        private void Documento_PrintPAge(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;

            using (Font titulo = new Font("Arial", 24, FontStyle.Bold))
            using (Font subtitulo = new Font("Arial", 16, FontStyle.Bold))
            using (Font texto = new Font("Arial", 14, FontStyle.Bold))
            using (StringFormat formato = new StringFormat())
            {
                formato.Trimming = StringTrimming.Word;
                formato.FormatFlags = StringFormatFlags.LineLimit;

                int x = area.Left;
                int y = area.Top;
                int ancho = area.Width;
                DataTable datosMenor = ObtenerDatosMenor();

                if (datosMenor.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron datos del menor para este caso.");
                    e.HasMorePages = false;
                    return;
                }

                DataRow menor = datosMenor.Rows[0];

                g.DrawString("ALERTA: MENOR DESAPARECIDO",
                              titulo, Brushes.DarkRed, x, y);
                y += 45;
                g.DrawString("Número de caso: " + txtNumeroCaso.Text,
                              subtitulo, Brushes.Black, x, y);

                y += 35;
                g.DrawLine(Pens.DarkRed, x, y, x + ancho, y);
                y += 20;
                string ruta = ObtenerRutaFotografia();

                if (!string.IsNullOrWhiteSpace(ruta) &&
                    System.IO.File.Exists(ruta))
                {
                    using (Image foto = Image.FromFile(ruta))
                    {
                        int anchoFoto = 180;
                        int altoFoto = 220;
                        int xFoto = (e.MarginBounds.Width - anchoFoto) / 2
                                        + e.MarginBounds.Left;

                        g.DrawImage(foto, x, y, anchoFoto, altoFoto);
                    }
                }
                else
                {
                    g.DrawString("Fotografía no disponible",
                        texto, Brushes.Gray, x, y);
                }
                y += 235;
                g.DrawString("INFORMACIÓN DEL MENOR",
                              subtitulo, Brushes.DarkRed, x, y);
                y += 28;

                string Nombre =
                        menor["Nombres"] == DBNull.Value
                        ? "No registrado"
                        : menor["Nombres"].ToString();

                string ApellidoP =
                        menor["ApellidoP"] == DBNull.Value
                        ? "No registrado"
                        : menor["ApellidoP"].ToString();
                string ApellidoM =
                        menor["ApellidoM"] == DBNull.Value
                        ? "No registrado"
                        : menor["ApellidoM"].ToString();

                g.DrawString("Nombre: " + Nombre + " " + ApellidoP + " " + ApellidoM,
    texto, Brushes.Black, x, y);

                y += 25;

                

                if (datosMenor.Rows.Count > 0)
                {
                    

                    string edad = "No registrada";

                    if (menor["Fecha_Nacimiento"] != DBNull.Value)
                    {
                        DateTime nacimiento =
                            Convert.ToDateTime(menor["Fecha_Nacimiento"]);

                        DateTime hoy = DateTime.Today;


                        int anios = hoy.Year - nacimiento.Year;

                        if (nacimiento.Date > hoy.AddYears(-anios))
                            anios--;

                        edad = anios + " años";
                    }

                    string nacionalidad =
                        menor["Nacionalidad"] == DBNull.Value
                        ? "No registrada"
                        : menor["Nacionalidad"].ToString();

                    string senas =
                        menor["Senas_Particulares"] == DBNull.Value
                        ? "No registradas"
                        : menor["Senas_Particulares"].ToString();

                    g.DrawString("Edad: " + edad,
                                  texto, Brushes.Black, x, y);
                    y += 25;
                    string Estatura =
                       menor["Estatura"] == DBNull.Value
                       ? "No registrado"
                       : menor["Estatura"].ToString();
                    g.DrawString("Estatura: " + Estatura,
                                  texto, Brushes.Black, x, y);
                    y += 25;

                    g.DrawString("Nacionalidad: " + nacionalidad,
                                  texto, Brushes.Black, x, y);
                    y += 25;
                    g.DrawString("Señas particulares:",
                                  texto, Brushes.Black, x, y);

                    y += 25;
                    RectangleF rectSenas = new RectangleF(
                        x, y, ancho, 55);
                    g.DrawString(senas, texto,
                        Brushes.Black, rectSenas, formato);
                    y += 65;
                }
                g.DrawString("Fecha de desaparición: " +
                              dtpFechaDesaparicion.Value.ToShortDateString(),
                              texto, Brushes.Black, x, y);
                y += 35;
                g.DrawString("LUGAR DE LA DESAPARICIÓN",
                              subtitulo, Brushes.DarkRed, x, y);
                y += 28;
                RectangleF rectLugar = new RectangleF(x, y, ancho, 50);
                g.DrawString(txtLugar.Text, texto,
                    Brushes.Black, rectLugar, formato);
                y += 60;
                g.DrawString("DESCRIPCIÓN",
                              subtitulo, Brushes.DarkRed, x, y);
                y += 30;
                RectangleF rectRelato = new RectangleF(
                    x, y, ancho, area.Bottom - y - 50);
                g.DrawString(rtbDescripcion.Text, texto,
                    Brushes.Black, rectRelato, formato);
                y += (int)rectRelato.Height + 20;
                    g.DrawString("NUMERO DE CONTACTO",
                              subtitulo, Brushes.DarkRed, x, y);
                y += 28;
                string telefono = ObtenerTelefonoDenunciante();
                g.DrawString("Teléfono: " + telefono,
                              texto, Brushes.Black, x, y);

                e.HasMorePages = false;
            }
        }
        private string ObtenerRutaFotografia()
        {
            using (SqlConnection con = ConexionBD.Conectar())
            {
                con.Open();

                string sql = @"SELECT m.Fotografia
                       FROM M_DESAPARECIDO m
                       INNER JOIN CASO c ON c.ID_Caso = m.ID_Caso
                       WHERE c.Numero_Caso = @numero";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@numero", txtNumeroCaso.Text.Trim());

                    object resultado = cmd.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                        return "";

                    return resultado.ToString();
                }
            }

        }
        private string ObtenerTelefonoDenunciante()
        {
            using (SqlConnection con = ConexionBD.Conectar())
            {
                con.Open();

                string sql = @"
            SELECT d.Telefono
            FROM CASO c
            INNER JOIN REPORTA r ON r.ID_Caso = c.ID_Caso
            INNER JOIN DENUNCIANTE d
                ON d.ID_Denunciante = r.ID_Denunciante
            WHERE c.Numero_Caso = @numero";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@numero", txtNumeroCaso.Text.Trim());

                    object resultado = cmd.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                        return "No disponible";

                    return resultado.ToString();
                }
            }

        }
        private DataTable ObtenerDatosMenor()
        {
            using (SqlConnection con = ConexionBD.Conectar())
            {
                con.Open();

                string sql = @"
            SELECT
                m.Fecha_Nacimiento,
                m.Senas_Particulares,
                m.Nacionalidad,
                m.Nombres,
                m.ApellidoP,
                m.ApellidoM,
                m.Estatura
            FROM M_DESAPARECIDO m
            INNER JOIN CASO c ON c.ID_Caso = m.ID_Caso
            WHERE c.Numero_Caso = @numero";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@numero", txtNumeroCaso.Text.Trim());

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable tabla = new DataTable();
                        da.Fill(tabla);
                        return tabla;
                    }
                }
            }
        }
    }
    
}
