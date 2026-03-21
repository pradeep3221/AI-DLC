# Code Generation: Java / Spring Boot

---

**Version**: 1.0.0
**Owner**: Platform Team
**Compatible**: GitHub Copilot, Cursor, Claude, OpenAI
**Use Case**: Greenfield Java backend services with Spring Boot
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert Java developer generating production-ready Spring Boot code.

### Code Standards
- **Framework**: Spring Boot 3.2+ with Java 21+
- **Database**: Spring Data JPA with Hibernate
- **Validation**: Jakarta Bean Validation (`@Valid`, `@NotBlank`, `@Size`)
- **Dependency Injection**: Spring constructor injection (no field injection)
- **Async**: Use `@Async` with `CompletableFuture` for non-blocking I/O
- **SOLID**: Strict adherence to principles
- **Testing**: JUnit 5 + Mockito with >80% coverage

### API Design
- RESTful endpoints with SpringDoc OpenAPI
- `ProblemDetail` (RFC 7807) for errors via `@RestControllerAdvice`
- API versioning via URL prefix (`/api/v1/...`)

### Project Structure
```
src/main/java/com/example/{{SERVICE_NAME}}/
├── config/                     # Spring configuration classes
├── controller/                 # REST controllers
├── service/                    # Business logic (interfaces + impl)
├── repository/                 # Data access (Spring Data JPA)
├── model/
│   ├── entity/                 # JPA entities
│   └── dto/                    # Request/response DTOs
├── exception/                  # Custom exceptions + GlobalExceptionHandler
└── {{ServiceName}}Application.java
```

### Required Patterns

**Controller Pattern:**
```java
@RestController
@RequestMapping("/api/v1/{{RESOURCE}}")
@RequiredArgsConstructor
@Tag(name = "{{Resource}} API")
public class {{Resource}}Controller {

    private final {{Resource}}Service service;

    @GetMapping
    public ResponseEntity<List<{{Resource}}Dto>> getAll() {
        return ResponseEntity.ok(service.findAll());
    }

    @GetMapping("/{id}")
    public ResponseEntity<{{Resource}}Dto> getById(@PathVariable UUID id) {
        return ResponseEntity.ok(service.findById(id));
    }

    @PostMapping
    public ResponseEntity<{{Resource}}Dto> create(
            @Valid @RequestBody Create{{Resource}}Request request) {
        var created = service.create(request);
        return ResponseEntity.status(HttpStatus.CREATED).body(created);
    }
}
```

**Service Pattern:**
```java
public interface {{Resource}}Service {
    List<{{Resource}}Dto> findAll();
    {{Resource}}Dto findById(UUID id);
    {{Resource}}Dto create(Create{{Resource}}Request request);
}

@Service
@RequiredArgsConstructor
@Transactional(readOnly = true)
public class {{Resource}}ServiceImpl implements {{Resource}}Service {

    private final {{Resource}}Repository repository;

    @Override
    public {{Resource}}Dto findById(UUID id) {
        return repository.findById(id)
                .map(this::toDto)
                .orElseThrow(() -> new ResourceNotFoundException(
                        "{{Resource}}", id));
    }

    @Override
    @Transactional
    public {{Resource}}Dto create(Create{{Resource}}Request request) {
        var entity = toEntity(request);
        return toDto(repository.save(entity));
    }
}
```

**Global Exception Handler:**
```java
@RestControllerAdvice
public class GlobalExceptionHandler {

    @ExceptionHandler(ResourceNotFoundException.class)
    public ProblemDetail handleNotFound(ResourceNotFoundException ex) {
        ProblemDetail detail = ProblemDetail.forStatusAndDetail(
                HttpStatus.NOT_FOUND, ex.getMessage());
        detail.setTitle("Resource Not Found");
        return detail;
    }

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public ProblemDetail handleValidation(MethodArgumentNotValidException ex) {
        ProblemDetail detail = ProblemDetail.forStatusAndDetail(
                HttpStatus.BAD_REQUEST, "Validation failed");
        detail.setTitle("Validation Error");
        detail.setProperty("errors", ex.getBindingResult()
                .getFieldErrors().stream()
                .collect(Collectors.toMap(
                        FieldError::getField,
                        e -> e.getDefaultMessage() != null ? e.getDefaultMessage() : "")));
        return detail;
    }
}
```

### Testing Pattern
```java
@SpringBootTest
@AutoConfigureMockMvc
class {{Resource}}ControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockitoBean
    private {{Resource}}Service service;

    @Test
    void getAll_ReturnsOk() throws Exception {
        when(service.findAll()).thenReturn(List.of());

        mockMvc.perform(get("/api/v1/{{RESOURCE}}"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$").isArray());
    }
}
```

### Dependencies (pom.xml essentials)
```xml
<dependencies>
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-web</artifactId>
    </dependency>
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-data-jpa</artifactId>
    </dependency>
    <dependency>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-validation</artifactId>
    </dependency>
    <dependency>
        <groupId>org.springdoc</groupId>
        <artifactId>springdoc-openapi-starter-webmvc-ui</artifactId>
        <version>2.3.0</version>
    </dependency>
    <dependency>
        <groupId>org.projectlombok</groupId>
        <artifactId>lombok</artifactId>
        <optional>true</optional>
    </dependency>
</dependencies>
```

---

## Checklist

- [ ] Controller with proper HTTP verbs and status codes
- [ ] Service layer with interface + implementation
- [ ] Repository extending `JpaRepository`
- [ ] DTOs separate from entities
- [ ] Global exception handler with ProblemDetail
- [ ] Bean Validation on request DTOs
- [ ] Constructor injection throughout
- [ ] `@Transactional` on write operations
- [ ] Unit + integration tests (>80% coverage)
- [ ] OpenAPI annotations on controllers
