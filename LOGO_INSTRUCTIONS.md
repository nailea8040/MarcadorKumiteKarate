# 🎨 Cómo agregar el logo del Jaguar al Marcador Externo

## 📋 Pasos para incluir el logo

### Opción 1: Colocar la imagen junto al ejecutable (MÁS FÁCIL)

1. **Guarda** la imagen `Recurso_2.png` (el logo del jaguar)
2. **Copia** el archivo de imagen a la **misma carpeta** donde está el ejecutable:
   ```
   bin/Release/net8.0-windows/win-x64/publish/Recurso_2.png
   ```
3. **Ejecuta** la aplicación y el logo aparecerá automáticamente

### Opción 2: Incluir como recurso incrustado

1. **Crea** una carpeta llamada `Assets` en la raíz del proyecto
2. **Copia** `Recurso_2.png` a esa carpeta
3. **Edita** el archivo `.csproj` y agrega:
   ```xml
   <ItemGroup>
     <None Update="Assets\Recurso_2.png">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </None>
   </ItemGroup>
   ```
4. **Compila** el proyecto nuevamente

### Opción 3: Renombrar el archivo

Si tu imagen tiene otro nombre (por ejemplo, `logo.png`), puedes:
- Renombrar tu archivo a `Recurso_2.png`, O
- Colocar el archivo con nombre `logo.png` en la misma carpeta del ejecutable

El código busca automáticamente estos nombres:
- `Recurso_2.png`
- `logo.png`

## 🎯 Características del Nuevo Diseño

### ✨ Diseño Moderno:
- **Pantalla dividida 50/50**: Rojo (AKA) a la izquierda, Azul (AO) a la derecha
- **Panel central flotante**: Con borde dorado (#ff9800) y sombras elegantes
- **Logos del jaguar**: A ambos lados del número de tatami
- **Efecto de brillo**: En el borde del panel central
- **Puntuaciones gigantes**: Usan todo el espacio disponible con Viewbox

### 🎨 Elementos visuales:
- Fondo negro para contraste máximo
- Panel central con fondo oscuro (#1a1a1a)
- Bordes redondeados modernos (CornerRadius)
- Sombras suaves (DropShadowEffect)
- Timer que se vuelve rojo cuando quedan <15 segundos

### 📐 Dimensiones:
- Logos: 120x120 px cada uno
- Panel central: 700x400 px
- Timer: Fuente 120px
- Tatami: Fuente 80px
- Puntuaciones: Se adaptan al espacio disponible

## 🚀 Para publicar con el logo incluido

```powershell
# 1. Asegúrate de tener Recurso_2.png en la raíz del proyecto

# 2. Compila y publica
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# 3. Copia manualmente el logo a la carpeta publish
Copy-Item Recurso_2.png bin\Release\net8.0-windows\win-x64\publish\
```

## ❓ Solución de problemas

**¿El logo no aparece?**
- Verifica que el archivo se llame exactamente `Recurso_2.png` o `logo.png`
- Asegúrate de que esté en la misma carpeta que `KarateScoreboard.exe`
- Verifica que el formato sea PNG válido

**¿Quieres usar otro nombre de archivo?**
Edita `ExternalScoreboard.xaml.cs` y modifica el array `possiblePaths` con tu nombre de archivo.

## 💡 Tip Pro

Si distribuyes la aplicación a otros usuarios, puedes crear un instalador o simplemente comprimir en ZIP la carpeta `publish` con el logo incluido, así los usuarios solo tienen que descomprimir y ejecutar.
