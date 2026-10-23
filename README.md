# Vani - Sistema de Gestión de Órdenes de Compra e Inventario

Plataforma web desarrollada para la empresa **Vani** (comercialización de calzado), diseñada para centralizar y automatizar los procesos de gestión de proveedores, productos, inventarios y órdenes de compra.

---

## 📌 Tabla de Contenidos

- [Características Principales](#-características-principales)
- [Arquitectura y Tecnologías](#-arquitectura-y-tecnologías)
- [Estructura de la Base de Datos](#-estructura-de-la-base-de-datos)
- [Requisitos del Sistema](#-requisitos-del-sistema)
- [Instalación y Configuración](#-instalación-y-configuración)
- [Uso del Sistema](#-uso-del-sistema)
- [Créditos e Información Académica](#-créditos-e-información-académica)

---

## 🚀 Características Principales

- **Gestión de Seguridad y Usuarios:**
  - Autenticación con login seguro.
  - Control de acceso basado en roles (`ADMIN` y `USER`).
- **Dashboard Principal:**
  - Resumen visual con indicadores clave: productos con stock bajo, órdenes pendientes, productos registrados y proveedores activos.
- **Módulo de Proveedores:**
  - Registro, edición y mantenimiento de información de proveedores (RUC, contacto, teléfono, correo).
- **Módulo de Productos e Inventario:**
  - Administración de catálogo de productos (marca, talla, color, precio).
  - Control automático de stock (actualización mediante recepción de órdenes de compra).
  - Trazabilidad de pares solicitados y stock previsto.
  - Alertas visuales de stock mínimo (`Stock Bajo` / `OK`).
- **Módulo de Órdenes de Compra:**
  - Creación de órdenes con múltiple detalle de productos.
  - Flujo de estados: `GENERADA` ➔ `APROBADA` ➔ `RECIBIDA` / `RECHAZADA`.
  - Historial de cambios de estado para auditoría.

---

## 🛠️ Arquitectura y Tecnologías

El sistema está construido siguiendo el patrón **Model-View-Controller (MVC)** en una arquitectura multicapa.

- **Lenguaje / Framework:** .NET 8 / ASP.NET Core MVC
- **Frontend:** Razor Pages, HTML5, CSS3, Bootstrap y JavaScript
- **Base de Datos:** SQL Server
- **ORM:** Entity Framework Core
- **IDE:** Visual Studio 2022
- **Control de Versiones:** Git / GitHub

---

## 🗄️ Estructura de la Base de Datos

Las principales tablas contempladas en SQL Server son:

1. `Rol` y `Usuario`: Control de accesos y perfiles.
2. `UsuarioRol`: Relación muchos a muchos para la asignación de roles.
3. `Proveedor`: Registro de empresas asociadas.
4. `Producto`: Catálogo de calzados.
5. `Inventario`: Registro de stock, stock mínimo y costos.
6. `EstadoOrden`: Catálogo de estados de órdenes de compra.
7. `OrdenCompra` y `OrdenCompraDetalle`: Encabezado y detalle de las compras realizadas.
8. `OrdenEstadoHistorial`: Registro cronológico de auditoría sobre los cambios de estado.

---

## 📋 Requisitos del Sistema

- **.NET 8 SDK** instalado.
- **Microsoft SQL Server 2019** o superior (o SQL Server Express).
- **Visual Studio 2022** con la carga de trabajo de *Desarrollo de ASP.NET y web*.

---

## ⚙️ Instalación y Configuración

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/RafaelAndersonPG/Vani.git
   ```

2. **Configurar la Base de Datos:**
   - Abre SQL Server Management Studio (SSMS).
   - Ejecuta el script de creación de la base de datos `VANI_GestionComprasDB`.
   - Ejecuta el script de datos iniciales para insertar los estados por defecto, roles y el usuario administrador inicial.

3. **Configurar la cadena de conexión:**
   Abre el archivo `appsettings.json` dentro del proyecto web y actualiza la cadena de conexión según tu instancia de SQL Server:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=TU_SERVIDOR;Database=VANI_GestionComprasDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

4. **Ejecutar la aplicación:**
   - Abre el proyecto en Visual Studio 2022.
   - Restaura los paquetes NuGet.
   - Ejecuta la aplicación presionando `F5` o mediante el comando de consola:
     ```bash
     dotnet run
     ```

---

## 🔑 Credenciales por Defecto (Entorno de Desarrollo)

- **Email:** `rafael@gmail.com`
- **Rol:** `ADMIN`

---

## 🎓 Créditos e Información Académica

- **Institución:** Escuela de Educación Superior Cibertec
- **Carrera:** Computación e Informática
- **Curso:** Experiencias Formativas en Situaciones Reales de Trabajo V
- **Autor:** Rafael Anderson Ponte Gaitan
- **Docente:** Jean Carlos Laurente Chacon
- **Año:** 2026

---

## 📄 Licencia

Este proyecto fue desarrollado con fines exclusivamente académicos para la empresa Vani.
