# Karate Kumite Scoreboard - WKF

Aplicación de marcador electrónico para competencias de Karate Kumite según las reglas de la World Karate Federation (WKF), migrada de Python a C# .NET con WPF.

## Características

- ✅ **Marcador dual**: Competidores AKA (rojo) y AO (azul)
- ⏱️ **Temporizador configurable**: 60s, 90s, 180s
- 🥋 **Técnicas WKF**: Ippon (3 pts), Waza-ari (2 pts), Yuko (1 pt)
- ⚠️ **Sistema de penalizaciones**: Category 1 y 2 (C, K, HC, H)
- ⭐ **Senshu**: Indicador de primera puntuación
- 📺 **Pantalla externa**: Vista para proyectores o monitores externos
- 🎯 **Número de Tatami**: Configurable

## Requisitos

- .NET 8.0 SDK o superior
- Windows 10/11
- Visual Studio 2022 (recomendado) o VS Code con extensión C#

## Instalación

### Opción 1: Visual Studio

1. Abre el archivo `KarateScoreboard.csproj` con Visual Studio
2. Presiona F5 o haz clic en "Start" para compilar y ejecutar

### Opción 2: Línea de comandos

```bash
# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

### Opción 3: Publicar aplicación independiente

```bash
# Para Windows x64
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# El ejecutable estará en: bin/Release/net8.0-windows/win-x64/publish/
```

## Uso

### Panel Principal

**Añadir Puntos:**
- Haz clic en los botones `Ippon`, `Waza-ari` o `Yuko` para cada competidor
- Los puntos se añaden automáticamente (3, 2 o 1 respectivamente)

**Penalizaciones:**
- Haz clic en los círculos bajo cada categoría (C1/C2) para añadir penalizaciones
- Las penalizaciones otorgan puntos al oponente según las reglas WKF
- El 4to nivel resulta en Hansoku (descalificación)

**Restar Puntos:**
- Usa el botón `-1` si necesitas corregir un error

**Senshu:**
- Marca la casilla `⭐ Senshu` para el competidor que anote primero

### Controles del Temporizador

- **▶️ Start/Pause**: Inicia o pausa el temporizador
- **⏹️ Stop**: Detiene completamente el temporizador
- **🔄 Reset**: Reinicia el temporizador al tiempo configurado

### Configuración de Tiempo

Haz clic en los botones para establecer la duración del combate:
- **60s**: 1 minuto (cadetes)
- **90s**: 1.5 minutos (juveniles - por defecto)
- **180s**: 3 minutos (adultos)

### Tatami

Introduce el número del tatami en el campo de texto.

### Reiniciar Combate

- Haz clic en `🔄 Reset Match` para reiniciar todos los valores (puntos, tiempo, penalizaciones)
- Se solicitará confirmación antes de reiniciar

### Pantalla Externa

- Haz clic en `📺 External Display` para abrir una ventana secundaria
- Esta ventana se puede mostrar en un proyector o monitor externo
- Muestra el marcador en tamaño grande para espectadores
- Se actualiza automáticamente con los cambios del panel principal

## Estructura del Proyecto

```
KarateScoreboard/
├── KarateScoreboard.csproj     # Archivo de proyecto .NET
├── App.xaml                     # Definición de la aplicación WPF
├── App.xaml.cs                  # Código de la aplicación
├── MainWindow.xaml              # Interfaz principal del marcador
├── MainWindow.xaml.cs           # Lógica del marcador principal
├── ExternalScoreboard.xaml      # Interfaz de la pantalla externa
├── ExternalScoreboard.xaml.cs   # Lógica de la pantalla externa
└── README.md                    # Este archivo
```

## Reglas WKF Implementadas

### Puntuación
- **Ippon** (3 puntos): Técnicas de patada en cabeza, técnicas de proyección seguidas de puntuación
- **Waza-ari** (2 puntos): Técnicas de patada al cuerpo (jodan)
- **Yuko** (1 punto): Técnicas de puño (tsuki) al cuerpo

### Penalizaciones
- **Category 1** (Chukoku → Keikoku → Hansoku-chui → Hansoku):
  - Técnicas sin control excesivo
  - Técnicas peligrosas
  - Ataques después de "Yame"
  
- **Category 2** (Chukoku → Keikoku → Hansoku-chui → Hansoku):
  - Exageración de lesiones
  - Salirse del área repetidamente
  - Evitar el combate
  - Comportamiento antideportivo

Cada segundo nivel de penalización otorga 1 punto al oponente.

### Senshu
El competidor que anote primero recibe ventaja (Senshu) que se usa como criterio de desempate.

## Diferencias con la versión Python

La versión C# .NET incluye las siguientes mejoras:

1. **Rendimiento**: Mejor rendimiento general y uso de recursos
2. **Interfaz nativa**: Utiliza WPF para una interfaz más fluida
3. **Tipado fuerte**: Menos errores en tiempo de ejecución
4. **Mejor integración con Windows**: Ventanas nativas y mejor soporte multi-monitor
5. **Compilación**: Genera ejecutables nativos más rápidos

## Personalización

### Cambiar Colores

Edita los valores hexadecimales en `MainWindow.xaml` y `ExternalScoreboard.xaml`:
- AKA (Rojo): `#cc0000`
- AO (Azul): `#0052cc`
- Fondo: `#0a0e27`, `#1a1f3a`

### Modificar Tiempos

En `MainWindow.xaml.cs`, edita los métodos `SetTime60_Click`, `SetTime90_Click`, `SetTime180_Click`.

## Troubleshooting

**La aplicación no inicia:**
- Verifica que tienes instalado .NET 8.0 SDK o superior
- Ejecuta `dotnet --version` para comprobar la versión

**La pantalla externa no aparece:**
- Verifica que no esté minimizada en la barra de tareas
- Cierra y vuelve a abrir la pantalla externa

**Los círculos de penalización no responden:**
- Asegúrate de hacer clic directamente sobre el círculo
- El cursor debería cambiar a una mano

## Licencia

Este proyecto es de código abierto y está disponible para uso libre en competencias de karate.

## Créditos

Migración a C# .NET realizada desde la versión original en Python con CustomTkinter.
Desarrollado siguiendo las reglas oficiales de la World Karate Federation (WKF).

## Contacto

Para reportar bugs o sugerencias, por favor crea un issue en el repositorio del proyecto.
