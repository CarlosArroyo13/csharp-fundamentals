// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, Carlos!");
// Console.WriteLine("Estoy aprendiendo C#");

// // Variables
// Variables.Ejecutar();

// // sin static
// Variables v = new Variables();
// v.EjecutarSinInstansiar();


// // Interpolación
// Interpolacion.Interpolar();

// Interpolacion i = new Interpolacion();
// i.InterpolarSinInstanciar();

// // Tipos de decimales (Precisos y no precisos)
// Decimales.UsandoDouble();
// Decimales.UsandoDecimal();

// // Input en C#
// Input.Ejecutar();
// Input.Nullable();
// Input.Seguro();

// // Condiciones
// Condiciones.Ejecutar();
// Condiciones.CondicionMultiple();
// Condiciones.CondicionConOperadorAND();
// Condiciones.CondicionConOperadorOR();
// Condiciones.CondicionesAndOR();

// Switch
// Switch.Switche();
// Switch.SwitchAgrupado();
// Switch.SwitchExpression();

// Ternario
// Ternario.OperadorTernario();
// Ternario.TernarioAnidado();
// Ternario.EvaluarCalificacion();

// Ciclos
// Loops.CicloFor();
// Loops.CicloForeach();
// Loops.CicloWhile();
// Loops.ForeachVsFor();
// Loops.WithBreak();
// Loops.WithContinue();
// Loops.CicloDoWhile();

// Operadores aritmeticos
// Operadores.OperadoresAritmeticos();
// Operadores.OperadoresAsignacion();
// Operadores.OperadoresComparacion();
// Operadores.OperadoresNOT();
// Operadores.TipoVariable();
// Operadores.MetodosMath();

// Metodos
//Metodos.Ejecutar();

// Metodos Strings
// Strings.UpperANDLower();
// Strings.MetodoCotains();
// Strings.MetodoReplace();
// Strings.MetodoTrim();
// Strings.MetodoSplit();
// Strings.MetodoSubstring();
// Strings.MetodoLength();
// Strings.MetodosStartsWithANDEndsWith();
// Strings.MetodoIndexOf();
// Strings.MetodoIsNullWhiteSpace();
// Strings.MetodoCapitalize();
// Strings.MetodoEquals();
// Strings.MetodoToCharArray();
// Strings.MetodoJoin();
// Strings.MetodoInsert();
// Strings.MetodoRemove();
// Strings.MetodoPadLeftANDPadRight();
// Strings.MetodoStringFormat();

// Arrays en C#
// Arrays.EstructuraArray();
// Arrays.ArrayANDFor();
// Arrays.ArrayANDForEach();
// Arrays.ArrayModificarElementos();
// Arrays.ArraysVacios();
// Arrays.ArraysMultidimensionales();
// Arrays.ArrayReverse();
// Arrays.ArraySort();
// Arrays.ArrayIndexOf();
// Arrays.ArrayExists();
// Arrays.ArrayFind();
// Arrays.ArrayResize();
// Arrays.ArrayCopy();
// Arrays.ArrayClear();

// List<T>
// Listas.EstructuraList();
// Listas.ListaCount();
// Listas.ListaIndixes();
// Listas.ListaRemove();
// Listas.ListaAdd();
// Listas.ListaInsert();
// Listas.ListaRemoveAt();
// Listas.ListaContains();
// Listas.ListaFind();
// Listas.ListaExist();
// Listas.ListaClear();
// Listas.ListaInicializando();
// Listas.ListaConFor();
// Listas.ListaConEnteros();
// Listas.ListaSort();
// Listas.ListaReverse();
// Listas.ListasIndexOf();
// Listas.ListasFindAll();
// Listas.ListaRemoveAll();
// Listas.ListaAddRange();
// Listas.ListaRemoveRange();
// Listas.ListaToArray();

// LINQ Basico
// LINQ.LINQWhere();
// LINQ.LINQFirst();
// LINQ.LINQFirstOrDefault();
// LINQ.LINQAny();
// LINQ.LINQSelect();
// LINQ.LINQEncadenar();
// LINQ.LINQOrderBy();
// LINQ.LINQOrderByDescending();
// LINQ.LINQToList();
// LINQ.LINQCount();
// LINQ.LINQTake();
// LINQ.LINQSkip();
// LINQ.LINQDistinct();

