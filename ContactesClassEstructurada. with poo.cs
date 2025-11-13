  namespace ContactesApp
{
    class Contacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }

        public Contacto(int id, string nombre, string telefono, string email, string direccion)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
        }
    }

    class Agenda
    {
        private System.Collections.Generic.List<Contacto> contactos = new System.Collections.Generic.List<Contacto>();

        public void Agregar()
        {
            System.Console.WriteLine("Vamos a agregar un contacto.");

            int id = contactos.Count + 1;

            System.Console.Write("Nombre: ");
            string nombre = System.Console.ReadLine();

            System.Console.Write("Teléfono: ");
            string telefono = System.Console.ReadLine();

            System.Console.Write("Email: ");
            string email = System.Console.ReadLine();

            System.Console.Write("Dirección: ");
            string direccion = System.Console.ReadLine();

            contactos.Add(new Contacto(id, nombre, telefono, email, direccion));

            System.Console.WriteLine("Contacto agregado correctamente.\n");
        }

        public void Ver()
        {
            if (contactos.Count == 0)
            {
                System.Console.WriteLine("La agenda está vacía.\n");
                return;
            }

            System.Console.WriteLine("Id | Nombre | Teléfono | Email | Dirección");
            System.Console.WriteLine("-------------------------------------------");

            foreach (var c in contactos)
            {
                System.Console.WriteLine(c.Id + " | " + c.Nombre + " | " + c.Telefono + " | " + c.Email + " | " + c.Direccion);
            }

            System.Console.WriteLine();
        }

        public void Buscar()
        {
            System.Console.Write("Ingrese el Id del contacto a buscar: ");
            int id = System.Convert.ToInt32(System.Console.ReadLine());

            Contacto encontrado = null;
            foreach (var c in contactos)
            {
                if (c.Id == id)
                {
                    encontrado = c;
                    break;
                }
            }

            if (encontrado == null)
            {
                System.Console.WriteLine("Contacto no encontrado.\n");
            }
            else
            {
                System.Console.WriteLine("Nombre: " + encontrado.Nombre);
                System.Console.WriteLine("Teléfono: " + encontrado.Telefono);
                System.Console.WriteLine("Email: " + encontrado.Email);
                System.Console.WriteLine("Dirección: " + encontrado.Direccion + "\n");
            }
        }

        public void Editar()
        {
            Ver();

            System.Console.Write("Ingrese el Id del contacto a editar: ");
            int id = System.Convert.ToInt32(System.Console.ReadLine());

            Contacto c = null;
            foreach (var contacto in contactos)
            {
                if (contacto.Id == id)
                {
                    c = contacto;
                    break;
                }
            }

            if (c == null)
            {
                System.Console.WriteLine("Contacto no encontrado.\n");
                return;
            }

            System.Console.Write("Nuevo Nombre (" + c.Nombre + "): ");
            string nuevoNombre = System.Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre)) c.Nombre = nuevoNombre;

            System.Console.Write("Nuevo Teléfono (" + c.Telefono + "): ");
            string nuevoTelefono = System.Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoTelefono)) c.Telefono = nuevoTelefono;

            System.Console.Write("Nuevo Email (" + c.Email + "): ");
            string nuevoEmail = System.Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoEmail)) c.Email = nuevoEmail;

            System.Console.Write("Nueva Dirección (" + c.Direccion + "): ");
            string nuevaDireccion = System.Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevaDireccion)) c.Direccion = nuevaDireccion;

            System.Console.WriteLine("Contacto actualizado correctamente.\n");
        }

        public void Eliminar()
        {
            Ver();

            System.Console.Write("Ingrese el Id del contacto a eliminar: ");
            int id = System.Convert.ToInt32(System.Console.ReadLine());

            Contacto c = null;
            foreach (var contacto in contactos)
            {
                if (contacto.Id == id)
                {
                    c = contacto;
                    break;
                }
            }

            if (c == null)
            {
                System.Console.WriteLine("Contacto no encontrado.\n");
                return;
            }

            System.Console.WriteLine("¿Desea eliminar este contacto? 1. Sí  2. No");
            int opcion = System.Convert.ToInt32(System.Console.ReadLine());

            if (opcion == 1)
            {
                contactos.Remove(c);
                System.Console.WriteLine("Contacto eliminado correctamente.\n");
            }
            else
            {
                System.Console.WriteLine("Operación cancelada.\n");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Mi Agenda Perrón");
            System.Console.WriteLine("Bienvenido a tu lista de contactos\n");

            Agenda agenda = new Agenda();
            bool running = true;

            while (running)
            {
                System.Console.WriteLine("1. Agregar Contacto");
                System.Console.WriteLine("2. Ver Contactos");
                System.Console.WriteLine("3. Buscar Contacto");
                System.Console.WriteLine("4. Modificar Contacto");
                System.Console.WriteLine("5. Eliminar Contacto");
                System.Console.WriteLine("6. Salir");
                System.Console.Write("Elige una opción: ");

                int opcion = System.Convert.ToInt32(System.Console.ReadLine());
                System.Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        agenda.Agregar();
                        break;
                    case 2:
                        agenda.Ver();
                        break;
                    case 3:
                        agenda.Buscar();
                        break;
                    case 4:
                        agenda.Editar();
                        break;
                    case 5:
                        agenda.Eliminar();
                        break;
                    case 6:
                        running = false;
                        break;
                    default:
                        System.Console.WriteLine("Opción no válida.\n");
                        break;
                }
            }
        }
    }
}
