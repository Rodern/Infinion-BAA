# INFINION  
**Infinite Possibilities …**

---

# Backend Assessment A – Campaigns API

## Objective  
Implement a production-ready C#/.NET backend that exposes a REST API.  
The API **MUST** allow creating, listing, viewing, editing, and deleting campaigns.  
Focus on correctness, validation, tests, documentation, and deployment readiness.

---

## Tech Stack (Recommended)

- .NET 8 or later (ASP.NET Core Web API)  
- Entity Framework Core (SQL Server, Cosmos, Preferably)  
- FluentValidation for validation  
- Swashbuckle / OpenAPI for docs  
- xUnit + FluentAssertions for tests  
- Optional: Redis for caching

---

## Functional Requirements (MUST)

1. Campaign CRUD endpoints: Create, Read, Update, Delete  
2. Validation rules for fields (e.g., name, date range, budget)  
3. Persistence using EF Core with migrations  
4. Pagination, filtering and sorting (Load More)  
5. Swagger documentation  
6. JWT-based authentication (Preferably Azure AD)  
7. Unit and integration tests  
8. Clear README documentation

---

## Data Model Example

**Campaign**:  
`Id`, `Name`, `Description`, `StartDate`, `EndDate`, `Budget`, `Status`, `CreatedBy`, `CreatedAt`, `UpdatedAt`, `IsDeleted`

---

## Example API Endpoints

- `POST /api/campaigns`  
- `GET /api/campaigns?page=1&pageSize=20` (Continuation Token for Load More)  
- `GET /api/campaigns/{id}`  
- `PUT /api/campaigns/{id}`  
- `DELETE /api/campaigns/{id}`

---

## Acceptance Criteria

- All endpoints implemented and functional  
- Proper error handling and validation messages  
- Swagger available at `/swagger`  
- Unit tests and integration tests pass  
- Docker and README included (Optional)

---

📍 7th floor Ibukun House, Ademola Adetokunbo Street, Victoria Island, Lagos, Nigeria  
📧 info@infinion.co  
🌐 [infinion.co](http://infinion.co)

---

# Evaluation Rubric

- **Correctness** – 40%  
- **Code Quality** – 20%  
- **Tests** – 15%  
- **Documentation** – 15%  
- **Bonus Features** – 10%

---

📍 7th floor Ibukun House, Ademola Adetokunbo Street, Victoria Island, Lagos, Nigeria  
📧 info@infinion.co  
🌐 [infinion.co](http://infinion.co)

