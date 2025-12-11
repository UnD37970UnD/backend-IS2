# notAInventoryManager - Software Requirements Specification (SRS) & Software Design Document (SDD)

**Project:** notAInventoryManager
**Course:** Inginerie Software II
**Date:** December 2025
**Deadline:** 16.01.2026

---

## Table of Contents

1. [Software Requirements Specification (SRS)](#software-requirements-specification-srs)
   - [Project Overview](#project-overview)
   - [User Stories](#user-stories)
   - [Functional Requirements](#functional-requirements)
   - [Non-Functional Requirements](#non-functional-requirements)
2. [Software Design Document (SDD)](#software-design-document-sdd)
   - [System Architecture](#system-architecture)
   - [Database Schema](#database-schema)
   - [API Endpoints](#api-endpoints)
   - [Technology Stack](#technology-stack)

---

## Software Requirements Specification (SRS)

### Project Overview

**notAInventoryManager** is a personal inventory management system designed to help users organize and track their belongings. The system allows users to store information about items including their names, descriptions, quantities, prices, categories, suppliers, and storage locations.

The application is built as a REST API service using .NET and SQLite database, containerized with Docker for easy deployment.

### User Stories

#### US-1: Manage Categories
**As a user**, I want to create, view, update, and delete categories so that I can organize my items into logical groups.

**Acceptance Criteria:**
- User can create a new category with name and description
- User can view all categories with item counts
- User can view a single category by ID
- User can update category details
- User can delete a category (items in that category will have their category set to null)

#### US-2: Manage Suppliers
**As a user**, I want to manage supplier information so that I can track where my items come from.

**Acceptance Criteria:**
- User can create a supplier with name, contact info, email, phone, and description
- User can view all suppliers with item counts
- User can view a single supplier by ID
- User can update supplier details
- User can delete a supplier (item-supplier relationships will be removed)

#### US-3: Manage Locations
**As a user**, I want to manage storage locations so that I know where my items are stored.

**Acceptance Criteria:**
- User can create a location with name and description
- User can view all locations with item counts and total quantities
- User can view a single location by ID
- User can update location details
- User can delete a location (item-location relationships will be removed)

#### US-4: Manage Items
**As a user**, I want to manage my inventory items with detailed information.

**Acceptance Criteria:**
- User can create an item with name, description, price, SKU, minimum stock level, and category
- User can view all items with summary information (category, total quantity, supplier count, location count)
- User can view a single item with full details including suppliers and locations
- User can update item details
- User can delete an item (all relationships will be removed)

#### US-5: Link Items to Suppliers
**As a user**, I want to track which suppliers provide which items.

**Acceptance Criteria:**
- User can view all suppliers for a specific item
- User can add a supplier to an item
- User can remove a supplier from an item
- An item can have multiple suppliers
- Cannot add the same supplier twice to an item

#### US-6: Track Item Locations and Quantities
**As a user**, I want to track where my items are stored and how many are at each location.

**Acceptance Criteria:**
- User can view all locations where an item is stored with quantities
- User can add an item to a location with a specific quantity
- If item already exists at location, quantity is added to existing quantity
- User can update the quantity of an item at a specific location
- User can remove an item from a location
- Total quantity across all locations is calculated automatically

### Functional Requirements

#### FR-1: CRUD Operations
The system must provide full CRUD (Create, Read, Update, Delete) operations for:
- Categories
- Suppliers
- Locations
- Items

#### FR-2: Relationship Management
The system must support:
- Many-to-One relationship between Items and Categories
- Many-to-Many relationship between Items and Suppliers
- Many-to-Many relationship between Items and Locations (with quantity tracking)

#### FR-3: Data Validation
The system must validate:
- Required fields (name fields must not be empty)
- Data types (price must be decimal, quantities must be integers)
- Referential integrity (cannot link to non-existent categories, suppliers, or locations)

#### FR-4: Data Persistence
The system must:
- Store all data in SQLite database
- Automatically create database on first run
- Maintain data integrity through proper foreign key relationships

### Non-Functional Requirements

#### NFR-1: Performance
- API responses should be delivered within 1 second for standard operations
- Database queries should be optimized using proper indexing

#### NFR-2: Scalability
- System should handle at least 10,000 items without performance degradation
- Database design should support future extensions

#### NFR-3: Usability
- API should follow RESTful conventions
- API documentation should be available via Swagger/OpenAPI
- Responses should use standard HTTP status codes

#### NFR-4: Deployment
- Application must be deployable via Docker
- Docker Compose must be provided for easy setup
- Database should persist via Docker volumes

#### NFR-5: Maintainability
- Code should follow Clean Architecture principles
- Services should be loosely coupled via interfaces
- DTOs should separate internal models from API contracts

---

## Software Design Document (SDD)

### System Architecture

The application follows a layered architecture pattern:

```mermaid
graph TB
    A[Controllers Layer<br/>API Endpoints, HTTP Request Handling]
    B[Services Layer<br/>Business Logic, Validation]
    C[Data Access Layer<br/>Entity Framework, DbContext]
    D[SQLite Database<br/>Data Persistence]

    A --> B
    B --> C
    C --> D

    style A fill:#e1f5ff
    style B fill:#fff4e1
    style C fill:#ffe1f5
    style D fill:#e1ffe1
```

**Architecture Components:**

1. **Controllers Layer**
   - `CategoriesController`: Handles category CRUD operations
   - `SuppliersController`: Handles supplier CRUD operations
   - `LocationsController`: Handles location CRUD operations
   - `ItemsController`: Handles item CRUD and relationship operations

2. **Services Layer**
   - `CategoryService`: Business logic for categories
   - `SupplierService`: Business logic for suppliers
   - `LocationService`: Business logic for locations
   - `ItemService`: Business logic for items
   - `ItemSupplierService`: Business logic for item-supplier relationships
   - `ItemLocationService`: Business logic for item-location relationships

3. **Data Access Layer**
   - `AppDbContext`: Entity Framework DbContext
   - Entity models with navigation properties
   - Fluent API configuration for relationships

4. **DTOs (Data Transfer Objects)**
   - Request DTOs (`CreateXxxDto`, `UpdateXxxDto`)
   - Response DTOs (`XxxDto`, `ItemListDto`)
   - Separate DTOs for different use cases

### Database Schema

#### Entity Relationship Diagram

```mermaid
erDiagram
    CATEGORY ||--o{ ITEM : "has"
    ITEM ||--o{ ITEM_SUPPLIER : "has"
    SUPPLIER ||--o{ ITEM_SUPPLIER : "supplies"
    ITEM ||--o{ ITEM_LOCATION : "stored_in"
    LOCATION ||--o{ ITEM_LOCATION : "contains"

    CATEGORY {
        int Id PK
        string Name
        string Description
        datetime CreatedAt
        datetime UpdatedAt
    }

    SUPPLIER {
        int Id PK
        string Name
        string ContactInfo
        string Email
        string Phone
        string Description
        datetime CreatedAt
        datetime UpdatedAt
    }

    LOCATION {
        int Id PK
        string Name
        string Description
        datetime CreatedAt
        datetime UpdatedAt
    }

    ITEM {
        int Id PK
        string Name
        string Description
        decimal Price
        string Sku
        int MinStockLevel
        int CategoryId FK
        datetime CreatedAt
        datetime UpdatedAt
    }

    ITEM_SUPPLIER {
        int ItemId PK,FK
        int SupplierId PK,FK
        datetime CreatedAt
    }

    ITEM_LOCATION {
        int ItemId PK,FK
        int LocationId PK,FK
        int Quantity
        datetime CreatedAt
        datetime UpdatedAt
    }
```

#### Table Descriptions

**Category**
- Stores item categories (e.g., Electronics, Tools)
- One-to-Many relationship with Items

**Supplier**
- Stores supplier information
- Many-to-Many relationship with Items via ItemSupplier

**Location**
- Stores storage location information
- Many-to-Many relationship with Items via ItemLocation

**Item**
- Core entity storing item information
- Has foreign key to Category
- Related to Suppliers via ItemSupplier junction table
- Related to Locations via ItemLocation junction table

**ItemSupplier**
- Junction table for Item-Supplier many-to-many relationship
- Composite primary key (ItemId, SupplierId)

**ItemLocation**
- Junction table for Item-Location many-to-many relationship
- Stores quantity of item at each location
- Composite primary key (ItemId, LocationId)

### API Endpoints

#### Categories API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/categories` | Get all categories | - | `CategoryDto[]` |
| GET | `/api/categories/{id}` | Get category by ID | - | `CategoryDto` |
| POST | `/api/categories` | Create category | `CreateCategoryDto` | `CategoryDto` |
| PUT | `/api/categories/{id}` | Update category | `UpdateCategoryDto` | `CategoryDto` |
| DELETE | `/api/categories/{id}` | Delete category | - | `204 No Content` |

#### Suppliers API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/suppliers` | Get all suppliers | - | `SupplierDto[]` |
| GET | `/api/suppliers/{id}` | Get supplier by ID | - | `SupplierDto` |
| POST | `/api/suppliers` | Create supplier | `CreateSupplierDto` | `SupplierDto` |
| PUT | `/api/suppliers/{id}` | Update supplier | `UpdateSupplierDto` | `SupplierDto` |
| DELETE | `/api/suppliers/{id}` | Delete supplier | - | `204 No Content` |

#### Locations API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/locations` | Get all locations | - | `LocationDto[]` |
| GET | `/api/locations/{id}` | Get location by ID | - | `LocationDto` |
| POST | `/api/locations` | Create location | `CreateLocationDto` | `LocationDto` |
| PUT | `/api/locations/{id}` | Update location | `UpdateLocationDto` | `LocationDto` |
| DELETE | `/api/locations/{id}` | Delete location | - | `204 No Content` |

#### Items API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/items` | Get all items | - | `ItemListDto[]` |
| GET | `/api/items/{id}` | Get item by ID | - | `ItemDto` |
| POST | `/api/items` | Create item | `CreateItemDto` | `ItemDto` |
| PUT | `/api/items/{id}` | Update item | `UpdateItemDto` | `ItemDto` |
| DELETE | `/api/items/{id}` | Delete item | - | `204 No Content` |

#### Item-Supplier Relationships API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/items/{id}/suppliers` | Get suppliers for item | - | `ItemSupplierDto[]` |
| POST | `/api/items/{id}/suppliers` | Add supplier to item | `AddItemSupplierDto` | `ItemSupplierDto` |
| DELETE | `/api/items/{id}/suppliers/{sid}` | Remove supplier from item | - | `204 No Content` |

#### Item-Location Relationships API

| Method | Endpoint | Description | Request Body | Response |
|--------|----------|-------------|--------------|----------|
| GET | `/api/items/{id}/locations` | Get locations for item | - | `ItemLocationDto[]` |
| POST | `/api/items/{id}/locations` | Add item to location | `AddItemLocationDto` | `ItemLocationDto` |
| PUT | `/api/items/{id}/locations/{lid}` | Update quantity at location | `UpdateItemLocationDto` | `ItemLocationDto` |
| DELETE | `/api/items/{id}/locations/{lid}` | Remove item from location | - | `204 No Content` |

### Technology Stack

**Backend Framework:**
- .NET 8.0
- ASP.NET Core Web API

**Database:**
- SQLite (file-based relational database)
- Entity Framework Core 8.0 (ORM)

**API Documentation:**
- Swagger/OpenAPI (Swashbuckle)

**Containerization:**
- Docker
- Docker Compose

**Development Tools:**
- C# 12
- LINQ for data queries
- Dependency Injection (built-in)

### Deployment Architecture

```mermaid
graph TB
    subgraph Docker["Docker Container"]
        subgraph Runtime[".NET 8 Runtime"]
            API["notAInventoryManager<br/>(ASP.NET Core Web API)"]
            DB["SQLite Database<br/>/app/data/inventory.db"]
            API --> DB
        end
    end

    Client["Client/Browser"] -->|Port 8080| API
    Volume["Docker Volume<br/>inventory-data"] -.->|Persists| DB

    style Docker fill:#e3f2fd
    style Runtime fill:#fff9c4
    style API fill:#c8e6c9
    style DB fill:#ffccbc
    style Volume fill:#f8bbd0
    style Client fill:#e1bee7
```

**Deployment Steps:**

1. Build Docker image:
   ```bash
   docker-compose build
   ```

2. Start container:
   ```bash
   docker-compose up -d
   ```

3. Access API:
   - Base URL: `http://localhost:8080`
   - Swagger UI: `http://localhost:8080/swagger`

4. Data persistence:
   - SQLite database stored in Docker volume `inventory-data`
   - Data persists across container restarts

### Activity Diagram - Create Item with Location

```mermaid
flowchart TD
    Start([Start]) --> PostItem[POST /api/items]
    PostItem --> ValidateItem{Validate<br/>Item Data}
    ValidateItem -->|Invalid| Error1[Return 400<br/>Bad Request]
    ValidateItem -->|Valid| CreateItem[Create Item in DB]
    CreateItem --> PostLocation[POST /api/items/id/locations]
    PostLocation --> ValidateLocation{Validate<br/>Location}
    ValidateLocation -->|Not Found| Error2[Return 404<br/>Not Found]
    ValidateLocation -->|Exists| AddToLocation[Add Item to Location<br/>with Quantity]
    AddToLocation --> ReturnDetails[Return Item Details<br/>with Location Info]
    ReturnDetails --> End([End])
    Error1 --> End
    Error2 --> End

    style Start fill:#90ee90
    style End fill:#ffcccb
    style CreateItem fill:#87ceeb
    style AddToLocation fill:#87ceeb
    style Error1 fill:#ff6b6b
    style Error2 fill:#ff6b6b
    style ValidateItem fill:#ffd700
    style ValidateLocation fill:#ffd700
```

---

## Grading Criteria Coverage

### ETAPA II: Proiectare (2.0p)
- ✅ User Stories documented
- ✅ Database schema with relationships
- ✅ Activity diagram included
- ✅ Complete SRS and SDD documentation

### ETAPA III: Dezvoltare și Deployment (8.0p)
- ✅ **1p** - Controllers covering all CRUD actions
  - 4 main controllers: Categories, Suppliers, Locations, Items
  - Full CRUD operations on all entities

- ✅ **2p** - Services implementing business logic
  - 6 services with interfaces
  - Proper separation of concerns
  - Business validation and data transformation

- ✅ **2p** - Database tables/entities with relationships
  - 6 entities: Category, Supplier, Location, Item, ItemSupplier, ItemLocation
  - Many-to-One: Item → Category
  - Many-to-Many: Item ↔ Supplier (via ItemSupplier)
  - Many-to-Many: Item ↔ Location (via ItemLocation with quantity)

- ✅ **2p** - Data Transfer Objects (DTOs)
  - Separate DTOs for Create, Update, and Response operations
  - DTOs for all entities and relationships

- ✅ **1p** - Docker deployment with docker-compose
  - Dockerfile for application
  - docker-compose.yml for orchestration
  - Volume persistence for database

**Total: 10 points**

---

## Conclusion

The notAInventoryManager system provides a complete solution for personal inventory management with full CRUD operations, relationship tracking, and easy deployment via Docker. The architecture follows best practices with layered design, dependency injection, and separation of concerns through DTOs and service interfaces.
