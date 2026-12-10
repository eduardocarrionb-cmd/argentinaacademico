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

La rama `deploy` publica `Web.config` con la cadena de conexión ya configurada
para `db86749` (servidor, base, usuario y contraseña).

Después del primer **Publish**:

1. Abre **WebFTP** (`https://webftp.monsterasp.net`) o el administrador de
   archivos del sitio y verifica que `/wwwroot/Web.config` tenga la cadena.
2. En **Despliegue de Git**, agrega `Web.config` a **Protected files**
   (un archivo por línea, ruta relativa a `/wwwroot`). Así los próximos
   despliegues no sobrescriben la configuración.
3. Si cambias la contraseña de la base, actualiza `Web.Release.config` en el
   repositorio y vuelve a publicar, o edita `/wwwroot/Web.config` a mano.

La base de Monster solo es accesible desde la red interna del hosting.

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
