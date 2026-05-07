namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool funcionando = true;
            int[,] stock = new int[23, 4];
            int[,] carrito = new int[11, 3];
            Repositor repositor = new Repositor();
            Vendedor vendedor = new Vendedor();

            Cajero cajero = new Cajero();

            Validador.llenarMatriz(stock);

            do
            {
                Console.Clear();
                Console.WriteLine("Bienvenido al sistema" +
                                "\nQue queres hacer hoy:" +
                                "\n1 - Ingresa como Repositor" +
                                "\n2 - Ingresa como Vendedor" +
                                "\n3 - Ingresa como Cajero");

                int menu = Validador.PedirNumeroPositivo(1, 3);

                switch (menu)
                {

                    case 1:

                        Console.Clear();

                        bool funcionandorepo = true;

                        do
                        {
                            Console.Clear();
                            Console.WriteLine("Bienvenido al sistema del Repositor" +
                                            "\nQue queres hacer hoy:" +
                                            "\n1 - Agregar" +
                                            "\n2 - Quitar" +
                                            "\n3 - Volver al menu principal");

                            int menurepo = Validador.PedirNumeroPositivo(1, 3);

                            switch (menurepo)
                            {

                                case 1:
                                    Console.Clear();
                                    repositor.Agregar(stock);
                                    Console.ReadKey();
                                    break;

                                case 2:
                                    Console.Clear();
                                    repositor.Quitar(stock);
                                    Console.ReadKey();
                                    break;

                                case 3:
                                    Console.Clear();
                                    Console.WriteLine("volver al menu principal - repositor");
                                    funcionandorepo = false;
                                    Console.ReadKey();
                                    break;


                            }
                        } while (funcionandorepo);

                        Console.WriteLine("Volviendo al menu principal - repositor" +
                                          "\nPresione cualquier tecla");

                        Console.ReadKey();

                        break;


                    case 2:

                        Console.Clear();

                        bool funcionandovendedor = true;
                        do
                        {
                            Console.Clear();
                            Console.WriteLine("Bienvenido al menu de vendedor" +
                                               "\nQue queres hacer hoy?" +
                                               "\n1- Agregar" +
                                               "\n2- Quitar" +
                                               "\n3- Vender" +
                                               "\n4- Cotizar" +
                                               "\n5- Volver al menu principal");
                            int menuvend = Validador.PedirNumeroPositivo(1, 5);

                            switch (menuvend)
                            {
                                case 1:
                                    Console.Clear();
                                    vendedor.Agregar(stock);
                                    Console.ReadKey();
                                    break;

                                case 2:
                                    Console.Clear();
                                    vendedor.Quitar(stock);
                                    Console.ReadKey();
                                    break;

                                case 3:
                                    Console.Clear();
                                    vendedor.Vender(carrito, stock);
                                    break;

                                case 4:
                                    Console.Clear();
                                    vendedor.Cotizar(stock);
                                    Console.ReadKey();
                                    break;

                                case 5:
                                    Console.Clear();
                                    Console.WriteLine("Volviendo al menu principal - vendedor");
                                    funcionandovendedor = false;
                                    Console.ReadKey();
                                    break;
                            }
                        } while (funcionandovendedor);

                        Console.WriteLine("Volviendo al menu principal - vendedor." +
                                          "\nPresione cualquier tecla");

                        Console.ReadKey();
                        break;

                    case 3:
                        bool funcionandoCajero = true;

                        do
                        {
                            Console.Clear();
                            Console.WriteLine("Bienvenido al menu de cajero" +
                                               "\nQue queres hacer hoy?" +
                                               "\n1- Cobrar" +
                                               "\n2- Cierre del dia" +
                                               "\n3- Volver al menu principal");
                            int menuCaj = Validador.PedirNumeroPositivo(1, 3);

                            switch (menuCaj)
                            {
                                case 1:
                                    Console.Clear();
                                    cajero.Cobrar(vendedor.unidadesTotales, vendedor.productosDistintos, carrito);
                                    break;

                                case 2:
                                    Console.Clear();
                                    cajero.FinalizarDia();
                                    Console.ReadKey();
                                    Console.Clear();
                                    funcionandoCajero = false;
                                    funcionando = false;
                                    break;

                                case 3:
                                    Console.Clear();
                                    Console.WriteLine("Volviendo al menu principal - cajero");
                                    funcionandoCajero = false;
                                    Console.ReadKey();
                                    break;
                            }


                        } while (funcionandoCajero);
                        break;
                }
            } while (funcionando);
            Console.WriteLine("Sistema finalizado");
            Console.WriteLine("Presione cualquier tecla para salir");
            Console.ReadKey();
        }
    }
}

