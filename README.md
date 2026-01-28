# ExamenWevAvanzadasStu - Microservicios con Service Discovery

Proyecto de microservicios con API Gateway y Service Discovery para gestion de Empresas y Clientes.

## Arquitectura

```
                    +------------------+
                    |   API Gateway    |
                    |   (Puerto 5000)  |
                    +--------+---------+
                             |
                    +--------v---------+
                    |   APIDiscovery   |
                    |   (Puerto 5003)  |
                    +--------+---------+
                             |
            +----------------+----------------+
            |                                 |
   +--------v---------+            +----------v-------+
   |   APIEmpresa     |            |    APICliente    |
   |   (Puerto 8085)  |            |   (Puerto 8087)  |
   +------------------+            +------------------+
```

## Servicios

| Servicio | Puerto | Descripcion |
|----------|--------|-------------|
| APIGateway | 5000 | Punto de entrada, autenticacion JWT |
| APIDiscovery | 5003 | Registro y descubrimiento de servicios |
| APIEmpresa | 8085 | CRUD de empresas (datos en memoria) |
| APICliente | 8087 | CRUD de clientes (datos en memoria) |

## Modelos de Datos

### Empresa
| Campo | Tipo |
|-------|------|
| Id | int |
| Nombre | string |
| Ruc | string |
| Direccion | string |

### Cliente
| Campo | Tipo |
|-------|------|
| Id | int |
| Nombre | string |
| Apellido | string |
| Numero | string |

## Ejecucion con Docker

```bash
docker-compose up --build
```

Para detener:
```bash
docker-compose down
```

## Endpoints

### Autenticacion (Gateway)

| Metodo | URL | Descripcion |
|--------|-----|-------------|
| POST | `/api/auth/login` | Obtener token JWT |

**Credenciales:** `admin` / `admin123`

**Body:**
```json
{
    "username": "admin",
    "password": "admin123"
}
```

### Empresas (a traves del Gateway)

| Metodo | URL | Descripcion |
|--------|-----|-------------|
| GET | `/empresas` | Listar todas |
| GET | `/empresas/{id}` | Obtener por ID |
| POST | `/empresas` | Crear empresa |
| PUT | `/empresas/{id}` | Actualizar empresa |
| DELETE | `/empresas/{id}` | Eliminar empresa |

**Crear/Actualizar Empresa:**
```json
{
    "id": 1,
    "nombre": "Mi Empresa",
    "ruc": "20123456789",
    "direccion": "Av. Principal 123"
}
```

### Clientes (a traves del Gateway)

| Metodo | URL | Descripcion |
|--------|-----|-------------|
| GET | `/clientes` | Listar todos |
| GET | `/clientes/{id}` | Obtener por ID |
| POST | `/clientes` | Crear cliente |
| PUT | `/clientes/{id}` | Actualizar cliente |
| DELETE | `/clientes/{id}` | Eliminar cliente |

**Crear/Actualizar Cliente:**
```json
{
    "id": 1,
    "nombre": "Juan",
    "apellido": "Perez",
    "numero": "999111222"
}
```

### Discovery

| Metodo | URL | Descripcion |
|--------|-----|-------------|
| GET | `/api/discovery/services` | Listar servicios registrados |
| GET | `/api/discovery/service/{name}` | Obtener servicio por nombre |
| GET | `/api/discovery/health` | Health check |

## Acceso Directo a las APIs

| Servicio | URL Base |
|----------|----------|
| Empresas | `http://localhost:8085/api/empresas` |
| Clientes | `http://localhost:8087/api/clientes` |
| Discovery | `http://localhost:5003/api/discovery` |

## Swagger UI

| Servicio | URL |
|----------|-----|
| Gateway | http://localhost:5000/swagger |
| Empresas | http://localhost:8085/swagger |
| Clientes | http://localhost:8087/swagger |
| Discovery | http://localhost:5003/swagger |

## Comandos Docker Utiles

```bash
# Ver contenedores corriendo
docker ps

# Detener un servicio especifico
docker stop apiempresa

# Iniciar un servicio especifico
docker start apiempresa

# Ver logs de un servicio
docker logs apiempresa

# Reconstruir un servicio especifico
docker-compose up --build apiempresa
```

## Datos de Prueba Iniciales

### Empresas
| ID | Nombre | RUC | Direccion |
|----|--------|-----|-----------|
| 1 | Tech Solutions S.A. | 20123456789 | Av. Principal 123 |
| 2 | Comercial ABC | 20987654321 | Jr. Comercio 456 |

### Clientes
| ID | Nombre | Apellido | Numero |
|----|--------|----------|--------|
| 1 | Juan | Perez | 999111222 |
| 2 | Maria | Lopez | 999333444 |

## Tecnologias

- .NET 10.0
- ASP.NET Core Web API
- Docker / Docker Compose
- JWT Authentication
- Service Discovery Pattern
