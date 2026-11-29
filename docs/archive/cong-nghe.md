# Danh sách công nghệ trong tài liệu IN4533 – Chương 2 (Lập trình Back End)

Nguồn: `IN4533-Ch02-Tong-quan-Backend-day-du.pdf` (Phần A, B, C)

## 1. Cơ sở dữ liệu (Database)

| Công nghệ | Loại | Ghi chú |
|---|---|---|
| PostgreSQL 17 | RDBMS (SQL) | DBMS quan hệ mã nguồn mở, dùng làm lõi EduHub |
| MongoDB 8 | NoSQL (document) | Lưu document BSON giống JSON, schema linh hoạt |
| Redis 7 | In-memory key–value | Cache, hỗ trợ TTL, dùng chung nhiều server |
| SQL Server / MySQL | RDBMS | Được nhắc đến khi so sánh DBMS |
| Neon, Supabase | Cloud DB | Dịch vụ PostgreSQL đám mây |

**Khái niệm CSDL:** bảng, khoá chính (PK), khoá ngoại (FK), quan hệ 1–n / n–n, ACID, index (B-tree), JOIN, transaction, `SELECT … FOR UPDATE`, SQL injection.

## 2. Ngôn ngữ truy vấn & ORM

- **SQL**: DDL, DML, DQL, TCL (`CREATE/ALTER/DROP`, `INSERT/UPDATE/DELETE`, `SELECT/JOIN/GROUP BY`, `BEGIN/COMMIT/ROLLBACK`)
- **MongoDB Query Language** (mongosh): `insertOne/insertMany`, `find`, `updateOne/updateMany`, `deleteOne`, `$lookup`, toán tử `$set`, `$inc`, `$push`, `$gte`…
- **EF Core** (Entity Framework Core) – ORM của .NET
- **Dapper** – micro-ORM, viết SQL thủ công có tham số hoá

## 3. Ngôn ngữ & nền tảng lập trình

- **C#**
- **.NET 10 / .NET 8 / .NET 9**
- **ASP.NET Core** (Web API), **Kestrel** (web server tích hợp)
- **HybridCache** (.NET 9+), `IDistributedCache`, `IMemoryCache`
- `Microsoft.Extensions.Caching.StackExchangeRedis`
- `Microsoft.AspNetCore.Mvc.Testing`
- `Microsoft.AspNetCore.RateLimiting`
- `PasswordHasher<T>` (ASP.NET Core Identity)
- `ProblemDetails` (ASP.NET Core)
- `dotnet CLI` (`dotnet new`, `dotnet publish`, `dotnet test`, `dotnet dev-certs`, `dotnet user-secrets`)

## 4. API & Giao thức

- **REST** (6 nguyên tắc: Client–Server, Stateless, Cacheable, Uniform Interface, Layered, HATEOAS)
- **HTTP/1.1** – method (GET, POST, PUT, PATCH, DELETE), status code (200, 201, 204, 400, 401, 403, 404, 409, 422, 429, 500)
- **JSON** – cú pháp, request/response
- **JSON API**
- **Problem Details (RFC 9457)** – chuẩn mô tả lỗi
- **HATEOAS**
- **API Versioning** (URI, header, query)
- **JWT** (JSON Web Token) – xác thực stateless
- **ISO 8601** – định dạng ngày giờ

## 5. Caching

- **Redis** – cache tầng server
- **Cache-aside, Read-through, Write-through, Write-behind**
- **TTL, Invalidation, Cache stampede** (lock, jitter)
- **IMemoryCache, HybridCache, IDistributedCache**
- **StackExchange.Redis**
- Cache HTTP: **Cache-Control, ETag**
- **CDN**

## 6. Bảo mật (Security)

- **CORS** – Same-Origin Policy, preflight (OPTIONS), các header `Access-Control-Allow-*`
- **SSL/TLS, HTTPS, TLS 1.3 handshake, HSTS**
- **Chứng chỉ số** – Root CA, Intermediate CA, Let's Encrypt, self-signed, `dotnet dev-certs`
- **OWASP Top 10 (2021)** – A01–A10
- **SQL Injection** – phòng bằng tham số hoá (EF Core, Dapper `@param`)
- **XSS** – Stored / Reflected / DOM-based; CSP, `HttpOnly`, `Secure`, `SameSite`
- **Hash mật khẩu** – Argon2id, bcrypt, PBKDF2, MD5/SHA-1 (không khuyến nghị), Salt
- **Quản lý secret** – user-secrets, biến môi trường, Key Vault, Docker secrets
- **Rate limiting** – fixed window, `429 Too Many Requests`
- **Firewall / WAF**, reverse proxy, phân vùng mạng