public static class Validador
{
    public static int PedirNumeroPositivo(int x, int y)
    {
        //valida que el dato ingresado sea numero y se encuentre entre el rango x e y
        int numero = -1;
        do
        {
            if (!int.TryParse(Console.ReadLine(), out int input))
                Console.WriteLine("\n" + "El dato ingresado no es un nmero." +
                                    "\n Por favor, ingrese un nuevo numero");

            else if (input < x || input > y)
                Console.WriteLine("\n" + "El valor debe encontrarse entre " + x + " y " + y + "." +
                                    "\nPor favor, ingrese un nuevo numero.");

            else
                numero = input;
        } while (numero == -1);
        return numero;
    }
    public static int pedirnumpos()
    {
        int num;
        do
        {
            num = pedirnum();
            if (num <= 0)
            {
                Console.WriteLine("Numero invalido");
            }


        } while (num <= 0);

        return num;
    }


    public static int pedirnum()
    {
        int num;

        while (!int.TryParse(Console.ReadLine(), out num))
        {

            Console.WriteLine("No elegiste un numero volve a intentar.");

        }
        ;

        return num;
    }

    public static int[,] llenarMatriz(int[,] matriz)
    {
        for (int i = 0; i < 23; i++)
        {
            matriz[i, 0] = i;
            matriz[i, 1] = 0;
            matriz[i, 2] = 0;
            matriz[i, 3] = 0;
        }
        return matriz;
    }

    public static int descuentos(ref int PrecioFinal, int unidades, int unidadesDistintas)
    {
        bool unidadesAplicado = false;
        bool precioAplicado = false;
        bool unidadesDistintasAplicado = false;
        bool descuentoAplicado = false;
        bool aumentoAplicado = false;

        if (!precioAplicado)
        {
            if (!descuentoAplicado && PrecioFinal >= 15000 && PrecioFinal < 25000) //por precio
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 75);
                descuentoAplicado = true;
            }
            else if (!precioAplicado && PrecioFinal >= 25000 && PrecioFinal < 35000)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 110);
                precioAplicado = true;
                descuentoAplicado = true;
            }
            else if (!descuentoAplicado && PrecioFinal >= 35000)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 150);
                precioAplicado = true;
                descuentoAplicado = true;
            }

            if (!aumentoAplicado && PrecioFinal < 5000) //precio
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 150);
                precioAplicado = true;
                aumentoAplicado = true;
            }
            else if (!aumentoAplicado && PrecioFinal > 5000 && PrecioFinal < 10000)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 120);
                precioAplicado = true;
                aumentoAplicado = true;

            }
            else if (!aumentoAplicado && PrecioFinal > 10000 && PrecioFinal < 15000)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 90);
                precioAplicado = true;
                aumentoAplicado = true;

            }
        }

        if (!unidadesAplicado)
        {
            if (!descuentoAplicado && unidades >= 15 && unidades < 20) //por unidades
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 24);
                unidadesAplicado = true;
                descuentoAplicado = true;

            }
            else if (!descuentoAplicado && unidades >= 20 && unidades < 25)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 36);
                unidadesAplicado = true;
                descuentoAplicado = true;

            }
            else if (!descuentoAplicado && unidades >= 25)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 50);
                unidadesAplicado = true;
                descuentoAplicado = true;

            }

            if (!aumentoAplicado && unidades < 5) //unidades
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 100);
                unidadesAplicado = true;
                aumentoAplicado = true;

            }
            else if (!aumentoAplicado && unidades > 5 && unidades < 10)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 75);
                unidadesAplicado = true;
                aumentoAplicado = true;

            }
            else if (!aumentoAplicado && unidades > 10 && unidades < 15)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 50);
                unidadesAplicado = true;
                aumentoAplicado = true;
            }
        }

        if (!unidadesDistintasAplicado)
        {
            if (!descuentoAplicado && unidadesDistintas >= 6 && unidadesDistintas <= 7) //unidades distintas
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 50);
                unidadesDistintasAplicado = true;
                descuentoAplicado = true;

            }
            else if (!descuentoAplicado && unidadesDistintas >= 7 && unidadesDistintas <= 8)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 100);
                unidadesDistintasAplicado = true;
                descuentoAplicado = true;
            }
            else if (!descuentoAplicado && unidadesDistintas >= 8)
            {
                PrecioFinal = porcentajesDescuento(PrecioFinal, 150);
                unidadesDistintasAplicado = true;
                descuentoAplicado = true;
            }

            if (!aumentoAplicado && unidadesDistintas < 2) //unidades distintas
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 150);
                unidadesDistintasAplicado = true;
                aumentoAplicado = true;
            }
            else if (!aumentoAplicado && unidadesDistintas > 2 && unidadesDistintas < 4)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 100);
                unidadesDistintasAplicado = true;
                aumentoAplicado = true;
            }
            else if (!aumentoAplicado && unidadesDistintas > 4 && unidadesDistintas < 6)
            {
                PrecioFinal = porcentajesAumentos(PrecioFinal, 50);
                unidadesDistintasAplicado = true;
                aumentoAplicado = true;
            }
        }
        return PrecioFinal;

    }
    public static int porcentajesDescuento(int precioReal, int descuentoPorcentaje)
    {
        int precioFinal = precioReal * (1000 - descuentoPorcentaje) / 1000;
        return precioFinal;
    }

    public static int porcentajesAumentos(int precioreal, int descuentoporcentaje)
    {
        int precioFinal = precioreal * (1000 + descuentoporcentaje) / 1000;
        return precioFinal;
    }

}