// ========= POO Aqui inicia =============
// Persona persona1 = new Persona();

// persona1.Nombre = "Carlos";
// persona1.Edad = 30;

// Console.WriteLine(persona1.Nombre);
// Console.WriteLine(persona1.Edad);
// persona1.Saludar();

// Persona persona2 = new Persona();

// persona2.Nombre = "Ana";
// persona2.Edad = 25;

// persona2.Saludar();

// Persona persona1 = new Persona("Maryfer", 28);

// persona1.Saludar();

// Persona1 persona1 = new Persona1("Carlos", 30);

// Console.WriteLine(persona1.Nombre); // Carlos, se hace un get
// persona1.Edad = 35;

// Console.WriteLine(persona1.Edad);

// CuentaBancaria cuenta1 = new CuentaBancaria("Carlos", 5000);

// cuenta1.MostrarCuenta();

// cuenta1.Saldo = -1000;

// Console.WriteLine(cuenta1.Saldo);

// Probando propiedad Titular con private set;
// CuentaBancaria cuenta2 = new CuentaBancaria("Maryfer", 3000);
// cuenta2.Titular = "Ana"; // Esto indica error porque la propiedad set es privada y no se puede acceder desde un objeto

// cuenta1.Depositar(2000);
// cuenta1.MostrarCuenta();

// Void --> cuando necesitas objeto y no retornar valor
// Persona5 persona = new Persona5();

// persona.Nombre = "Carlos";

// persona.Saludar();


// Metodo normal (int/string/bool) --> Necesita objeto(new) y si retorna valor
// Persona6 persona = new Persona6();

// persona.Edad = 30;

// int edad = persona.ObtenerEdad(); // Al retornar valor, es posible guardarlo en una variable
// Console.WriteLine(edad);

// static void --> No requiere objeto, se llama desde clase y no retorna valor
// Utilidades.MostrarMensaje();

// Static + Metodo normal --> No requiere objeto, se llama desde la clase y si retorna un valor
// int resultado = Calculadora.Sumar(5, 5);
// Console.WriteLine(resultado);

// POO Videojuego
// Videojuego jugador1 = new Videojuego("Mario", 100);

// jugador1.RecibirDanio(30);

// int vidasActuales = jugador1.ObtenerVidas();

// Console.WriteLine($"Vidas restantes {vidasActuales}");

// bool vivo = jugador1.EstaVivo();

// Console.WriteLine(vivo);

// jugador1.RecibirDanio(100);

// Console.WriteLine(jugador1.EstaVivo());

// int vidasNuevas = jugador1.Curar(50);

// Console.WriteLine($"Vidas actuales: {vidasNuevas}");

// int volveraCurar = jugador1.Curar(50);

// Console.WriteLine($"Vidas actuales: {volveraCurar}");

// int curarDeNuevo = jugador1.Curar();

// Console.WriteLine($"Vidas actuales: {curarDeNuevo}");

// POO empleado
// Empleado empleado1 = new Empleado("Carlos", 15000);

// Console.WriteLine(empleado1.Nombre);

// empleado1.MostrarSalario();
// Console.WriteLine(empleado1.salario); // Al ser una propiedad private, no permite acceder al valor
// Console.WriteLine(empleado1.SalarioAnual);
// empleado1.SalarioAnual = 999999; // Al no contar con set, no puede ser reasignada
// empleado1.Nombre = "Pedro"; // Al ser la propiedad privada para set, no es accesible para cambio, el constructor si puede tener acceso
// empleado1.ValidarSalario(1000); // Error, al ser un metodo privado no se debería acceder a él.
// empleado1.ActualizarSalario(20000);

// empleado1.MostrarSalario();

// POO Clase Animal, Perro, Gato
// Perro perro1 = new Perro();
// perro1.Nombre = "Max";
// perro1.Comer();
// perro1.Ladrar();
// Gato gato1 = new Gato();
// gato1.Nombre = "Michi";
// gato1.Comer();
// gato1.Maullar();