## 7. Web Server & Hạ tầng

- **Nginx** – reverse proxy, `upstream`, load balancing (round robin, weight, `least_conn`, `ip_hash`), HTTPS, file tĩnh
- **MS IIS** (Internet Information Services) + **ASP.NET Core Module (ANCM)**
- **Kestrel** – web server ASP.NET Core
- **Reverse proxy**, **Load balancing**
- **X-Forwarded-For / X-Real-IP / X-Forwarded-Proto**
- **HTTP → HTTPS redirect (301)**

## 8. Message Brokers (Hàng đợi tin nhắn)

- **Apache Kafka 3.9.0** – topic, partition, offset, consumer group, chế độ KRaft
- **Confluent.Kafka** – client .NET (Producer/Consumer)
- **RabbitMQ** – queue linh hoạt
- **Azure Service Bus** – message broker đám mây
- **Queue vs Pub/Sub**
- Mức bảo đảm giao tin: **at-most-once, at-least-once, exactly-once**
- **SMTP** – gửi email

## 9. Kiến trúc & Thiết kế hệ thống

- **Kiến trúc 3 lớp** (Presentation – Business – Data)
- **Clean Architecture** (Domain – Application – Infrastructure – API)
- **DDD** (Domain-Driven Design) – Entity, Value Object, Aggregate, Aggregate Root, Bounded Context, Ubiquitous Language
- **CQRS** (Command Query Responsibility Segregation)
- **Dependency Injection** / **Dependency Inversion**
- **Repository Pattern**

## 10. Kiểm thử (Testing)

- **Kim tự tháp test** – Unit / Integration / E2E
- **xUnit** – `[Fact]`, `[Theory]`, `[InlineData]`, mẫu **AAA** (Arrange–Act–Assert)
- **Moq** – mock, `Setup`, `Verify`, `It.IsAny`, `Times.Once`
- **WebApplicationFactory** – integration test in-memory
- **Testcontainers** – PostgreSQL trong Docker cho test
- **Playwright** – E2E giao diện web
- **Postman** – collection, biến môi trường, tab Tests
- **Newman** – chạy Postman collection trong CI
- **curl** – kiểm thử API bằng dòng lệnh
- **Code coverage** – coverlet, `XPlat Code Coverage`, ReportGenerator, Cobertura

## 11. Container & DevOps

- **Docker** – image, container, volume, network
- **Dockerfile** – multi-stage build (`FROM`, `WORKDIR`, `COPY`, `RUN`, `EXPOSE`, `ENTRYPOINT`)
- **Docker Compose** – `compose.yaml`, `docker compose up/down/ps/logs/exec`
- **Docker Desktop**
- **Docker Hub / GHCR** – registry
- **`.dockerignore`, `.env`, `.gitignore`**
- **CI** (Continuous Integration)

## 12. Công cụ hỗ trợ

| Công cụ | Mục đích |
|---|---|
| psql | CLI của PostgreSQL |
| DBeaver | GUI quản lý CSDL |
| pgAdmin | GUI quản lý PostgreSQL |
| mongosh | Shell MongoDB |
| MongoDB Compass | GUI MongoDB |
| redis-cli | CLI của Redis |
| VS Code | Trình soạn thảo / extension |
| Postman / Newman | Kiểm thử API |
| curl | Gọi API dòng lệnh |
| Git / GitHub | Quản lý mã nguồn |
| Nginx | Web server / reverse proxy |

## 13. Khái niệm kiến trúc mạng & vận hành

- **Stateless / Stateful**
- **Session vs JWT**
- **Replica (đọc)**, **Sharding** (MongoDB)
- **Healthcheck**, **depends_on (service_healthy)**
- **Bảo mật nhiều lớp (defense in depth)**
- **Idempotent** – xử lý trùng lặp an toàn
