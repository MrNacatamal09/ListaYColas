using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ej05
{
    public partial class Form1 : Form
    {
        // tipos de persona con el orden que define la prioridad
        public enum TipoPersona { AdultoMayor = 0, Empresarial = 1, Normal = 2 }

        // motivos del servicio en el banco
        public enum MotivoServicio { Deposito = 0, Retiro = 1, AperturaCuenta = 2, TarjetaDebito = 3, Otro = 4 }

        // estructura de cada cliente en la cola
        public class Cliente
        {
            public int Ticket { get; set; }          // numero de turno que va subiendo
            public string Nombre { get; set; }       // nombre tal cual lo escriben
            public TipoPersona Tipo { get; set; }    // quien es segun el tipo
            public MotivoServicio Motivo { get; set; } // motivo por el que vino
            public DateTime Llegada { get; set; }    // hora de llegada para respetar fifo

            // asi se muestra cada cliente en la lista
            public override string ToString()
                => $"T{Ticket:000} - {Nombre}  ({Tipo}, {Motivo})  {Llegada:HH:mm:ss}";
        }

        // aca guardo toda la cola en memoria usando una lista
        private readonly List<Cliente> cola = new List<Cliente>();

        // contador para generar el numero de ticket sin repetir
        private int contadorTicket = 0;

        public Form1()
        {
            InitializeComponent();   // inicializa los controles del formulario
            CargarCombos();          // cargo las opciones de los combos al iniciar
            btnAtender.Click += btnAtender_Click;
            btnMostrar.Click += btnMostrar_Click;
            btnOrdenAZ.Click += btnOrdenAZ_Click;
            btnMostrarPorMotivo.Click += btnMostrarPorMotivo_Click;
            
        }

        private void BtnMostrarPorMotivo_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnMostrar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CargarCombos()
        {
            // lleno el combo del tipo con los valores del enum
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoPersona));

            // lleno el combo del motivo con los valores del enum
            cmbMotivo.DataSource = Enum.GetValues(typeof(MotivoServicio));

            // el combo de filtro usa el mismo origen que el de motivos
            cmbFiltroMotivo.DataSource = Enum.GetValues(typeof(MotivoServicio));
        }

        // regla de orden para decidir a quien atender primero
        // primero tipo de persona luego motivo luego ticket
        private IOrderedEnumerable<Cliente> OrdenPrioridad(IEnumerable<Cliente> origen)
            => origen.OrderBy(c => c.Tipo)
                     .ThenBy(c => (int)c.Motivo)
                     .ThenBy(c => c.Ticket);

        // boton registrar agrega un nuevo cliente a la lista
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // aqui capturo el nombre que escribió la persona
            string nombre = txtCliente.Text.Trim();

            // si no escribieron nada detengo y aviso
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre del cliente.");
                return;
            }

            // armo el cliente con toda la info necesaria
            var cli = new Cliente
            {
                Ticket = ++contadorTicket,                          // este numero va subiendo para simular el turno
                Nombre = nombre,                                    // guardo el nombre
                Tipo = (TipoPersona)cmbTipo.SelectedItem,         // el tipo se toma del combo
                Motivo = (MotivoServicio)cmbMotivo.SelectedItem,    // el motivo se toma del combo
                Llegada = DateTime.Now                                // hora actual para fifo
            };

            // agrego el cliente al final de la lista
            cola.Add(cli);

            // limpio la caja para que puedan escribir otro
            txtCliente.Clear();

            // dejo el cursor listo para escribir rapido
            txtCliente.Focus();

            // muestro un estado con el total actual
            lblEstado.Text = $"Registrado {cli}. Total: {cola.Count}";

            // pinto la lista con el orden de llegada para ver la cola normal
            RefrescarLista(cola.OrderBy(c => c.Ticket));
        }

        // boton mostrar enseña la cola en orden de llegada
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // si no hay nadie limpio la lista y muestro aviso
            if (!cola.Any())
            {
                lstCola.Items.Clear();
                lblEstado.Text = "La cola está vacía.";
                return;
            }

            // orden por ticket para simular fifo
            RefrescarLista(cola.OrderBy(c => c.Ticket));

            // mensaje con el total en cola
            lblEstado.Text = $"En cola: {cola.Count}";
        }

        // boton atender saca solo al siguiente segun prioridad
        private void btnAtender_Click(object sender, EventArgs e)
        {
            // primero confirmo que exista al menos un cliente
            if (!cola.Any())
            {
                MessageBox.Show("No hay clientes en la cola.");
                return;
            }

            // tomo al siguiente aplicando la regla de prioridad
            var siguiente = OrdenPrioridad(cola).First();

            // busco la posicion exacta usando el ticket y remuevo solo a ese
            int idx = cola.FindIndex(c => c.Ticket == siguiente.Ticket);
            if (idx >= 0)
                cola.RemoveAt(idx);   // remuevo un unico elemento y listo

            // dejo un mensaje para saber quien se esta atendiendo
            lblEstado.Text = $"Atendiendo: {siguiente}";

            // refresco la vista usando el orden de llegada
            RefrescarLista(cola.OrderBy(c => c.Ticket));
        }

        // boton orden a z para ver la cola por nombre
        private void btnOrdenAZ_Click(object sender, EventArgs e)
        {
            // si la lista esta vacia no hago nada
            if (!cola.Any()) return;

            // ordeno por nombre sin diferenciar mayuscula o minuscula
            RefrescarLista(cola.OrderBy(c => c.Nombre, StringComparer.CurrentCultureIgnoreCase));

            // aviso que la vista esta en orden alfabetico
            lblEstado.Text = "Vista ordenada alfabéticamente (A-Z).";
        }

        // boton orden por prioridad para ver como se atenderia
        private void btnOrdenPrioridad_Click(object sender, EventArgs e)
        {
            // si no hay clientes no hay nada que ordenar
            if (!cola.Any()) return;

            // muestro la lista segun las reglas de prioridad
            RefrescarLista(OrdenPrioridad(cola));

            // dejo claro el criterio que se aplico
            lblEstado.Text = "Vista por prioridad (Tipo > Motivo > Ticket).";
        }

        // boton para ver solo los que tienen cierto motivo
        private void btnMostrarPorMotivo_Click(object sender, EventArgs e)
        {
            // tomo el motivo seleccionado en el combo de filtro
            var motivo = (MotivoServicio)cmbFiltroMotivo.SelectedItem;

            // me quedo con los del motivo elegido en orden de llegada
            var subset = cola.Where(c => c.Motivo == motivo).OrderBy(c => c.Ticket);

            // pinto solo ese grupo
            RefrescarLista(subset);

            // muestro cuantos hay en ese motivo
            lblEstado.Text = $"Motivo: {motivo}. Cantidad: {subset.Count()}";
        }

        // busqueda en vivo por nombre si agregas un textbox llamado txtBuscar
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            // saco el texto del control que dispara el evento
            var tb = sender as TextBox;
            string q = tb?.Text?.Trim() ?? string.Empty;

            // si esta vacio vuelvo a la cola completa por llegada
            if (string.IsNullOrEmpty(q))
            {
                RefrescarLista(cola.OrderBy(c => c.Ticket));
                lblEstado.Text = "Mostrando cola completa.";
                return;
            }

            // filtro los que contengan el texto sin importar mayusculas
            var res = cola.Where(c => c.Nombre.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0)
                          .OrderBy(c => c.Nombre, StringComparer.CurrentCultureIgnoreCase);

            // pinto el resultado de la busqueda
            RefrescarLista(res);

            // cuento cuantas coincidencias hubo
            lblEstado.Text = $"Coincidencias para \"{q}\": {res.Count()}";
        }

        // este metodo dibuja el listado en la lista visual
        private void RefrescarLista(IEnumerable<Cliente> items)
        {
            // hago una copia rapida para evitar efectos raros al enumerar
            var snapshot = items.ToList();

            // limpio la lista visible y vuelvo a cargarla con los datos
            lstCola.Items.Clear();
            foreach (var c in snapshot)
                lstCola.Items.Add(c.ToString());
        }
    }
}