public abstract class Duenio
{
    public abstract void Agregar(int[,] numero);
    public abstract void Quitar(int[,] numero);

}

public class Repositor : Duenio
{
    public int fila;
    public int stock;
    public override void Agregar(int[,] numero)
    {


        Console.WriteLine("Ingrese el ID del producto que quiere agregar");
        fila = Validador.PedirNumeroPositivo(1, 23);
        fila -= 1;

        Console.WriteLine("Ahora ingrese la cantidad de producto que quiere agregar");

        stock = Validador.pedirnumpos();
        Console.Clear();

        numero[fila, 1] = numero[fila, 1] + stock;

        Console.WriteLine("Stock actual " + numero[fila, 1]);


    }

    public override void Quitar(int[,] numero)
    {

        Console.WriteLine("Ingrese el ID del producto que quiere quitar");
        fila = Validador.PedirNumeroPositivo(1, 23);
        fila -= 1;

        if (numero[fila, 1] > 0)
        {
            Console.WriteLine("Ingrese la cantidad de stock que desea quitar");
            stock = Validador.PedirNumeroPositivo(1, numero[fila, 1]);
            numero[fila, 1] -= stock;
            Console.WriteLine("Quedan " + numero[fila, 1]);
        }
        else if (numero[fila, 1] == 0)
        {
            Console.WriteLine("No se puede quitar mas stock, no hay stock de este producto");
        }
    }
}

public class Vendedor : Repositor
{
    public static int precioFinal;
    public static bool compraIniciada = false;
    public int unidadesTotales;
    public int productosDistintos;

    public void Vender(int[,] carrito, int[,] stock)
    {
        if (!compraIniciada)
        {
            int contador = 0;
            int cantidad = 0;
            precioFinal = 0;
            int sumador = 0;
            unidadesTotales = 0;
            productosDistintos = 0;
            string salida;
            bool seguirCompra = true;
            int unidadesRestantes = 33;
            bool[] productoAgregado = new bool[23];

            do
            {

                if (seguirCompra)
                {
                    Console.WriteLine("Ingrese el ID del producto que desea vender");
                    int id = Validador.PedirNumeroPositivo(1, 23);
                    id -= 1;

                    if (stock[id, 1] > 0)
                    {
                        Console.WriteLine("Ingrese la cantidad que desea de ese producto." +
                                          "\nRecuerde que el maximo es de 33 unidades en total");
                        cantidad = Validador.PedirNumeroPositivo(1, stock[id, 1]);

                        unidadesRestantes = 33 - unidadesTotales;

                        if (cantidad > unidadesRestantes) //para que no supere los 33 y me cobre de mas
                        {

                            cantidad = unidadesRestantes;
                        }

                        if (stock[id, 3] != 0) //chequea que tenga precio
                        {

                            stock[id, 1] -= cantidad;
                            carrito[contador, 0] = id;
                            carrito[contador, 1] = cantidad;
                            sumador = stock[id, 3] * cantidad; //calcula la unidad * precio
                            carrito[contador, 2] = sumador;
                            precioFinal += sumador; //acumulador de precio
                            unidadesTotales += cantidad;
                            contador++;

                            if (!productoAgregado[id])
                            {
                                productoAgregado[id] = true;
                                productosDistintos++;
                            }

                            if (unidadesTotales < 33)
                            {
                                do
                                {
                                    Console.Clear();
                                    Console.WriteLine("¿Desea seguir agregando mas productos? s/n");
                                    salida = Console.ReadLine().ToLower();

                                } while (salida != "s" && salida != "n");
                                if (salida == "n")
                                {
                                    break;
                                }
                            }

                            if (unidadesTotales == 33) //para que una vez llegado a 33, no se pueda agregar mas
                            {
                                Console.Clear();
                                Console.WriteLine("Ha alcanzado el limite de 33, ya no puede seguir agregando mas productos" +
                                                  "\nSe procedera al pago de los mismos");
                                Console.ReadKey();
                                seguirCompra = false;
                                break;
                            }

                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Este producto no tiene precio" +
                                              "\nIngrese otro producto");
                        }

                    }
                    else
                    {
                        Console.WriteLine("Ese producto no posee stock, seleccione otro producto");

                    }


                }
            } while (contador < 11);
            Console.Clear();
            Console.WriteLine("El total de su compra es " + precioFinal + " sin descuentos ni aumentos aplicados.");
            Console.WriteLine("Presione cualquier tecla para salir");
            Console.ReadKey();
            compraIniciada = true;
        }
        else
        {
            Console.WriteLine("Ya se inicio una venta");
            Console.ReadKey();
        }
    }


    public void Cotizar(int[,] stock)
    {

        Console.WriteLine("Ingrese el ID del producto que desea ponerle precio");
        int fila = Validador.PedirNumeroPositivo(1, 23);
        fila -= 1;

        if (stock[fila, 3] == 0)
        {
            Console.WriteLine("Ingrese el precio que desea asignar, recuerde que el precio tiene que ser entre $321 y $2345");
            stock[fila, 3] = Validador.PedirNumeroPositivo(321, 2345);
            Console.WriteLine("Se ha establecido el precio de " + "$" + stock[fila, 3]);
        }
        else if (stock[fila, 3] != 0)
        {
            Console.WriteLine("Ya se ha establecido un precio a este producto");
        }

    }
}