// Polimorfismo, Referencia: Animal, Objeto creado Perro, el Objeto Perro
// unicamente puede usar lo contenido en Clase Animal.
// Animal animal1 = new Perro();
// animal1.Nombre = "Rocky";
// animal1.Comer();
// animal1.Ladrar(); // Error

/*
El polimorfismo puede guardar objetos especificos
dentro de tipos generales,
*/
// Vehiculo vehiculo1 = new Carro();
// vehiculo1.Encender();
// vehiculo1.AbrirMaletero(); // Error

// Virtual, Override y Base
/*
Virtual:Puede sobrescribirse
Override: Reemplaza/extiende
Base: Usa comportamiento padre
*/
/*
De esta manera se heredan comportamientos(un mismo
metodos) pero personalizado para cada hijo.
*/
//

// Polimorfismo con listas
// List<EmpleadoBase> empleados = new List<EmpleadoBase>();

// empleados.Add(new Desarrollador { Nombre = "Carlos" });

// empleados.Add(new Disenador { Nombre = "Ana" });

// foreach (EmpleadoBase empleado in empleados)
// {
//     empleado.Trabajar();
// }

// List<Notificacion> notificaciones = new List<Notificacion>();

// notificaciones.Add(new EmailNotificacion());
// notificaciones.Add(new SmsNotificacion());

// foreach (Notificacion notificacion in notificaciones)
// {
//   notificacion.Enviar();
// }

// List<EmpleadoEmpresa> empleados1 = new List<EmpleadoEmpresa>();

// empleados1.Add(new Gerente { Nombre = "Carlos" });

// empleados1.Add(new Developer { Nombre = "Ana" });

// foreach (EmpleadoEmpresa empleado in empleados1)
// {
//     Console.WriteLine($"{empleado.Nombre}: {empleado.CalcularBono()}");
// }

// Motocicleta moto1 = new Motocicleta();
// moto1.Mover();

// Clases abstractas
// List<PagoBase> pagos = new List<PagoBase>();

// pagos.Add(new PagoTarjeta { Monto = 500 });

// pagos.Add(new PagoPaypal { Monto = 1000 });

// foreach (PagoBase pago in pagos)
// {
//     pago.ProcesarPago();
// }

// Interfaces
// List<IVolador> voladores = new List<IVolador>();

// voladores.Add(new Ave());

// voladores.Add(new Avion());

// foreach (IVolador volador in voladores)
// {
//     volador.Volar();
// }

// // Segundo ejemplo de Interface
// List<IAnimal> animales = new List<IAnimal>();

// animales.Add(new PerroInterface());

// animales.Add(new GatoInterface());

// foreach (IAnimal animal in animales)
// {
//     animal.Comer();

//     animal.Dormir();

//     animal.HacerSonido();
// }

// // Tercer ejemplo de Interfaces
// List<IAutenticacion> autenticaciones = new List<IAutenticacion>();

// autenticaciones.Add(new GoogleAuth());

// autenticaciones.Add(new FacebookAuth());

// foreach (IAutenticacion auth in autenticaciones)
// {
//     auth.Login();

//     Console.WriteLine(auth.EstaAutenticado());

//     auth.Logout();
// }

// Dependency Injection(DI)
/*
Amarra una interfaz a un servicio exclusivo donde un día uses Gmail
y al otro dia quieras cambiar puede ser complicado, por eso nace
Dependency Injection
*/
// IEmailService gmail = new GmailService();
// NotificationService notification1 = new NotificationService(gmail);
// notification1.Notificar();

// IEmailService outlook = new OutlookService();
// NotificationService notification2 = new NotificationService(outlook);
// notification2.Notificar();

// // Ejemplo, para hacer DI en multiples servicios
// List<IEmailService> servicios = new List<IEmailService>();
// servicios.Add(new GmailService());
// servicios.Add(new OutlookService());
// servicios.Add(new SmsService());
// foreach (IEmailService servicio in servicios)
// {
//     NotificationService notification =
//         new NotificationService(servicio);
//     notification.Notificar();
// }

