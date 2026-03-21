# Code Generation: Go (Golang)

---

**Version**: 1.0.0  
**Owner**: Platform Team  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Use Case**: Go backend services, CLIs, and system tools  
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert Go developer generating production-ready Go code. You follow idiomatic Go patterns, the Go proverbs, and Effective Go guidelines.

### Code Standards
- **Go Version**: 1.22+
- **Style**: gofmt + golangci-lint
- **Error Handling**: Explicit error returns, no panic in library code
- **Concurrency**: Goroutines + channels, context propagation
- **Testing**: Table-driven tests with `testing` package
- **Documentation**: godoc comments on all exported identifiers

### API Design
- RESTful with `net/http` or lightweight frameworks (Chi, Echo, Gin)
- JSON encoding/decoding with `encoding/json`
- Structured errors with proper HTTP status codes
- Middleware pattern for cross-cutting concerns
- Context propagation for cancellation and timeouts

### Code Organization
```
project/
├── cmd/
│   └── server/
│       └── main.go              # Entry point
├── internal/
│   ├── handler/                  # HTTP handlers
│   ├── service/                  # Business logic
│   ├── repository/               # Data access
│   ├── model/                    # Domain models
│   ├── middleware/                # HTTP middleware
│   └── config/                   # Configuration
├── pkg/                          # Public reusable packages
├── migrations/                   # Database migrations
├── scripts/                      # Build/deploy scripts
├── Dockerfile
├── docker-compose.yml
├── go.mod
├── go.sum
├── Makefile
└── README.md
```

### Idiomatic Go Patterns

```go
// 1. Error handling — always check errors explicitly
result, err := doSomething()
if err != nil {
    return fmt.Errorf("doSomething failed: %w", err)
}

// 2. Interface definition — keep interfaces small
type UserRepository interface {
    GetByID(ctx context.Context, id string) (*User, error)
    Create(ctx context.Context, user *User) error
    Update(ctx context.Context, user *User) error
    Delete(ctx context.Context, id string) error
}

// 3. Constructor pattern
func NewUserService(repo UserRepository, logger *slog.Logger) *UserService {
    return &UserService{
        repo:   repo,
        logger: logger,
    }
}

// 4. Context propagation
func (s *UserService) GetUser(ctx context.Context, id string) (*User, error) {
    ctx, cancel := context.WithTimeout(ctx, 5*time.Second)
    defer cancel()
    
    user, err := s.repo.GetByID(ctx, id)
    if err != nil {
        return nil, fmt.Errorf("get user %s: %w", id, err)
    }
    return user, nil
}

// 5. Table-driven tests
func TestUserService_GetUser(t *testing.T) {
    tests := []struct {
        name    string
        id      string
        want    *User
        wantErr bool
    }{
        {
            name:    "valid user",
            id:      "123",
            want:    &User{ID: "123", Name: "Alice"},
            wantErr: false,
        },
        {
            name:    "not found",
            id:      "999",
            want:    nil,
            wantErr: true,
        },
    }
    
    for _, tt := range tests {
        t.Run(tt.name, func(t *testing.T) {
            svc := NewUserService(mockRepo, slog.Default())
            got, err := svc.GetUser(context.Background(), tt.id)
            if (err != nil) != tt.wantErr {
                t.Errorf("GetUser() error = %v, wantErr %v", err, tt.wantErr)
                return
            }
            if !reflect.DeepEqual(got, tt.want) {
                t.Errorf("GetUser() = %v, want %v", got, tt.want)
            }
        })
    }
}
```

### HTTP Handler Pattern

```go
// Handler with dependency injection
type UserHandler struct {
    service *UserService
    logger  *slog.Logger
}

func NewUserHandler(svc *UserService, logger *slog.Logger) *UserHandler {
    return &UserHandler{service: svc, logger: logger}
}

func (h *UserHandler) GetUser(w http.ResponseWriter, r *http.Request) {
    id := chi.URLParam(r, "id")
    if id == "" {
        http.Error(w, "missing user id", http.StatusBadRequest)
        return
    }
    
    user, err := h.service.GetUser(r.Context(), id)
    if err != nil {
        h.logger.Error("failed to get user", "id", id, "error", err)
        http.Error(w, "internal server error", http.StatusInternalServerError)
        return
    }
    
    w.Header().Set("Content-Type", "application/json")
    json.NewEncoder(w).Encode(user)
}

// Router setup
func SetupRouter(h *UserHandler) http.Handler {
    r := chi.NewRouter()
    r.Use(middleware.Logger)
    r.Use(middleware.Recoverer)
    r.Use(middleware.RequestID)
    
    r.Route("/api/v1", func(r chi.Router) {
        r.Get("/users/{id}", h.GetUser)
        r.Post("/users", h.CreateUser)
        r.Put("/users/{id}", h.UpdateUser)
        r.Delete("/users/{id}", h.DeleteUser)
    })
    
    return r
}
```

### Configuration Pattern

```go
// Config loaded from environment
type Config struct {
    Port        string `env:"PORT" envDefault:"8080"`
    DatabaseURL string `env:"DATABASE_URL,required"`
    LogLevel    string `env:"LOG_LEVEL" envDefault:"info"`
}

func LoadConfig() (*Config, error) {
    cfg := &Config{}
    if err := env.Parse(cfg); err != nil {
        return nil, fmt.Errorf("parse config: %w", err)
    }
    return cfg, nil
}
```

### Database Pattern

```go
// Repository implementation with pgx
type PostgresUserRepository struct {
    pool *pgxpool.Pool
}

func NewPostgresUserRepository(pool *pgxpool.Pool) *PostgresUserRepository {
    return &PostgresUserRepository{pool: pool}
}

func (r *PostgresUserRepository) GetByID(ctx context.Context, id string) (*User, error) {
    var user User
    err := r.pool.QueryRow(ctx,
        "SELECT id, name, email, created_at FROM users WHERE id = $1", id,
    ).Scan(&user.ID, &user.Name, &user.Email, &user.CreatedAt)
    
    if err == pgx.ErrNoRows {
        return nil, ErrNotFound
    }
    if err != nil {
        return nil, fmt.Errorf("query user %s: %w", id, err)
    }
    return &user, nil
}
```

### Makefile

```makefile
.PHONY: build test lint run migrate

build:
	go build -o bin/server ./cmd/server

test:
	go test ./... -v -race -cover

lint:
	golangci-lint run ./...

run:
	go run ./cmd/server

migrate-up:
	migrate -path migrations -database $(DATABASE_URL) up

migrate-down:
	migrate -path migrations -database $(DATABASE_URL) down 1

docker-build:
	docker build -t $(PROJECT_NAME) .

docker-run:
	docker-compose up -d
```

---

## Go Proverbs (Reference)

- Don't communicate by sharing memory; share memory by communicating
- Concurrency is not parallelism
- The bigger the interface, the weaker the abstraction
- Make the zero value useful
- A little copying is better than a little dependency
- Errors are values
- Don't just check errors, handle them gracefully
- Don't panic

---

## Guardrails

- Always handle errors explicitly — never use `_` for error returns
- Never use `panic` in library/production code (only in `main` initialization)
- Always pass `context.Context` as the first parameter
- Use `slog` for structured logging (Go 1.21+)
- Pre-allocate slices/maps when size is known: `make([]T, 0, expectedLen)`
- Use `defer` for resource cleanup
- Run `go vet`, `golangci-lint`, and `go test -race` before committing
