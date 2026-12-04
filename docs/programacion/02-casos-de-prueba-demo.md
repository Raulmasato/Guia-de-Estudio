# Programación 2 · Casos de prueba: la demo en vivo

> El encabezado de los parciales dice: **"Generar casos de prueba con las herramientas que usted desee para cada punto."** En el 1er parcial te marcaron *"No hay casos de prueba"*.
> La herramienta que elegimos es **el programa funcionando delante de los profesores**. No hace falta un proyecto de tests, pero la demo tiene que estar **pensada como casos de prueba**: cada caso dice qué se espera, se ejecuta y se ve qué pasó. Si solo abrís el programa y "mostrás que anda", no se ve que hayas probado nada.

## 1. Qué casos armar (antes de programar la UI)

Recorré el enunciado **punto por punto** y para cada uno escribí en papel:

| Tipo de caso | Cuántos | Ejemplo (login con permisos) |
|---|---|---|
| **Camino feliz** de cada punto del enunciado | 1 por punto | admin entra y ve su menú |
| **Cada regla de negocio** de la BLL (lo que tiene que fallar) | 1 por regla | clave incorrecta → "Usuario o contraseña incorrectos." |
| **Cada patrón** en funcionamiento | 1 por patrón | Composite: el menú muestra una compuesta dentro de otra |
| **Lo que el enunciado remarca** | los que haga falta | "dos usuarios diferentes", "su/sus perfiles" |
| **Valores límite** si hay rangos | 2 por rango | temperatura -91 (falla) y -90 (pasa) |

Ese papel es tu **tabla de casos de prueba**: número, acción, resultado esperado y qué demuestra.

## 2. Datos de prueba: pocos y elegidos a propósito

Cargá en la DAL (en memoria) **solo los datos que necesitan tus casos**, y elegidos para que cada uno demuestre algo:
- Si el enunciado pide "dos usuarios diferentes", creás **2 usuarios**, cada uno con algo que lo distinga (uno con un perfil anidado y otro con dos perfiles).
- Si hay un cálculo, usá números que puedas verificar a mano (en el restaurante, 150 g de lomo a $10.000/kg = $1.500).

## 3. Demo en consola

En consola, armá el `Program.cs` como una lista de casos numerados. Antes de cada caso escribí **qué se espera**; después ejecutalo. Si el caso tiene que dar error, va dentro de un `try / catch` que muestra el mensaje:

```csharp
Console.WriteLine("CASO 4: cambia el clima de Mendoza (esperado: avisa a Juan y a Maria)");
ClimaService.ActualizarClima(mendoza, new Clima("Nublado", 15));

Console.WriteLine("CASO 6: Maria se suscribe otra vez a Mendoza (esperado: error)");
try
{
    SuscripcionService.Suscribir(maria, mendoza);
}
catch (Exception ex)
{
    Console.WriteLine("   Error: " + ex.Message);
}
```

La salida queda así, y el profesor ve cada caso con su resultado:
```
CASO 4: cambia el clima de Mendoza (esperado: avisa a Juan y a Maria)
   -> Soy Juan y me llegó: Mendoza Nublado 15 °C
   -> Soy Maria y me llegó: Mendoza Nublado 15 °C
CASO 6: Maria se suscribe otra vez a Mendoza (esperado: error)
   Error: Maria ya está suscripto a Mendoza
```

Ejemplos completos: el `UI/Program.cs` de [01-Observer-Clima](../../soluciones/01-Observer-Clima/UI/Program.cs) (8 casos), [02-Logger](../../soluciones/02-Logger-Decorator-Factory-Adapter/UI/Program.cs) (4 casos) y [04-Restaurante](../../soluciones/04-Restaurante-BOM/UI/Program.cs) (6 casos).

## 4. Demo en WinForms: el guion

En WinForms los casos los ejecutás vos con el mouse, así que el guion es la tabla. Ponela como comentario al principio del formulario de login (o en un README) para que se vea que los casos están pensados:

```csharp
// CASOS DE PRUEBA (se ejecutan en vivo):
// 1. admin / clave incorrecta            → "Usuario o contraseña incorrectos"
// 2. admin / 123                         → menú Administrador > Ventas, Compras, Gestión de usuarios (compuesta anidada)
// 3. Administrador > Ventas > Alta venta → "Abriendo: Alta de venta"
// 4. Sesión > Cerrar sesión              → vuelve el login
// 5. vendedor / 123                      → menú Ventas + Reportes, SIN Compras ni Gestión de usuarios (otro usuario, otro menú)
```

Ver el paso 7 del [tutorial del login](03-tutorial-login-composite.md#paso-7-probar-la-demo-con-los-2-usuarios).

## 5. Cómo presentarlo delante de los profesores (5 minutos)

1. **Una frase de contexto:** "Implementé X con los patrones Y y Z, en capas Domain, DAL, BLL y UI."
2. **Ejecutá la demo** (F5) y **leé cada caso en voz alta**: "Caso 3: espero que Juan reciba una notificación y María ninguna… y eso es lo que pasa."
3. **Mostrá un caso que falla a propósito** (una regla de negocio): demuestra que la BLL valida.
4. **Después de la demo, abrí el código del patrón** y señalá los participantes: "Esta es la interfaz Componente, esta la hoja, esta la compuesta, y acá está la recursión."
5. **Mostrá las referencias** en el Explorador de soluciones: "la UI no referencia la DAL".

> **Antes del examen, ensayá la demo completa una vez en voz alta.** Si algún caso no da lo esperado, lo vas a descubrir ahí y no delante del profesor.

## 6. Checklist de la demo

- [ ] Hay **al menos un caso por cada punto** del enunciado.
- [ ] Hay **al menos un caso de error** por cada regla de la BLL.
- [ ] Cada patrón tiene un caso donde **se ve funcionando**.
- [ ] Cada caso dice **qué se espera** antes de ejecutarse.
- [ ] Los datos de prueba se cargan solos al iniciar (no tenés que tipear nada para preparar la demo).
- [ ] Si usás un archivo, la demo lo borra al empezar (así el resultado es siempre el mismo).
- [ ] La ensayaste una vez entera.
