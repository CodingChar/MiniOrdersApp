# 📦 Mini Orders App

Una aplicación full-stack para la gestión de órdenes, construida con **ASP.NET Core (.NET 8)** en el backend y **Vue.js 3 + TypeScript** en el frontend.
El objetivo del proyecto es demostrar la capacidad de crear una aplicación funcional con almacenamiento en memoria y comunicación entre cliente y servidor mediante una API REST.

---

## 🏗️ Estructura del Proyecto

```
MiniOrdersApp/
│
├── backend/        # Proyecto ASP.NET Core (API REST)
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
│
└── frontend/       # Proyecto Vue 3 + TypeScript
    ├── src/
    ├── public/
    |-- models/
    ├── package.json
    └── vite.config.ts
```

---

## ⚙️ Cómo correr el Backend (.NET Core)

### Requisitos

* .NET SDK 8.0 o superior instalado

### Pasos

1. Abre una terminal en la carpeta `/backend`.
2. Ejecuta:

   ```bash
   dotnet restore
   dotnet run
   ```
3. El servidor se iniciará por defecto en:

   ```
   https://localhost:5001
   ```


---

## 💻 Cómo correr el Frontend (Vue 3 + TypeScript)

### Requisitos

* Node.js 18+ y npm instalados

### Pasos

1. Abre una terminal en la carpeta `/frontend`.
2. Instala dependencias:

   ```bash
   npm install
   ```
3. Inicia el servidor de desarrollo:

   ```bash
   npm run dev
   ```
4. Abre la aplicación en tu navegador:

   ```
   http://localhost:5173
   ```

---

## 📡 Endpoints de la API

**Base URL:** `https://localhost:5001/api/orders`

| Método     | Ruta                      | Descripción                               |
| :--------- | :------------------------ | :---------------------------------------- |
| **GET**    | `/api/orders`             | Obtiene todas las órdenes almacenadas.    |
| **GET**    | `/api/orders/{id}`        | Obtiene una orden específica según su ID. |
| **POST**   | `/api/orders/create`      | Crea una nueva orden.                     |
| **PUT**    | `/api/orders/edit/{id}`   | Edita una orden existente.                |
| **DELETE** | `/api/orders/delete/{id}` | Elimina una orden por su ID.              |

---

## 🧪 Ejemplos de Uso

### ➕ Crear una orden

**POST** `/api/orders/create`

**Body:**

```json
{
  "client": "Juan Pérez",
  "total": 1250.50
}
```

**Respuesta:**

```json
{
  "id": "c7b7b2e1-3ac2-4e6d-9d8a-abc12345ef67",
  "client": "Juan Pérez",
  "date": "2025-10-06T00:00:00",
  "total": 1250.50
}
```

---

### 📋 Obtener todas las órdenes

**GET** `/api/orders`

**Respuesta:**

```json
[
  {
    "id": "c7b7b2e1-3ac2-4e6d-9d8a-abc12345ef67",
    "client": "Juan Pérez",
    "date": "2025-10-06T00:00:00",
    "total": 1250.50
  }
]
```

---

### ✏️ Editar una orden

**PUT** `/api/orders/edit/{id}`

**Body:**

```json
{
  "client": "Juan Pérez",
  "total": 2000.00
}
```

**Respuesta:**

```json
{
  "id": "c7b7b2e1-3ac2-4e6d-9d8a-abc12345ef67",
  "client": "Juan Pérez",
  "date": "2025-10-06T00:00:00",
  "total": 2000.00
}
```

---

### ❌ Eliminar una orden

**DELETE** `/api/orders/delete/{id}`
**Respuesta:** `200 OK` si la eliminación fue exitosa.

---

## 💭 Reflexión Personal

Realmente me parecio un proyecto interesante. 
Este challenge tecnico me parecio interesante porque me ayudo a explorar nuevas tecnologias, las cuales
son las implementadas en este repositorio; y no solo eso, sino el hecho de que un framework como Vue
posee diferentes maneras de solucionar un problema y de estructurar el codigo.

El backend en ASP.net me parecio robusta y muy seguro, en palabras mas simples, mas comodo. 
Ya que me daba una idea de las estructuras que estaba usando y como deberia implementar las funciones 
de manera adecuada, la arquitectura que se implementa en ASP.NET es muy comoda de usar y por lo que entiendo puede ayudar a que un backend sea mas mantenible.

Ahora, como todo Junior me confie mucho de mis propias capacidades y subestime mi adaptabilidad, sin embargo mientras mas fui estructurando el proyecto todo fue cobrando mas sentido, lo que mas se me dificulto es entender como Vue procesa sus componentes  y cual es su estrucutra semantica. 

En total le dedique: 4.5h al proyecto(tiempo productivo)