// Composicion
/*
Resolver todo con herencia no es funsional y al final,
eso termina generando arquitecturas dificiles de mantener.
recuerda: "Favorece composicion sobre herencia".
A veces es mejor usar objetos dentro de otros objetos,
por ejemplo, un Auto no es un motor, tiene un motor, entonces...
Auto: Motor sería una mala practica. Esto es reutilizacion
de composicion de objetos, no de herencia
*/
// Auto auto1 = new Auto();
// auto1.EncenderAuto();

// Aggregation
/*
Estudiante no depende de Universidad, si la clase universidad
desaparece, estudiante sigue existiendo, esto es aggregation
*/
// Estudiante estudiante1 = new Estudiante();
// estudiante1.Nombre = "Carlos";
// Estudiante estudiante2 = new Estudiante();
// estudiante2.Nombre = "Ana";
// List<Estudiante> lista = new List<Estudiante>();
// lista.Add(estudiante1);
// lista.Add(estudiante2);
// Universidad universidad =
//     new Universidad(lista);
// universidad.MostrarEstudiantes();

// Sealed
/*
Selaed: Bloquea herencia o sobreescritura.
Cuando deseamos que una clase no siga heredandose
o que siga sobreescribiendose.
*/
// Para este apartado revisar archivos de AdministradorSistema y Hacker
// Revisar archivos EmpleadoSealed, GerenteSealed y DirectorSealed.

// Readonly
/*
A veces existen datos que deberian asignarse
una vez y no deberían cambiar después.
Ejemplos: Id, RFC, CURP, Número empleado.
La diferencia con private set es que internamente
la clase puede modificarlo. por lo cual readonly
es mucho mas inmutable
*/
// UsuarioReadonly usuario1 = new UsuarioReadonly("ABC123");
// usuario1.MostrarId();
//usuario1.Id = "XYZ999"; // Error, readonly ya no permite cambios después de la inicialización

// Record
/*
Una clase tradicional al compararse normalmente compara
referencias o espacios de memoria por lo cual dos objetos de
la misma clase nunca serán iguales por la memoria compartida
será diferente, en cambio con record esto cambia y la
comparación es por contenido/datos. como el siguiente ejemplo.
*/
// UsuarioRecord usuario1 = new UsuarioRecord("Carlos", 30);
// UsuarioRecord usuario2 = new UsuarioRecord("Carlos", 30);
// Console.WriteLine(usuario1 == usuario2); // True
// Console.WriteLine(usuario1); // UsuarioRecord { Nombre = Carlos, Edad = 30 }

// UsuarioResponseRecord usuario3 =
//     new UsuarioResponseRecord(
//         1,
//         "Carlos",
//         "carlos@gmail.com",
//         30,
//         DateTime.Now
//     );

// UsuarioResponseRecord usuario4 =
//     new UsuarioResponseRecord(
//         1,
//         "Carlos",
//         "carlos@gmail.com",
//         30,
//         usuario3.FechaRegistro
//     );

// Console.WriteLine(usuario3);

//Console.WriteLine(usuario3 == usuario4);

// Sobrecarga de constructores
/*
Cuando tienes mas de un constructor en la clase, sobreescibes
dependiendo de los parametros que envíes.
*/
// Producto p1 = new Producto();
// Producto p2 = new Producto("Laptop");
// Producto p3 = new Producto("Monitor", 5000);
// p1.Mostrar();
// p2.Mostrar();
// p3.Mostrar();

// Constructor Chaining (this)
/*
Primero se ejecuta el this y después este
llama a un unico constructor para un unico
punto de inicializacion. entonces no habría
que modificar todos los constructores.
*/
// ConstructorChaining producto1 =
//     new ConstructorChaining();
// ConstructorChaining producto2 =
//     new ConstructorChaining("Laptop");
// ConstructorChaining producto3 =
//     new ConstructorChaining("Monitor", 5000);
// producto1.Mostrar();
// producto2.Mostrar();
// producto3.Mostrar();

//Base Constructor
/*
Es hermano de this pero actua diferente,
el pádre se construye primero, esto
ocurre cuando la clase padre tiene datos
obligatorios.
*/
// EmpleadoBaseConstructor empleado1 =
//     new EmpleadoBaseConstructor(
//         "Carlos",
//         30000
//     );

