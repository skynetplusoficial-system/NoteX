# NoteX

Panel lateral de plantillas de texto para Windows: encuentra, copia y pega plantillas de correos y mensajes en segundos.

Hecho con C# y WPF (.NET 8).

## Estado

**Versión 1: pasos 1 (ventana y lista) y 2 (buscador) terminados.**

- Panel anclado al borde derecho de la pantalla, a toda la altura (respeta la barra de tareas).
- Tarjetas de colores con título, vista previa y botón para desplegar el texto completo.
- Pestañas de carpetas con contador.
- Clic en una tarjeta (o en su botón de copiar) → el texto se copia al portapapeles y aparece un aviso.
- Siempre visible (📌), tema claro y oscuro: se recuerdan al cerrar.
- **Ctrl+Alt+Espacio** muestra u oculta el panel desde cualquier programa.
- Icono en la bandeja del sistema: clic para mostrar u ocultar; clic derecho para "Siempre visible" y "Salir de NoteX".
- **Buscador** arriba, con el cursor ya dentro al abrir: filtra al instante por título y texto, sin distinguir mayúsculas ni tildes, con varias palabras a la vez. Resalta las coincidencias y pone primero las que coinciden en el título. Las pestañas muestran cuántas coincidencias hay en cada carpeta.
- Teclado: **↑ ↓** elegir tarjeta, **Enter** copiar, **Esc** borrar la búsqueda (y si está vacía, ocultar), **Ctrl+F** ir al buscador. Escribir en cualquier parte del panel escribe en el buscador.
- Por ahora usa plantillas de ejemplo; el guardado de plantillas propias llega en el paso 3.

Pendiente: crear/editar/mover/borrar con guardado (paso 3), importar TXT (paso 4), copias de seguridad y arranque con Windows (paso 5).

## Descargar y probar

1. En GitHub, abre la pestaña **Actions** → **Compilar NoteX** → la ejecución más reciente.
2. Descarga **NoteX-windows** (abajo, en *Artifacts*) y descomprime el zip.
3. Ejecuta `NoteX.exe`. No necesita instalación. Si Windows muestra "Windows protegió su PC", pulsa *Más información* → *Ejecutar de todas formas* (pasa con cualquier programa nuevo sin firma digital).

Los ajustes se guardan en `%AppData%\NoteX\`.

## Estructura

```
src/NoteX.Core          Lógica sin interfaz (modelos, ajustes, utilidades). Se prueba en cualquier sistema.
src/NoteX.App           La aplicación WPF de Windows.
  Themes/               Light.xaml y Dark.xaml (colores) y Styles.xaml (estilos).
  Services/             Atajo global, bandeja, portapapeles, temas, icono.
tests/NoteX.Core.Tests  Pruebas automáticas (xUnit).
```

## Compilar

```
dotnet test tests/NoteX.Core.Tests
dotnet run --project src/NoteX.App          # solo en Windows
```
