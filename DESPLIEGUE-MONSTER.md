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
4. En la tarjeta **Deploy** pulsa **Obtener la última versión** y luego **Publicar**.

> En el plan gratuito no hay despliegue automático por push. Después de cada
> push a `main`, espera a que termine el workflow en GitHub Actions y vuelve a
> pulsar **Obtener la última versión → Publicar** en Monster.

> **Si Monster muestra "El historial de la rama remota se sobrescribió
> (push forzado)"**: pulsa **Reiniciar (duro)** en la *Zona de peligro* y luego
> **Obtener la última versión → Publicar**. Esto solo fue necesario mientras el
> workflow usaba `git push --force`; desde ahora cada publicación es un commit
> normal (fast-forward) y Monster ya no pierde el historial.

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

Si al iniciar sesión aparece **"No se pudo completar la operación. Revisa la
conexión o consulta al responsable."**, casi siempre es la cadena de conexión
del sitio publicado (no la del repositorio):

- Abre `/wwwroot/Web.config` por WebFTP y confirma que `Academico` tiene
  `Password=oK_3=5NpC-e9` (no `CAMBIAR_ESTA_CLAVE`).
- Si sigue el placeholder, el **Publicar** no se completó: repite
  **Reiniciar (duro) → Obtener la última versión → Publicar**.
- Revisa que hayas ejecutado `Instalar_Monster.sql` en `db86749`.
- Revisa que el sitio esté en **ASP.NET 4.8** y no en .NET Core.

Para comprobar la base desde **WebMSSQL**:

```sql
SELECT USER_NAME() AS usuario_bd, SCHEMA_NAME() AS esquema;
SELECT COUNT(*) AS usuarios FROM dbo.Usuarios;
```

Si `dbo.Usuarios` no existe, el script se importó en otro esquema o en otra
base: vuelve a importar `Instalar_Monster.sql` dentro de `db86749`.

## Comandos útiles

Compilar y publicar localmente (rama `deploy`):

```powershell
nuget restore Argentina.WebForms.sln
msbuild Argentina.PresentacionWeb\Argentina.PresentacionWeb.csproj /t:Package /p:Configuration=Release /p:AutoParameterizationWebConfigConnectionStrings=False
```

El resultado queda en
`Argentina.PresentacionWeb\obj\Release\Package\PackageTmp`.