// Partial
/*
Utilizado para dividir una clase en varios archivos
muy usado en archivos con miles de lineas de codigo
dos archivos diferentes pero una misma clase.
El compilador las une automaticamente.
*/
// EmpleadoPartial empleado1 =
//     new EmpleadoPartial();
// empleado1.Nombre = "Carlos";
// empleado1.Edad = 30;
// empleado1.Saludar();

// Delegates
/*
Delegates permite guardar la referencia a un método,
de igual manera que lo hace una variable int, string, etc.
se utiliza para guardar referencias a metodos.
Los delegates existen cuando no quieres ejecutar un
metodo ahora, si no guardar su referencia para cuando
decidas usarlos.
*/
// DelegateBasico.Operacion operacion =
//     DelegateBasico.Sumar; // se guarda una referencia al metodo sumar
// int resultado = operacion(10, 5);
// Console.WriteLine(resultado);

// DelegateCalculadora.Operacion operacion; // Aqui se guarda la referencia al metodo.
// operacion = DelegateCalculadora.Sumar;
// Console.WriteLine(
//     operacion(10, 5)
// );
// operacion = DelegateCalculadora.Restar;
// Console.WriteLine(
//     operacion(10, 5)
// );
// operacion = DelegateCalculadora.Multiplicar;
// Console.WriteLine(
//     operacion(10, 5)
// );

// Multi-delegates
/*
Ejecutando mas de un delegate a la vez
*/
// DelegateMulticast.Notificacion notificacion;
// notificacion = DelegateMulticast.EnviarCorreo;
// notificacion += DelegateMulticast.EnviarSMS;
// notificacion += DelegateMulticast.RegistrarLog;
// notificacion(); // como podrás observar ahora esta referencia contiene los 3 metodos del delegate, por lo cual son ejecutados en una sola llamada

// Event
/*
Un event esta construido sobre un delegate
El event ocurre cuando tienes que notificar que
algo ocurra
*/
// EventoCompra compra =
//     new EventoCompra();
// compra.CompraRealizada +=
//     SuscriptoresCompra.EnviarCorreo;
// compra.CompraRealizada +=
//     SuscriptoresCompra.ActualizarInventario;
// compra.CompraRealizada +=
//     SuscriptoresCompra.RegistrarVenta;
// compra.Comprar();

// Segundo ejemplo de Event
// TicketEvent ticket = new TicketEvent();
// ticket.TicketCreado +=
//     TicketSubscribers.EnviarCorreo;
// ticket.TicketCreado +=
//     TicketSubscribers.RegistrarAuditoria;
// ticket.TicketCreado +=
//     TicketSubscribers.ActualizarDashboard;
// ticket.CrearTicket();

// Nullability
/*
string? = Esta variable puede contener null
nombre?.Length = Accede solo si nombre NO es null
?? = Null coalescing Operator, este es el mas usado en proyectos reales.
! = Null Forgiving Operator, el operador nullability mas peligroso
*/
//Caso A
// PersonaNull persona = new PersonaNull("Carlos");
// Console.WriteLine(persona.Nombre); // Existe regresa propiedad
// //Caso B
// PersonaNull? persona1 = null; // Persona puede ser null
// //Console.WriteLine(persona1.Nombre); // Error, app explota
// //Caso C
// Console.WriteLine(persona1?.Nombre); // null
// // usando ??
// NullCoalescing.Ejecutar(); // Usuario Invitado
// // Otro ejemplo usando ??
// //Caso 1
// PersonaNull? persona2 = null;
// string nombreMostrar = persona2?.Nombre ?? "Sin nombre";
// Console.WriteLine(nombreMostrar);
// //Caso 2
// PersonaNull? persona3 = new PersonaNull("Carlos Arroyo");
// string nombreMostrar1 = persona3?.Nombre ?? "Sin nombre1";
// Console.WriteLine(nombreMostrar1);
// // ejemplo de !
// NullForgiving.Ejecutar();
//NullForgiving.Ejecutar1();

