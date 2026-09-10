# Sistema de Gestión de Stock y Ventas

Aplicación de consola en C# que simula el flujo de stock, ventas y cobro de un pequeño comercio, con tres roles de usuario distintos. Desarrollado como proyecto académico individual para aplicar conceptos de programación orientada a objetos (herencia, abstracción y encapsulamiento) a un caso de negocio real.

## Descripción General

El sistema soporta tres roles, cada uno con su propio menú y permisos:

- **Repositor:** agrega o quita stock de productos existentes.
- **Vendedor:** gestiona stock, asigna precios a los productos y procesa ventas a través de un carrito de compras.
- **Cajero:** cobra las ventas realizadas (aplicando descuentos/aumentos automáticos) y cierra el día con un resumen completo de ventas.

Todos los datos se manejan en memoria durante la ejecución — no hay base de datos ni persistencia en archivos.

## Funcionalidades

- **Menús por rol** — cada rol tiene su propio conjunto de acciones y permisos.
- **Gestión de stock** — agregar/quitar inventario, con validación de datos en cada ingreso.
- **Asignación de precios** — definir el precio de un producto dentro de un rango establecido.
- **Carrito de compras y cobro** — agregar productos al carrito (hasta 33 unidades por venta), llevando el control de cantidad y total acumulado.
- **Reglas de precio automáticas** — el sistema aplica descuentos o aumentos escalonados según:
  - El monto total de la venta (por rangos de precio)
  - La cantidad total de unidades compradas
  - La cantidad de productos distintos en el carrito
- **Cierre del día** — el cajero puede finalizar el día y obtener un resumen que incluye: cantidad de ventas realizadas, total vendido con y sin descuento, total de unidades vendidas, diferencia porcentual respecto al precio de lista, y promedios por venta.

## Tecnologías

- **Lenguaje:** C# (.NET 8.0)
- **Paradigma:** Programación Orientada a Objetos — clases abstractas, cadena de herencia (`Duenio` → `Repositor` → `Vendedor` → `Cajero`), estado estático e de instancia
- **Interfaz:** Consola (CLI)
- **Almacenamiento de datos:** En memoria (matrices/arrays; sin base de datos externa)

## Cómo Funciona

1. Al iniciar, se inicializa la matriz de stock con 23 espacios de producto vacíos.
2. El usuario elige un rol desde el menú principal: Repositor, Vendedor o Cajero.
3. El **Repositor** puede agregar o quitar cantidades de stock de cualquier producto.
4. El **Vendedor** puede hacer todo lo que hace un Repositor, además de asignar precios e iniciar una venta — agregando productos al carrito hasta que el cliente termine o se alcance el límite de 33 unidades.
5. El **Cajero** puede hacer todo lo que hace un Vendedor, además de cobrar la venta actual (aplicando las reglas automáticas de descuento/aumento) y, al finalizar el día, generar un resumen completo de todas las ventas realizadas en esa sesión.

## Cómo Ejecutarlo

```bash
# Clonar el repositorio
git clone <url-del-repo>

# Ingresar a la carpeta del proyecto
cd <carpeta-del-proyecto>

# Ejecutar la aplicación
dotnet run
```

## Qué Aprendí

Este proyecto me ayudó a aplicar y reforzar:
- Diseño de una jerarquía de clases con abstracción y herencia para modelar distintos roles de usuario con comportamiento compartido y específico
- Manejo de estado compartido (campos estáticos) entre clases relacionadas
- Implementación de lógica de negocio en varios niveles (reglas de descuento/aumento) con múltiples condiciones interactuando entre sí
- Estructuración de una aplicación de consola multi-rol basada en menús, en C#
- Validación de datos y programación defensiva en un contexto de CLI

## Posibles Mejoras

- Reemplazar las matrices/arrays por clases de modelo propias (por ejemplo, una clase `Producto` en lugar de `int[,]`)
- Agregar persistencia de datos (SQL Server o un sistema basado en archivos)
- Incorporar una interfaz gráfica o web
- Agregar tests unitarios para la lógica de descuentos/aumentos
- Refactorizar las reglas de descuento hacia una estructura más mantenible, basada en datos

## Autor

Pablo Li — Estudiante de Sistemas de Información en la Universidad de Buenos Aires (UBA)
