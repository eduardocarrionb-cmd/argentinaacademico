# Despliegue en MonsterASP.NET

Repositorio: <https://github.com/eduardocarrionb-cmd/argentinaacademico>
Sitio: <http://argentinacademica.runasp.net>
Base de datos: `db86749` en `db86749.databaseasp.net`

## Cómo funciona

La rama `main` contiene el código fuente. En cada push a `main`, el workflow
`.github/workflows/deploy-monster.yml` compila el proyecto en Release, aplica
`Web.Release.config` y publica **solo el sitio compilado** en la rama `deploy`.

MonsterASP.NET debe conectarse a la rama **`deploy`** con el tipo **Estático**:
esa rama ya contiene el sitio listo para ejecutar (`bin`, `.aspx`, `Web.config`,
etc.), sin pasos de compilación en el servidor.

## 1. Configurar el sitio en MonsterASP

1. Entra al sitio `argentinacademica.runasp.net` en el panel.
2. En **Descripción general → .NET**, pulsa **Cambiar** y selecciona
   **ASP.NET 4.8 / .NET Framework 4.8** (el proyecto es Web Forms + MVC 5,
   no .NET Core).
3. En **Despliegue de Git**:
   - **URL del repositorio:** `https://github.com/eduardocarrionb-cmd/argentinaacademico.git`
   - Pulsa **Cargar** y selecciona la rama **`deploy`**.
   - **Tipo de despliegue:** **Estático**.
   - Pulsa **Habilitar Git deploy**.
4. En la tarjeta **Deploy** pulsa **Pull latest** y luego **Publish**.

> En el plan gratuito no hay despliegue automático por push. Después de cada
> push a `main`, espera a que termine el workflow en GitHub Actions y vuelve a
> pulsar **Pull latest → Publish** en Monster.

## 2. Crear las tablas y datos en la base de datos

La base `db86749` ya existe en Monster. **No uses** `BaseDeDatos/Instalar.sql`
desde el panel: ese script hace `USE master` y crea una base nueva.

Usa **`BaseDeDatos/Instalar_Monster.sql`**:

1. Descarga el archivo desde GitHub:
   <https://raw.githubusercontent.com/eduardocarrionb-cmd/argentinaacademico/main/BaseDeDatos/Instalar_Monster.sql>
2. En el panel abre **Bases de datos → db86749**.
3. Entra a **Importar SQL** (recomendado para scripts largos; el editor
   *Run T-SQL* tiene un límite de 30 segundos).
4. Sube `Instalar_Monster.sql`, pulsa **Import SQL file** y confirma.
5. Al final debe aparecer `Instalación completada: db86749`.

> El script de Monster no usa `master` ni crea la base: Monster rechaza los
> scripts que referencian bases del sistema. Por eso no debes usar
> `BaseDeDatos/Instalar.sql` en el panel; usa `Instalar_Monster.sql`.

También puedes ejecutarlo desde SSMS si habilitas el acceso remoto:

- Servidor: `db86749.databaseasp.net`
- Base de datos: `db86749`
- Usuario: `db86749`
- Contraseña: la que muestra el panel con **Mostrar**

## 3. Configurar la cadena de conexión en el sitio publicado

La rama `deploy` publica `Web.config` con esta cadena, **sin la contraseña real**:

```xml
<add name="Academico"
     connectionString="Server=db86749.databaseasp.net;Database=db86749;User Id=db86749;Password=CAMBIAR_ESTA_CLAVE;Encrypt=False;MultipleActiveResultSets=True;"
     providerName="System.Data.SqlClient" />
```

Después del primer **Publish**:

1. Abre **WebFTP** (`https://webftp.monsterasp.net`) o el administrador de
   archivos del sitio.
2. Edita `/wwwroot/Web.config`.
3. Reemplaza `CAMBIAR_ESTA_CLAVE` por la contraseña real de la base
   (panel → Bases de datos → db86749 → **Mostrar**).
4. En **Despliegue de Git**, agrega `Web.config` a **Protected files**
   (un archivo por línea, ruta relativa a `/wwwroot`). Así los próximos
   despliegues no sobrescriben la contraseña.

No subas la contraseña real al repositorio público: el repositorio y la rama
`deploy` son públicos. La base de Monster solo es accesible desde la red interna
del hosting, pero es mejor mantener la clave fuera de GitHub.

## 4. Probar

- Sitio: <http://argentinacademica.runasp.net>
- Login: `admin` / `Argentina2026!` (cambia la clave al entrar).

Si aparece un error de SQL:

- Revisa que `Web.config` tenga la contraseña correcta.
- Revisa que hayas ejecutado `Instalar_Monster.sql` en `db86749`.
- Revisa que el sitio esté en **ASP.NET 4.8** y no en .NET Core.

## Comandos útiles

Compilar y publicar localmente (rama `deploy`):

```powershell
nuget restore Argentina.WebForms.sln
msbuild Argentina.PresentacionWeb\Argentina.PresentacionWeb.csproj /t:Package /p:Configuration=Release /p:AutoParameterizationWebConfigConnectionStrings=False
```

El resultado queda en
`Argentina.PresentacionWeb\obj\Release\Package\PackageTmp`.