public class Cajero : Vendedor
{
    private double ventasRealizadas;
    private double TotalVendidoDescuento;
    private double TotalReal;
    private double TotalUnidades;
    private double diferenciaPorcentual;
    private double promedioUnidades;
    private double promedioCobrado;
    public static bool compraCobrada = false;
    public void Cobrar(int unidadTotal, int unidadesDistintas, int[,] carrito)
    {
        if (compraCobrada)
        {
            Console.WriteLine("No hay venta disponible para cobrar");
            Console.ReadKey();
            return;
        }

        if (precioFinal > 0)
        {
            int precioReal = precioFinal;

            Validador.descuentos(ref precioFinal, unidadTotal, unidadesDistintas);
            TotalVendidoDescuento += precioFinal;
            TotalReal += precioReal;
            TotalUnidades += unidadTotal;
            ventasRealizadas++;

            Console.WriteLine("Precio final total a cobrar es de: " + precioFinal);
            Console.ReadKey();

            compraCobrada = true;
            precioFinal = 0;
            Vendedor.compraIniciada = false;

            for (int i = 0; i < 11; i++)
            {
                carrito[i, 0] = 0;
                carrito[i, 1] = 0;
                carrito[i, 2] = 0;
            }
        }
        else
        {
            Console.WriteLine("No hay venta disponible para cobrar");
            Console.ReadKey();
        }
    }

    public void FinalizarDia()
    {

        if (TotalReal > 0)
        {
            diferenciaPorcentual = ((TotalReal - TotalVendidoDescuento) / TotalReal) * 100;
        }
        else
        {
            Console.WriteLine("No se puede calcular la diferencia porcentual");
        }

        if (ventasRealizadas > 0)
        {
            promedioUnidades = TotalUnidades / ventasRealizadas;
        }
        else
        {
            Console.WriteLine("No se puede calcular del promedio de unidades vendidas");
        }

        if (ventasRealizadas > 0)
        {
            promedioCobrado = TotalVendidoDescuento / ventasRealizadas;
        }
        else
        {
            Console.WriteLine("No se puede realizar el promedio de cobro por ventas");
        }

        Console.WriteLine("\n*****RESUMEN DEL DIA*****" +
                        "\n" +
                        "\n" + "Ventas realizadas: " + ventasRealizadas +
                        "\n" + "Total vendido con descuento: " + TotalVendidoDescuento +
                        "\n" + "Total vendido sin descuento: " + TotalReal +
                        "\n" + "Total de unidades vendidas: " + TotalUnidades +
                        "\n" + "Diferencia porcentual: " + diferenciaPorcentual +
                        "\n" + "Promedio de unidades vendidas: " + promedioUnidades +
                        "\n" + "Promedio de lo cobro por venta: " + promedioCobrado);
    }
}
        
    