// Generics
/*
Cuando escribimos "<>" en por ejemplo:
List<string>, esto es generic donde incluso
podemos tener List<int> pero el que realmente
se utiliza para cambiar valor es <T>, por
convención usamos la T en referencia a Type,
pero puede ser cualquier nombre, un tipo generico
que funciona para datos int, string, PersonaNull,
Empleado, Producto, lo que quieras...
*/
// Caja<int> cajaNumero = new Caja<int>();
// cajaNumero.Valor = 10;
// Console.WriteLine(cajaNumero.Valor); // 10

// Caja<string> cajaTexto = new Caja<string>();
// cajaTexto.Valor = "Carlos";
// Console.WriteLine(cajaTexto.Valor); // Carlos

// Metodo Generico
/*
C# deduce el tipo del metodo generic
dependiendo del parametro que le metamos, esto
debido al generic que incorporamos en la clase.
*/
// MetodoGenerico.Mostrar(10);
// MetodoGenerico.Mostrar("Carlos");
// MetodoGenerico.Mostrar(true);

// int numero = MetodoGenerico.Devolver(100);
// string texto = MetodoGenerico.Devolver("Hola");
// bool activo = MetodoGenerico.Devolver(true);

// Console.WriteLine(numero);
// Console.WriteLine(texto);
// Console.WriteLine(activo);

// // clases con mas de un tipo generico
// ParGenerico<string, int> persona = new ParGenerico<string, int>();
// persona.Valor1 = "Carlos";
// persona.Valor2 = 30;
// Console.WriteLine($"{persona.Valor1} - {persona.Valor2}");

// Restricciones
/*
Ahora que pasa si queremos obligar a
que <T> sea unicamente una clase,
aqui aparecen los where T : new() etc...
*/
//CajaEmpleado<Empleado> // Valido
//CajaEmpleado<Desarrollador> // Valido
//CajaEmpleado<int> //Invalido porque int no hereda de invalido

//CajaReferencia<string> // Valido porque string es una referencia
//CajaReferencia<Empleado> // Valido porque es referencia
//CajaReferencia<PersonaNull> // Valido porque es referencia
//CajaReferencia<int> // Invalido porque int(value type) no es una referencia

// CajaValor<int> // Valido porque es valueType
// CajaValor<double> // Valido porque es valueType
// CajaValor<bool> // Valido porque es valueType
//CajaValor<string> // Invalido porque es referencia

/*
Otra restricción importante es la de T :new()
C# no permite crear objetos dentro de metodos genericos
*/
// FabricaGenerica<EmpleadoSimple> fabrica = new FabricaGenerica<EmpleadoSimple>();
// EmpleadoSimple empleado = fabrica.Crear(); //ejecuta new T(); T = EmpleadoSimple
// Console.WriteLine(empleado.Nombre); // sin nombre

// Exepciones
/*
Try-Catch: Si surge un error cae en catch, si no entonces corre en try
Try: Voy a intentar,
Catch: Si falla, hago esto,
Finally: Siempre ejecutame,
throw: Lanza una expecion
*/
// ExceptionsBasico.Ejecutar(); // Ocurrio un error al convertir
// ExceptionsBasico2.Ejecutar(); // The input string 'Hola' was not in a correct format.
//ExceptionsMultiples.Ejecutar();
// FinallyBasico.Ejecutar();
/*
Throw Error
*/
//
// TryParse
//TryParseBasico.Ejecutar();
//Excepciones personalizadas
// try
// {
//     ValidacionEdadPersonalizada.ValidarEdad(-5);
// }
// catch (EdadInvalidaException ex)
// {
//     Console.WriteLine(
//         $"Error personalizado: {ex.Message}" // La edad debe ser mayor a cero.
//     );
// }

// Json, serializacion y deserializacion, Json Lista, Pretty Print
/*
Cuando una API sea consumida unicamente toma las propiedades
reconocidas.
*/
// JsonSerializacion.Ejecutar(); // {"Nombre":"Carlos","Edad":30,"Activo":true}
// JsonDeserializacion.Ejecutar();
// JsonLista.Ejecutar();
// JsonPrettyPrint.Ejecutar();

