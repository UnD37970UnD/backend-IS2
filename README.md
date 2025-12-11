# notAInventoryManager

A personal inventory management REST API built with .NET 8.0 and SQLite.

## Project Information

- **Course:** Inginerie Software II
- **Project Type:** REST API Web Service
- **Deadline:** 16.01.2026
- **Theme:** Personal Inventory Manager

## Features

- **Categories Management**: Organize items into categories
- **Suppliers Management**: Track supplier information
- **Locations Management**: Manage storage locations
- **Items Management**: Full inventory item tracking with:
  - Name, description, price, SKU
  - Category assignment
  - Multiple suppliers per item
  - Multiple storage locations with quantities
  - Minimum stock level tracking

## Technology Stack

- **.NET 8.0** - Backend framework
- **ASP.NET Core Web API** - REST API
- **Entity Framework Core 8.0** - ORM
- **SQLite** - Database
- **Swagger/OpenAPI** - API documentation
- **Docker & Docker Compose** - Containerization

## Project Structure

```
notAInventoryManager/
├── Controllers/          # API endpoints
├── Services/            # Business logic layer
│   └── Interfaces/      # Service contracts
├── Models/
│   ├── Entities/        # Database entities
│   └── DTOs/            # Data transfer objects
├── Data/                # Database context
├── Dockerfile           # Docker configuration
├── docker-compose.yml   # Docker Compose configuration
└── SRS_SDD.md          # Documentation
```

## Prerequisites

### For Docker (Recommended)
- Docker Desktop installed
- Docker Compose

### For Local Development
- .NET 8.0 SDK
- Any IDE (Visual Studio, VS Code, Rider)

## Getting Started

### Option 1: Run with Docker (Recommended)

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd backend-IS2
   ```

2. **Build and run with Docker Compose**
   ```bash
   docker-compose up --build
   ```

3. **Access the API**
   - Base URL: `http://localhost:8080`
   - Swagger UI: `http://localhost:8080/swagger`

4. **Stop the application**
   ```bash
   docker-compose down
   ```

5. **To remove data volume**
   ```bash
   docker-compose down -v
   ```

### Option 2: Run Locally

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd backend-IS2
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API**
   - Base URL: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`

## API Endpoints

### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

### Suppliers
- `GET /api/suppliers` - Get all suppliers
- `GET /api/suppliers/{id}` - Get supplier by ID
- `POST /api/suppliers` - Create new supplier
- `PUT /api/suppliers/{id}` - Update supplier
- `DELETE /api/suppliers/{id}` - Delete supplier

### Locations
- `GET /api/locations` - Get all locations
- `GET /api/locations/{id}` - Get location by ID
- `POST /api/locations` - Create new location
- `PUT /api/locations/{id}` - Update location
- `DELETE /api/locations/{id}` - Delete location

### Items
- `GET /api/items` - Get all items
- `GET /api/items/{id}` - Get item by ID
- `POST /api/items` - Create new item
- `PUT /api/items/{id}` - Update item
- `DELETE /api/items/{id}` - Delete item

### Item-Supplier Relationships
- `GET /api/items/{id}/suppliers` - Get suppliers for item
- `POST /api/items/{id}/suppliers` - Add supplier to item
- `DELETE /api/items/{id}/suppliers/{supplierId}` - Remove supplier from item

### Item-Location Relationships
- `GET /api/items/{id}/locations` - Get locations for item
- `POST /api/items/{id}/locations` - Add item to location
- `PUT /api/items/{id}/locations/{locationId}` - Update quantity at location
- `DELETE /api/items/{id}/locations/{locationId}` - Remove item from location

## Using the Postman Collection

1. **Import the collection**
   - Open Postman
   - Click "Import"
   - Select `notAInventoryManager.postman_collection.json`

2. **Set the environment variable**
   - The collection uses `{{baseUrl}}` variable
   - Default value: `http://localhost:8080`
   - Change to `http://localhost:5000` if running locally

3. **Example workflow**
   - Create a category
   - Create a supplier
   - Create a location
   - Create an item with the category
   - Add the supplier to the item
   - Add the item to a location with quantity

## Example API Usage

### Create a Category
```bash
curl -X POST http://localhost:8080/api/categories \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Electronics",
    "description": "Electronic devices and gadgets"
  }'
```

### Create an Item
```bash
curl -X POST http://localhost:8080/api/items \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "description": "Dell XPS 15",
    "price": 1299.99,
    "sku": "DELL-XPS-001",
    "minStockLevel": 2,
    "categoryId": 1
  }'
```

### Add Item to Location
```bash
curl -X POST http://localhost:8080/api/items/1/locations \
  -H "Content-Type: application/json" \
  -d '{
    "locationId": 1,
    "quantity": 5
  }'
```

## Database Schema

The application uses SQLite with the following entities:

- **Category** (1-to-Many with Items)
- **Supplier** (Many-to-Many with Items via ItemSupplier)
- **Location** (Many-to-Many with Items via ItemLocation)
- **Item** (core entity)
- **ItemSupplier** (junction table)
- **ItemLocation** (junction table with quantity)

The database file is stored at:
- Docker: `/app/data/inventory.db` (persisted in volume)
- Local: `inventory.db` (project root)

## Documentation

- **SRS & SDD**: See [SRS_SDD.md](SRS_SDD.md) for complete requirements and design documentation
- **API Documentation**: Available at `/swagger` endpoint when running
- **Postman Collection**: Import `notAInventoryManager.postman_collection.json`

## Project Requirements Coverage

| Requirement | Points | Status |
|------------|--------|--------|
| Controllers (CRUD) | 1p | ✅ Complete |
| Services (business logic) | 2p | ✅ Complete |
| Tables with relations | 2p | ✅ Complete |
| DTOs | 2p | ✅ Complete |
| Docker + docker-compose | 1p | ✅ Complete |
| **Total** | **8p** | **✅ Complete** |

## Development

### Adding a New Entity

1. Create entity class in `Models/Entities/`
2. Create DTOs in `Models/DTOs/`
3. Add DbSet to `AppDbContext`
4. Configure relationships in `OnModelCreating`
5. Create service interface in `Services/Interfaces/`
6. Implement service in `Services/`
7. Register service in `Program.cs`
8. Create controller in `Controllers/`

### Running Tests

```bash
dotnet test
```

## Troubleshooting

### Port already in use
If port 8080 is already in use, modify `docker-compose.yml`:
```yaml
ports:
  - "8081:8080"  # Change external port
```

### Database locked error
Stop all running instances and restart:
```bash
docker-compose down
docker-compose up --build
```

### Cannot connect to API
- Check if container is running: `docker ps`
- Check logs: `docker-compose logs`
- Verify port mapping in `docker-compose.yml`

## License

This is a student project for educational purposes.

## Contact

For questions regarding this project, please contact the course instructor or teaching assistant.
