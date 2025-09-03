# RealEstate API

Bienvenido a la API para la gestión de propiedades inmobiliarias en Estados Unidos. Esta API permite crear, consultar, actualizar y administrar propiedades, propietarios e imágenes asociadas.

## Autenticación

Todos los endpoints requieren autenticación JWT.  
Incluye el token en la cabecera HTTP:

---
## Endpoints principales

### 1. Crear propiedad

**POST** `/api/property`

Crea una nueva propiedad.

**Body ejemplo:**
```
{
  "name": "Casa en Miami",
  "address": "123 Ocean Drive",
  "price": 500000,
  "codeInternal": "MIAMI123",
  "year": 2022,
  "idOwner": 4
}
```

**Respuesta:**
```
{
  "id": 10,
  "message": "Propiedad creada correctamente"
}
```

---
### 2. Agregar imagen a propiedad

**POST** `/api/property/{id}/images`

Agrega una imagen a la propiedad indicada.

**Body ejemplo:**
```
{
  "file": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/wIAAgMBApUAAAAASUVORK5CYII=",
  "enabled": true
}
```

> El campo `file` debe ser un array de bytes (en JSON, se envía como base64).

**Respuesta:**
```
{
  "success": true,
  "message": "Imagen agregada correctamente"
}
```

---

### 3. Cambiar precio de propiedad

**PATCH** `/api/property/{id}/price`

Actualiza el precio de una propiedad.

**Body ejemplo:**
```
{
  "precio": 260000
}
```

**Respuesta:**
```
{
  "success": true,
  "message": "Precio actualizado correctamente"
}
```

---

### 4. Actualizar propiedad

**PUT** `/api/property/{id}`

Actualiza los datos de una propiedad.

**Body ejemplo:**
```
{
  "name": "Casa en Miami actualizada",
  "address": "123 Ocean Drive",
  "price": 600000,
  "codeInternal": "MIAMI123",
  "year": 2023,
  "idOwner": 1
}
```

**Respuesta:**
```
{
  "message": "Propiedad actualizada correctamente"
}
```

---

### 5. Listar propiedades con filtros

**GET** `/api/property`

Permite filtrar por ciudad, rango de precios y año.

**Ejemplo de consulta:**
```
[
  {
    "idProperty": 3,
    "name": "Urban Loft",
    "address": "300 City Ave",
    "price": 180000.00,
    "codeInternal": "UL300",
    "year": 1992,
    "idOwner": 3,
    "owner": {
      "idOwner": 3,
      "name": "Carlos Ruiz",
      "address": "789 Pine Rd",
      "photo": "https://randomuser.me/api/portraits/men/3.jpg",
      "birthday": "1968-03-17T00:00:00",
      "properties": [
        null,
        {
          "idProperty": 6,
          "name": "Casa en Miami",
          "address": "123 Ocean Drive",
          "price": 500000.00,
          "codeInternal": "MIAMI123",
          "year": 2022,
          "idOwner": 3,
          "owner": null,
          "images": [],
          "traces": null
        }
      ]
    },
    "images": [
      {
        "idPropertyImage": 3,
        "idProperty": 3,
        "property": null,
        "file": "CQoLDA==",
        "enabled": true
      }
    ],
    "traces": null
  }
]
```

---

### 6. Consultar propiedad por ID

**GET** `/api/property/{id}`

Devuelve los datos de una propiedad especáfica.

**Respuesta:**
```
{
  "idProperty": 2,
  "name": "Mountain Retreat",
  "address": "200 Hilltop Rd",
  "price": 550000.00,
  "owner": {
    "idOwner": 2,
    "name": "Jane Smith"
  }
}
```

---

## Funcionalidades no implementadas (por discreción técnica)

- **Gestión avanzada de propietarios:**  
  No se incluyeron endpoints para crear, actualizar o eliminar propietarios.
- **Gestión de trazabilidad de ventas (PropertyTrace):**  
  No se implementaron endpoints para registrar o consultar el historial de ventas de una propiedad.
- **Gestión de imágenes avanzadas:**  
  No se incluyé la eliminación o actualización de imógenes.
- **Paginación y ordenación en listados:**  
  No se implementó paginación ni ordenación en el endpoint de listado de propiedades.
- **Validación avanzada de archivos:**  
  No se validó el tipo ni el tamaño de las imágenes subidas.
- **Gestion de flujos de trabajo:**
  No se definieron mas flujos de trabajo debido a la falta de informacion suministrada
---

## Notas técnicas

- Todos los endpoints devuelven respuestas estandarizadas y claras.
- Los errores se devuelven en formato JSON con el campo `error`.
- Los datos enviados y recibidos deben cumplir con las validaciones indicadas en la documentación.

---