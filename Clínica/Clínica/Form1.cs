using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Clínica
{
    public partial class lstCola : Form
    {
        // tipos de urgencia para ordenar la atencion
        public enum Urgencia { Emergencia = 0, Urgente = 1, Regular = 2 }

        public class Paciente
        {
            public int Id { get; set; }                 // identificador interno
            public string Nombre { get; set; }          // nombre del paciente
            public Urgencia Urgencia { get; set; }      // nivel de urgencia
            public long OrdenLlegada { get; set; }      // orden real de llegada para desempate
            public override string ToString() => $"{Id:D4} - {Nombre} - {Urgencia}";
        }

        // comparador para definir la prioridad en la cola
        private class ComparadorPacientes : IComparer<Paciente>
        {
            public int Compare(Paciente a, Paciente b)
            {
                // manejo de casos especiales por seguridad
                if (ReferenceEquals(a, b)) return 0;
                if (a is null) return -1;
                if (b is null) return 1;

                // primero por urgencia donde emergencia va antes
                int c = a.Urgencia.CompareTo(b.Urgencia);
                if (c != 0) return c;

                // luego por nombre sin importar mayusculas
                c = string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCultureIgnoreCase);
                if (c != 0) return c;

                // por ultimo por llegada para mantener orden estable
                return a.OrdenLlegada.CompareTo(b.OrdenLlegada);
            }
        }

        // diccionario de colas por especialidad
        private readonly Dictionary<string, SortedSet<Paciente>> colas =
            new Dictionary<string, SortedSet<Paciente>>();
        // lista general para operaciones con lista
        private readonly List<Paciente> listaPacientes = new List<Paciente>();
        // contador para ids consecutivos
        private int siguienteId = 1;
        // contador para llegada creciente
        private long contadorLlegada = 0;

        public lstCola()
        {
            InitializeComponent();                 // inicia la interfaz
            InicializarEspecialidades();           // llena el combo de especialidades
            InicializarUrgencias();                // llena el combo de urgencias
            // cuando cambie la especialidad se refrescan ambas vistas
            cmbEspecialidad.SelectedIndexChanged += (s, e) =>
            {
                var esp = cmbEspecialidad.Text;
                ActualizarCola(esp);
                ActualizarVistaAlfabetica(esp);
            };
            // conecta el boton de orden alfabetico si no se hizo en el diseñador
            btnOrdenarAlfabetico.Click += btnOrdenarAlfabetico_Click;
        }

        // llena las especialidades disponibles
        private void InicializarEspecialidades()
        {
            cmbEspecialidad.Items.Clear();
            cmbEspecialidad.Items.AddRange(new[] { "Pediatría", "Cardiología", "Odontología", "Neurología" });
            if (cmbEspecialidad.Items.Count > 0) cmbEspecialidad.SelectedIndex = 0;
        }

        // llena las urgencias disponibles
        private void InicializarUrgencias()
        {
            cmbUrgencia.Items.Clear();
            cmbUrgencia.Items.AddRange(new[] { "Emergencia", "Urgente", "Regular" });
            cmbUrgencia.SelectedIndex = 2; // valor por defecto regular
        }

        // lee la urgencia elegida en el combo y la convierte al enum
        private Urgencia LeerUrgenciaDeCombo()
        {
            var sel = (cmbUrgencia.SelectedItem ?? "Regular").ToString();
            if (sel == "Emergencia") return Urgencia.Emergencia;
            if (sel == "Urgente") return Urgencia.Urgente;
            return Urgencia.Regular;
        }

        // crea una cola ordenada con el comparador personalizado
        private SortedSet<Paciente> CrearCola() => new SortedSet<Paciente>(new ComparadorPacientes());

        // agrega un paciente nuevo a la especialidad elegida
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string especialidad = cmbEspecialidad.Text?.Trim();
            string nombre = txtNombrePaciente.Text?.Trim();

            // validacion de datos basicos
            if (string.IsNullOrWhiteSpace(especialidad) || string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Seleccione una especialidad y escriba el nombre del paciente.");
                return;
            }

            // arma el registro del paciente
            var p = new Paciente
            {
                Id = siguienteId++,
                Nombre = nombre,
                Urgencia = LeerUrgenciaDeCombo(),
                OrdenLlegada = contadorLlegada++,
            };

            // crea la cola de la especialidad si aun no existe
            if (!colas.ContainsKey(especialidad))
                colas[especialidad] = CrearCola();

            // entra a la cola con prioridad definida por el comparador
            colas[especialidad].Add(p);
            // tambien queda en la lista general para otras operaciones
            listaPacientes.Add(p);

            // refresca la vista por prioridad y la vista alfabetica
            ActualizarCola(especialidad);
            ActualizarVistaAlfabetica(especialidad);

            // deja listo para escribir otro nombre
            txtNombrePaciente.Clear();
            txtNombrePaciente.Focus();
        }

        // atiende al siguiente paciente segun la prioridad
        private void btnAtender_Click(object sender, EventArgs e)
        {
            string especialidad = cmbEspecialidad.Text?.Trim();
            // valida que exista la cola y que tenga elementos
            if (string.IsNullOrWhiteSpace(especialidad) || !colas.ContainsKey(especialidad) || colas[especialidad].Count == 0)
            {
                MessageBox.Show("No hay pacientes en la cola.");
                return;
            }

            // toma el primero de la cola segun la prioridad definida
            var cola = colas[especialidad];
            Paciente atendido = cola.Min;
            cola.Remove(atendido);

            // notifica a quien se atendio
            MessageBox.Show($"Paciente atendido: {atendido}");
            // vuelve a pintar ambas vistas
            ActualizarCola(especialidad);
            ActualizarVistaAlfabetica(especialidad);
        }

        // actualiza la vista por prioridad en la lista principal
        private void ActualizarCola(string especialidad)
        {
            listBox1.Items.Clear();

            // agrega los pacientes ya ordenados por el comparador
            if (!string.IsNullOrWhiteSpace(especialidad) && colas.ContainsKey(especialidad))
            {
                foreach (var p in colas[especialidad])
                    listBox1.Items.Add(p.ToString());
            }

            // intenta actualizar la barra de estado si existe
            try
            {
                statusInfo.Items.Clear();
                statusInfo.Items.Add($"Pacientes en cola: {listBox1.Items.Count}");
            }
            catch { /* si no hay barra de estado se ignora sin drama */ }
        }

        // actualiza la vista alfabetica independiente de la urgencia
        private void ActualizarVistaAlfabetica(string especialidad)
        {
            listBox2.Items.Clear();

            // si no hay cola para esa especialidad no hay nada que mostrar
            if (string.IsNullOrWhiteSpace(especialidad) || !colas.ContainsKey(especialidad))
                return;

            // arma una lista temporal para ordenar por nombre y mantener estabilidad
            var lista = colas[especialidad].ToList();
            lista.Sort((a, b) =>
            {
                int c = string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCultureIgnoreCase);
                if (c != 0) return c;
                return a.OrdenLlegada.CompareTo(b.OrdenLlegada);
            });

            // carga la lista alfabetica en pantalla
            foreach (var p in lista)
                listBox2.Items.Add(p.ToString());
        }

        // boton para forzar un refresco alfabetico
        private void btnOrdenarAlfabetico_Click(object sender, EventArgs e)
        {
            string especialidad = cmbEspecialidad.Text?.Trim();
            ActualizarVistaAlfabetica(especialidad);
            MessageBox.Show("Vista alfabética actualizada sin prioridad de urgencia.");
        }

        // menu agregar a la lista general sin pasar por la cola
        private void agregarElementoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string nombre = Interaction.InputBox("Ingrese nombre para agregar a la lista general:", "Agregar").Trim();
            if (string.IsNullOrWhiteSpace(nombre)) return;

            var p = new Paciente
            {
                Id = siguienteId++,
                Nombre = nombre,
                Urgencia = Urgencia.Regular,
                OrdenLlegada = contadorLlegada++,
            };
            listaPacientes.Add(p);
            MessageBox.Show($"Agregado a la lista general: {p}");
        }

        // menu eliminar primer elemento que coincida por nombre en la lista general
        private void eliminarElementoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string eliminar = Interaction.InputBox("Nombre a eliminar (primera coincidencia):", "Eliminar").Trim();
            if (string.IsNullOrEmpty(eliminar)) return;

            int idx = listaPacientes.FindIndex(x => x.Nombre.Equals(eliminar, StringComparison.CurrentCultureIgnoreCase));
            if (idx >= 0)
            {
                var quitado = listaPacientes[idx];
                listaPacientes.RemoveAt(idx);
                MessageBox.Show($"Eliminado: {quitado}");
            }
            else
            {
                MessageBox.Show("No se encontró en la lista.");
            }
        }

        // menu ordenar la lista general por nombre
        private void ordenarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listaPacientes.Sort((a, b) =>
                string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCultureIgnoreCase));
            MessageBox.Show("Lista general ordenada alfabéticamente.");
        }

        // menu buscar un nombre exacto en la lista general
        private void buscarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string buscar = Interaction.InputBox("Nombre a buscar:", "Buscar").Trim();
            if (string.IsNullOrEmpty(buscar)) return;

            bool existe = listaPacientes.Exists(p => p.Nombre.Equals(buscar, StringComparison.CurrentCultureIgnoreCase));
            MessageBox.Show(existe ? "Encontrado en la lista." : "No existe en la lista.");
        }

        // menu limpiar toda la lista general
        private void limpiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listaPacientes.Clear();
            MessageBox.Show("Lista general limpiada.");
        }

        // menu mostrar el contenido actual de la lista general
        private void mostrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listaPacientes.Count == 0)
            {
                MessageBox.Show("No hay pacientes en la lista.");
                return;
            }

            string contenido = string.Join(Environment.NewLine, listaPacientes.Select(p => p.ToString()));
            MessageBox.Show("Pacientes en lista:\n" + contenido);
        }
    }
}