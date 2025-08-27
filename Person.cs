using System; // es una directiva de c sharp. basicamente se usa como para el WriteLine, entre otros.

namespace Ucu.Poo.Persons; // sirve para organizar los archivos, que esos archivos pueden tener como por ejemplo una o varias clases. Y tambien evita conflictos de nombres, si llegariamos a tener mas archivos.

public class Person // Se crea la clase con la estructura de public class. este seria como el molde de la clase.
{
    private string name; // son atributos
    public string Name //atributos
    {
        get { return name; } set { name = value; } // aca hace uso de los getters y setters. esto sirve para poder obtener en una instancia el nombre de la persona y para poder "setearlo"
    }

    private string id; // aca es un atributo pero cambia que el acceso es privado. osea solo se puede acceder al codigo desde la misma clase.
    public string Id
    {
        get { return id; } set { id = value; } // lo mismo, getters y setters.
    }

    public Person(string name, string id) // aca se declara el constructor. Despues al momento de que hagamos una instancia de un objeto, se le va a pedir y recomendar el name y el id. 
    {
        this.Name = name; // this. signfica que se le va a agregar al objeto que este en ejecución, el valor que se le pasa por parametros, osea el nuevo.
        this.Id = id;
    }

    public void IntroduceYourself() // aca es un metodo. En este caso no hace el uso del return. es void porque no devuelve nada.
    {
        Console.WriteLine(
            $"Soy {this.Name} y mi cédula es {this.Id}");
    }
}

class Program // El programa general del codigo. es la clase la cual vamos a runnear.
{ 
    static void Main(string[] args) 
    { 
        Person john = new Person("John Doe", "1.234.567-8");// aca crea una instancia de person 
        Person jane = new Person("Jane Doe", "8.765.432-1"); //aca otra instancia disntinta de person.
        john.IntroduceYourself();  // aca usa el metodo introduceyourself para que muestre en consola la introducción de john.
        jane.IntroduceYourself(); // lo mismo pero para jane. En este caso usa los datos de jane.
    } 
}