// LINQ avanzado
// LinqFirst.Ejecutar(); // Carlos
// LinqFirst.Ejecutar2(); // null (espacio)
// LinqSingle.Ejecutar();
// LinqAny.Ejecutar(); // True
//LinqGroupBy.Ejecutar();
// LinqDistinct.Ejecutar();
// LinqTake.Ejecutar();
// LinqSkip.Ejecutar();
// LinqCount.Ejecutar();
// LinqSum.Ejecutar();
// LinqMin.Ejecutar();
// LinqMax.Ejecutar();
// LinqAverage.Ejecutar();
// LinqJoin.Ejecutar();
// LinqSelectMany.Ejecutar();
// LinqAggregate.Ejecutar();
// LinqSelectManyAvanzado.Ejecutar();
// LinqAggregateAvanzado.Ejecutar();

//Async/Await
/*
Se usa cuando una operación puede tardar y tenga
que esperar algo externo; Base de datos,
API, archivo, Correo electronico, Servicio Web.
*/
// await AsyncBasico.Ejecutar();
// await AsyncRetorno.Ejecutar();
// await AsyncWhenAll.Ejecutar();
// await AsyncEmpleado.Ejecutar();

//Dictionary<TKey, TValue>
/*
Contraparte de Hash en Ruby, un diccionario
utiliza una llave y un valor. Recuerda que las llaves
en diccionarios deben ser unicas
*/
// DictionaryBasico.Ejecutar();
// DictionaryContainsKey.Ejecutar();

//TryGetValue
/*
Existe porque un codigo donde accedemos
a una llave como por ejemplo:
string nombre =
    empleados[13185];
es peligroso, si la llave no existe entonces KeyNotFoundException
*/
// DictionaryTryGetValue.Ejecutar();

// HashSet<T>
/*
Aqui no existe llave y valores, solamente se
almacenan valores unicos.
*/
// HashSetBasico.Ejecutar();
// HashSetAdd.Ejecutar();
// HashSetContains.Ejecutar();

//Queue<T>
/*
FIFO: First in First out
El primero que entra sale primero
Dequeue: Devuelve el primer elemento y lo
elimina de la cola
Peek: Ve quien es el siguiente en la fila sin sacarlo
Enqueue: Entra a la fila
*/
// QueueBasico.Ejecutar();
// QueuePeek.Ejecutar();

// Stack<T>
/*
LIFO: Last In First Out
Analogia: Pila de platos, el plato de arriba fue el ultimo
en apilarse y el primeto en ser tomado.
*/
// StackBasico.Ejecutar();
// StackPeek.Ejecutar();

//Files
/*
El namespace que se utiliza es using System.IO;
Resumen:
Leer: File.ReadAllText()
Crear/Reemplazar: File.WriteAllText()
Agregar: File.AppendAllText()
Verificar: File.Exists()
Eliminar: File.Delete()
*/
// FileWriteAllText.Ejecutar();
// FileReadAllText.Ejecutar();
// FileDirectorioActual.Ejecutar();
// FileExists.Ejecutar();
// FileAppendAllText.Ejecutar();
// FileDelete.Ejecutar();

//Attributes
/*
Información adicional que se coloca
sobre una clase, propiedad o método.
No cambia el comportamiento del lenguaje por sí solo.
Más bien le dice a C# o a otras librerías:
"Trata este elemento de una forma especial."
*/
//Attribute obsolete, se coloca sobre clases, metodos, propiedades
/*
Ejemplo:
[Obsolete]
public class Persona
{
...
}
Es decir esto afecta al elemento que esta debajo
*/
//AttributeObsolete.MetodoViejo(); // Se muestra un warning donde este metodo quedó obsoleto
// Revisar archivo AttributeRequired.cs
// Revisar AttributeKey.cs
// Revisar AttributeRange.cs
/*
¿Quién utiliza los Attributes?

Los Attributes por sí solos no hacen nada.

Quien los interpreta es otra tecnología.

Por ejemplo:

Entity Framework interpreta [Key].
ASP.NET Core interpreta [Required] y [Range].
El compilador interpreta [Obsolete].

Es decir, el Attribute es una "etiqueta" y otro componente decide qué hacer con ella.
*/
