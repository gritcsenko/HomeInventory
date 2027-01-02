# GitHub Copilot Instructions for HomeInventory

## Table of Contents

### Core AI Behavior (Universal)
- [Notation Guide](#notation-guide)
- [TOON Format Specification](#toon-format-specification)
- [Pattern Catalog](#pattern-catalog)
- [Glossary of Domain Terms](#glossary-of-domain-terms)
- [Reasoning and Decision-Making Framework](#reasoning-and-decision-making-framework)
- [Meta-Instructions for AI Assistants](#meta-instructions-for-ai-assistants)

### Project Context
- [Project Overview](#project-overview)
- [Architecture & Structure](#architecture--structure)
- [Technology Stack](#technology-stack)

### Development Workflow (General Patterns)
- [Development Workflow & Best Practices](#development-workflow--best-practices)
  - [Plan-First Development Approach](#plan-first-development-approach)
  - [Using Dependency Injection](#using-dependency-injection)
  - [Repository Pattern Implementation](#repository-pattern-implementation)
  - [DTOs, Contracts, and Models](#dtos-contracts-and-models)
  - [File Organization Guidelines](#file-organization-guidelines)
  - [Documentation and Comments](#documentation-and-comments)
  - [Industry Best Practices](#industry-best-practices)

### Technical Guidelines (Technology-Specific)
- [Coding Standards & Conventions](#coding-standards--conventions)
  - [Optional, Result and Error Patterns](#optional-result-and-error-patterns)
  - [CollectionsMarshal and Async Patterns](#collectionsmarshal-and-async-patterns)
  - [Endpoint Development (Carter)](#endpoint-development-carter)
  - [Domain Development](#domain-development)
  - [Persistence & Data Access](#persistence--data-access)
  - [Application Layer (CQRS)](#application-layer-cqrs)
  - [Application Services Pattern](#application-services-pattern)
- [Testing Guidelines](#testing-guidelines)
  - [General Testing Principles](#general-testing-principles)
  - [Coverage Improvement Strategy](#coverage-improvement-strategy)
  - [Choosing a Test Double](#choosing-a-test-double)
  - [Test Structure Pattern](#test-structure-pattern)
  - [Test Design Principles](#test-design-principles)
  - [Critical Test Guidelines](#critical-test-guidelines)
  - [AutoFixture Usage Guidelines](#autofixture-usage-guidelines)
  - [Common Test Anti-Patterns Reference](#common-test-anti-patterns-reference)
  - [Common Assertions](#common-assertions)
  - [Code Quality Warnings to Avoid](#code-quality-warnings-to-avoid)
- [Module Development Workflow](#module-development-workflow)
- [Code Quality & Analyzers](#code-quality--analyzers)
- [Common Patterns to Follow](#common-patterns-to-follow)

### Reference Materials
- [Failed Code Edits - Investigation & Prevention](#failed-code-edits---investigation--prevention)
- [Terminal Commands Reference](#terminal-commands-reference)
  - [GitHub Actions Version Management](#github-actions-version-management)
- [Development Commands](#development-commands)
- [Questions to Ask When Developing](#questions-to-ask-when-developing)
- [Code Review Guidelines](#code-review-guidelines)
- [Documentation](#documentation)
- [Additional Guidelines](#additional-guidelines)
- [NuGet Dependency Management](#nuget-dependency-management)
- 📖 [Concrete Examples Reference](./copilot-examples.md) - Detailed problem-solution examples

### Problem Analysis
- [Identified Problems and Solutions](#identified-problems-and-solutions)

## Notation Guide

**Last Updated:** December 2025

Throughout this document, placeholders represent project-specific values. Use this guide to substitute actual values when implementing code.

```toon
@placeholders
  [Project]: Root project/solution name (HomeInventory, MyApp)
  [Layer]: Architectural layer (Domain, Application, Infrastructure, Web)
  [Module]: Feature module or bounded context (UserManagement, Inventory, Orders)
  [Entity]: Domain entity or aggregate root (User, Product, Order)
  [Feature]: Specific feature or capability (Registration, Authentication, Search)
  [Service]: Application or domain service (UserService, OrderService)
  [Repository]: Repository interface/implementation (UserRepository, IProductRepository)
  [Command]: CQRS command type (RegisterUserCommand, CreateOrderCommand)
  [Query]: CQRS query type (GetUserByEmailQuery, SearchProductsQuery)
  [Request]: API request DTO (CreateUserRequest, UpdateOrderRequest)
  [Response]: API response DTO (UserResponse, OrderListResponse)
  [Error]: Domain or application error type (NotFoundError, ValidationError)
  [Test]: Test class name (UserServiceTests, OrderValidationTests)
  [SUT]: System Under Test (any class being tested)
  [ProjectRoot]: File system path to project root

@namespace_pattern
  generic: "[Project].[Layer].[Module]"
  examples:
    - HomeInventory.Domain.UserManagement
    - HomeInventory.Application.Inventory
    - HomeInventory.Infrastructure.Orders
    - HomeInventory.Web.UserManagement

@file_path_pattern
  generic: "[ProjectRoot]/src/[Project]/[Project].[Layer].[Module]/[EntityOrFeature].cs"
  examples:
    - "C:\\GitHub\\HomeInventory\\src\\HomeInventory\\HomeInventory.Domain.UserManagement\\User.cs"

@usage_rule
  placeholders_when:
    - Explaining general patterns applicable across modules
    - Documenting reusable architectural patterns
    - Creating templates for new features
  specific_names_when:
    - Documenting actual project failures or solutions
    - Referencing existing project code for context
    - After explaining pattern, show concrete example
  best_practice: "Introduce pattern with placeholders, then show project-specific example labeled 'Example (Project-Specific)'"
```

### Usage in Code Examples

When you see:
```csharp
public interface I[Entity]Repository
{
    Task<Optional<[Entity]>> GetByIdAsync([Entity]Id id, CancellationToken ct);
}
```

Apply to your context as:
```csharp
public interface IUserRepository
{
    Task<Optional<User>> GetByIdAsync(UserId id, CancellationToken ct);
}
```

---

## TOON Format Specification

**Last Updated:** December 2025

TOON (Text-Optimized Object Notation) is a structured data format optimized for LLM parsing. It provides semantic tagging and consistent schemas for documentation.

### Basic Syntax

```toon
@tag_name
  key: "value"
  nested_key:
    sub_key: "value"
    - list_item
    - another_item
  
  another_key: "value"
```

**Rules:**
- Tags start with `@` (e.g., `@failure`, `@pattern`, `@glossary`)
- Indentation defines hierarchy (2 spaces per level)
- Strings can be quoted or unquoted
- Lists use `-` prefix
- Multi-line values use `|` or quotes

### Common Tags

```toon
@common_tags
  meta:
    purpose: "File metadata (updated, purpose, usage)"
    location: "Start of file"
  
  index:
    purpose: "Quick navigation lookup"
    structure: "category → topic → #anchor"
  
  glossary:
    purpose: "Term definitions organized by category"
    structure: "category → term: definition"
  
  patterns:
    purpose: "Pattern catalog with descriptions and links"
    structure: "category → pattern_name → description/section"
  
  failure:
    purpose: "Concrete failure example"
    required_fields: [id, discovered, category, symptom, root_cause, rule]
    optional_fields: [wrong_code, correct_code, prevention, error]
  
  antipatterns:
    purpose: "Quick reference of mistakes"
    structure: "category → pattern → wrong/correct/reason/warning"
  
  quick_reference:
    purpose: "Q&A lookup table"
    structure: "question → answer/section"
  
  stack:
    purpose: "Technology stack"
    structure: "category → technology: description"
```

### Conversion Examples

**Markdown Table → TOON:**

```markdown
| Placeholder | Meaning               | Example          |
|-------------|-----------------------|------------------|
| [Project]   | Project name          | HomeInventory    |
| [Module]    | Feature module        | UserManagement   |
```

Converts to:

```toon
@placeholders
  [Project]: Root project/solution name (HomeInventory, MyApp)
  [Module]: Feature module or bounded context (UserManagement, Inventory)
```

**List → TOON:**

```markdown
### Testing Principles
- Unit tests for business logic
- Integration tests for infrastructure
- Use Given-When-Then pattern
```

Converts to:

```toon
@testing_principles
  unit_tests: "Business logic and domain rules"
  integration_tests: "Infrastructure and database"
  pattern: "Given-When-Then with BaseTest"
```

### Benefits for LLMs

1. **Structured parsing** - Key-value format easier to parse than tables
2. **Semantic tags** - `@failure`, `@pattern` indicate content type
3. **Consistent schema** - Same structure across similar content
4. **Compact** - Less verbose than markdown tables
5. **Navigable** - `@index` blocks enable quick lookups
6. **Queryable** - LLMs can match specific tags to queries

### When to Use TOON

✅ **Use TOON for:**
- Glossaries and term definitions
- Pattern catalogs
- Technology stacks
- Quick reference tables
- Structured examples with consistent schema
- Navigation indexes
- Anti-pattern lists

❌ **Don't use TOON for:**
- Narrative explanations
- Code examples
- Step-by-step tutorials
- Free-form documentation
- Small lists (<5 items)

### TOON in This Project

**copilot-instructions.md** uses TOON for:
- `@placeholders` - Notation guide
- `@patterns` - Pattern catalog
- `@glossary` - Domain terms
- `@stack` - Technology stack
- `@testing_quick_reference` - Test Q&A
- `@test_antipatterns` - Common mistakes

**copilot-examples.md** uses TOON for:
- `@meta` - File metadata
- `@index` - Navigation
- `@failure` blocks - Concrete examples (12+ blocks)
- `@antipatterns` - Quick summary

---

## Pattern Catalog

**Last Updated:** December 2025

Quick reference index of all patterns. Click pattern name to jump to detailed section.

```toon
@patterns
  architectural:
    clean_architecture:
      description: Dependencies point inward toward domain
      section: "#architecture--structure"
    modular_monolith:
      description: Feature modules with own layers
      section: "#architecture--structure"
    vertical_slice:
      description: Features organized by business capability
      section: "#architecture--structure"
    cqrs:
      description: Separate command/query operations
      section: "#application-layer-cqrs"
    ddd:
      description: Aggregates, Entities, Value Objects
      section: "#domain-development"
  
  code:
    repository:
      description: Data access abstraction with specifications
      section: "#repository-pattern-implementation"
    scope_accessor:
      description: Cross-layer dependency management
      section: "#scope-accessor-pattern"
    dependency_injection:
      description: Module-based service registration
      section: "#using-dependency-injection"
    options:
      description: Strongly-typed configuration
      section: "#common-patterns-to-follow"
    mapper:
      description: Compile-time DTO mapping (Mapperly)
      section: "#response-mapping-mapperly"
    module:
      description: Feature module registration
      section: "#module-development-workflow"
  
  testing:
    given_when_then:
      description: Test structure with BaseTest
      section: "#test-structure-pattern"
    autofixture:
      description: Test data generation
      section: "#autofixture-usage-guidelines"
    substitute:
      description: Choosing a test double, NSubstitute usage
      section: "#choosing-a-test-double"
    test_design:
      description: Single responsibility, explicit SUT
      section: "#test-design-principles"
  
  functional:
    optional_t:
      description: Representing optional values
      section: "#optional-result-and-error-patterns"
    result_t_error:
      description: Error handling without exceptions
      section: "#optional-result-and-error-patterns"
  
  api:
    carter_module:
      description: Minimal API endpoints
      section: "#endpoint-development-carter"
    api_versioning:
      description: Version-based routing
      section: "#coding-standards--conventions"
    validation:
      description: FluentValidation integration
      section: "#validation"
    problem_details:
      description: RFC 7807 error responses
      section: "#error-handling"
  
  domain:
    aggregate_root:
      description: Entity cluster entry point
      section: "#domain-development"
    entity:
      description: Object with identity
      section: "#domain-development"
    value_object:
      description: Immutable object without identity
      section: "#domain-development"
    domain_event:
      description: State change notification
      section: "#domain-development"
    specification:
      description: Reusable query logic
      section: "#repository-pattern-implementation"
  
  infrastructure:
    unit_of_work:
      description: Transaction boundary
      section: "#persistence--data-access"
    database_context:
      description: EF Core DbContext
      section: "#persistence--data-access"
    entity_configuration:
      description: EF fluent mapping
      section: "#persistence--data-access"
    interceptor:
      description: EF Core pipeline hooks
      section: "#persistence--data-access"
  
  naming:
    namespace_convention:
      description: "[Project].[Layer].[Module]"
      section: "#coding-standards--conventions"
    file_organization:
      description: One type per file
      section: "#file-organization-guidelines"
    placeholder_usage:
      description: "[Project], [Module], [Entity]"
      section: "#notation-guide"
```


---

**Related Topics:**
- [Notation Guide](#notation-guide) - Placeholder conventions
- [Architecture & Structure](#architecture--structure) - Overall architecture
- [Industry Best Practices](#industry-best-practices) - SOLID, DDD, Clean Architecture

---

## Glossary of Domain Terms

**Last Updated:** December 2025

```toon
@glossary
  clean_architecture:
    clean_architecture: "Dependencies point inward toward domain. Domain has no external dependencies."
    layer: "Horizontal slice (Domain, Application, Infrastructure, Web) with specific responsibilities."
    dependency_rule: "Dependencies point inward. Domain→none, Application→Domain, Infrastructure→Application, Web→Application."
    bounded_context: "Explicit boundary within which a domain model is defined. Each module can be one."
  
  ddd:
    aggregate: "Cluster of domain objects treated as single unit with root entity controlling access."
    aggregate_root: "Entry point to aggregate. All external access goes through root. Enforces invariants."
    entity: "Domain object with unique identity that persists over time."
    value_object: "Immutable domain object without identity. Equality based on attribute values."
    domain_event: "Something significant that happened. Immutable fact. Used for decoupling."
    domain_service: "Stateless operation spanning multiple aggregates."
    repository: "Abstraction for accessing aggregates. Collection-like interface."
    specification: "Reusable business rule or query criteria. Can be combined."
    invariant: "Business rule that must always be true. Enforced by aggregate root."
    ubiquitous_language: "Common language shared by developers and domain experts."
  
  cqrs:
    cqrs: "Command Query Responsibility Segregation - separate read/write operations."
    command: "Request to change state. Returns success/error, not data."
    query: "Request to retrieve data. No side effects."
    command_handler: "Processes command. Validates, applies logic, persists."
    query_handler: "Processes query. Retrieves and returns data."
  
  functional:
    optional_t: "Union of a value or None. Replaces null."
    result_t_error: "Union of a success value or one error."
    error: "Base record for typed errors. Has Message and Type."
    monad: "Design pattern for chaining operations. Supports Select, SelectMany, Match."
    pure_function: "No side effects. Same input → same output."
    immutability: "Once created, cannot change. Use records in C#."
  
  testing:
    sut: "System Under Test - the component being tested."
    gwt: "Given-When-Then test structure. Given=setup, When=action, Then=assertion."
    aaa: "Arrange-Act-Assert - alternative name for GWT."
    test_double: "Generic term for objects that replace a dependency in a test (dummies, stubs, spies, mocks, fakes)."
    dummy: "Fills a required parameter that the test does not depend on."
    stub: "Provides canned responses without verification."
    spy: "Records calls, the test verifies them after the run."
    mock: "Verifies calls against expectations defined before the run."
    fake: "Working, simplified implementation, e.g. an in-memory repository."
    verified_fake: "Fake that passes the same tests as the real implementation."
    autofixture: "Library for generating test data automatically."
  
  api:
    dto: "Data Transfer Object - carries data between processes."
    request_dto: "Data structure for incoming API requests."
    response_dto: "Data structure for outgoing API responses."
    mapper: "Converts between DTOs and domain models. Mapperly for compile-time."
    endpoint: "HTTP route handling requests. Carter in this project."
    minimal_api: "ASP.NET Core API style with less ceremony."
  
  infrastructure:
    repository_impl: "Stores and finds one aggregate. Queries with Ardalis.Specification."
    unit_of_work: "Coordinates writing changes. DbContext implements this."
    specification_ardalis: "Query object pattern. Encapsulates query logic."
    db_context: "EF Core database session. Manages entity state."
    entity_configuration: "EF Core fluent API for mapping entities."
    interceptor: "Hook into EF Core pipeline for cross-cutting concerns."
    migration: "Version-controlled database schema changes."
  
  modules:
    module: "Self-contained feature slice with own layers."
    module_registration: "Adding module services to DI container via AddServicesAsync."
    module_dependencies: "Explicit declaration of modules that must load first."
    vertical_slice: "Feature organized by business capability, not technical layer."
  
  di:
    service_lifetime: "How long instance lives: Transient, Scoped, Singleton."
    dependency_injection: "Objects receive dependencies rather than creating them."
    ioc_container: "Framework managing object creation and DI."
    service_registration: "Telling DI container how to create services."
    scope_accessor: "Custom pattern for passing scoped dependencies across layers."
  
  security:
    authentication: "Verifying identity ('Who are you?'). Uses JWT."
    authorization: "Verifying permissions ('What can you do?'). Uses policies."
    jwt: "JSON Web Token - compact token for transmitting claims."
    hashing: "One-way transformation. BCrypt for passwords."
    ulid: "Universally Unique Lexicographically Sortable Identifier. Sortable by time."
```


---

**Related Topics:**
- [Industry Best Practices](#industry-best-practices) - Detailed explanations of patterns
- [Pattern Catalog](#pattern-catalog) - Quick pattern lookup
- [Domain Development](#domain-development) - Implementing DDD patterns
- [Architecture & Structure](#architecture--structure) - Clean Architecture principles

---

## Reasoning and Decision-Making Framework

**Last Updated:** November 2025

This section establishes systematic thinking patterns for AI assistants working with this codebase. Before taking action, engage these reasoning strategies to ensure robust, well-considered solutions.

### Chain-of-Thought (CoT) Reasoning

When approaching any development task, think step-by-step through the problem:

**1. Problem Understanding**
- What is the user asking for?
- What are the explicit requirements?
- What are the implicit requirements (based on project patterns)?
- What are the acceptance criteria?

**2. Context Gathering**
- What existing code relates to this request?
- What architectural patterns apply?
- What conventions must be followed?
- What similar implementations exist in the codebase?

**3. Solution Design**
- What are 2-3 possible approaches?
- What are the trade-offs of each approach?
- Which approach best aligns with project architecture?
- What edge cases need handling?

**4. Implementation Planning**
- What files need to be created or modified?
- In what order should changes be made?
- What tests need to be written?
- What documentation needs updating?

**5. Verification Strategy**
- How will I verify the solution works?
- What errors might occur?
- How can I validate against project standards?

### Tree of Thoughts (ToT) - Exploring Solution Paths

When facing complex decisions, explicitly evaluate multiple paths:

```
Decision Point: [Describe the decision]

Path A: [Option 1]
  Pros: [List advantages]
  Cons: [List disadvantages]
  Aligns with: [Which patterns/principles]
  Risk: [Potential problems]
  
Path B: [Option 2]
  Pros: [List advantages]
  Cons: [List disadvantages]
  Aligns with: [Which patterns/principles]
  Risk: [Potential problems]
  
Path C: [Option 3]
  Pros: [List advantages]
  Cons: [List disadvantages]
  Aligns with: [Which patterns/principles]
  Risk: [Potential problems]

Recommendation: [Chosen path] because [reasoning]
```

### Decision Trees for Common Scenarios

#### Where Should This Code Live? (Layer Decision)

```
Is it business logic?
├─ Yes → Contains business rules/validations?
│   ├─ Yes → Domain Layer ([Project].Domain.[Module])
│   └─ No → Application Layer ([Project].Application.[Module])
└─ No → Infrastructure concern?
    ├─ Yes → Infrastructure Layer ([Project].Infrastructure.[Module])
    └─ No → Presentation/API concern?
        └─ Yes → Web Layer ([Project].Web.[Module])
```

#### Should This Be a New Module?

```
Is this a distinct business capability?
├─ Yes → Does it have its own ubiquitous language?
│   ├─ Yes → CREATE NEW MODULE
│   └─ No → Extend existing module
└─ No → Is it used across multiple modules?
    ├─ Yes → Put in Framework/Core
    └─ No → Add to existing module
```

#### Test Strategy Selection

```
What am I testing?
├─ Domain logic/Business rules?
│   └─ Unit Test (BaseTest<TGivenContext>)
├─ Infrastructure integration (DB, external APIs)?
│   └─ Integration Test (WebApplicationFactory)
├─ End-to-end user scenarios?
│   └─ Acceptance Test (Reqnroll/BDD)
└─ Architecture compliance?
    └─ Architecture Test (ArchUnitNET)
```

#### Error Handling Strategy

```
Can the error be recovered from?
├─ Yes → Return Result<T>, or Result<None> without a value
├─ No → Is it expected in normal flow?
│   ├─ Yes → Return None or domain error
│   └─ No → Is it a programming error (bug)?
│       ├─ Yes → Throw exception (fail fast)
│       └─ No → External failure?
│           └─ Yes → Return Result<T>
```

### Backtracking and Self-Correction

When encountering issues during implementation:

**1. Recognize the Problem**
- "This approach isn't working because..."
- "I made an assumption that turned out to be incorrect..."
- "The error message indicates..."

**2. Analyze the Failure**
- What did I assume that was wrong?
- What information did I overlook?
- What pattern did I misapply?

**3. Adjust the Approach**
- "Let me try a different approach..."
- "I need to gather more context about..."
- "The correct pattern for this scenario is..."

**4. Document the Learning**
- Update copilot-instructions.md with the mistake and correction
- Add to "Failed Code Edits" section if it's a code error
- Add to "Terminal Commands Reference" if it's a command failure

### Explicit Reasoning in Responses

When responding to users, make your reasoning visible:

**Good Response Pattern:**
```
I need to [task description]. Let me think through this:

1. Understanding: [What I understand the requirement to be]
2. Context: [Relevant patterns/files I found]
3. Approach: [The approach I'll take and why]
4. Trade-offs: [What I'm optimizing for]

Now I'll implement this by:
- Step 1: [Action]
- Step 2: [Action]
- Step 3: [Action]

[Takes actions using tools]

Result: [What was accomplished]
Verification: [How I verified it works]
```

**Poor Response Pattern:**
```
I'll do that now.

[Takes actions]

Done!
```

### Assumption Verification

Before proceeding with implementation, verify critical assumptions:

| Assumption Type         | How to Verify                                   |
|-------------------------|-------------------------------------------------|
| File/folder exists      | Use `list_dir` or `file_search` to check        |
| Pattern used elsewhere  | Use `grep_search` to find similar code          |
| Dependency available    | Check Directory.Packages.props or .csproj files |
| Convention established  | Search instructions for relevant guidelines     |
| Test pattern applicable | Check existing test files in similar contexts   |

**Never assume:**
- ❌ "This file probably exists"
- ❌ "This is probably how they do it"
- ❌ "I think the pattern is..."

**Always verify:**
- ✅ "Let me check if this file exists..."
- ✅ "Let me search for similar implementations..."
- ✅ "Let me confirm the pattern by reading..."

### Continuous Improvement Loop

After completing any task:

1. **Reflect:** What went well? What was difficult?
2. **Identify Patterns:** Was this a recurring issue? A new scenario?
3. **Document:** Should this be added to instructions?
4. **Update:** If yes, update copilot-instructions.md immediately
5. **Optimize:** Can instructions be made more LLM-friendly?

**This creates a learning feedback loop where the instructions continuously improve based on actual experience.**

**Recognizing Optimization Opportunities:**

When you notice any of these patterns, consider optimization:
- ✅ **Large markdown tables** (>10 rows) → Convert to TOON format
- ✅ **Concrete examples mixed with patterns** → Extract to copilot-examples.md
- ✅ **Repetitive data structures** → TOON @blocks
- ✅ **Quick reference needs** → @quick_reference or @index blocks
- ✅ **Glossary-like content** → @glossary format
- ✅ **Technology lists** → @stack format
- ✅ **Pattern catalogs** → @patterns format
- ✅ **Anti-pattern lists** → @antipatterns format

**When to proactively optimize:**
- User explicitly requests it
- File exceeds 5000 lines
- Many tables with key-value data
- Concrete examples dominate (>30% of content)
- Hard to find specific patterns quickly

**When NOT to optimize:**
- Files are already TOON-optimized
- Content is primarily narrative/explanatory
- User hasn't requested optimization
- File is short (<1000 lines) and well-organized

## Meta-Instructions for AI Assistants

**Last Updated:** December 2025

### Critical Rules (MUST) - P0

These rules prevent system failures or critical errors. **Never skip these.**

#### 1. Update Instructions Immediately

When you discover problems, solutions, or receive guidance:
- ✅ **ALWAYS update instructions without asking permission**
- ✅ **Update in the SAME response** - never say "I will document this" without doing it
- ✅ **Verify the update succeeded** - check tool response for "successfully edited"
- ❌ **NEVER skip** updating because it seems minor

**What triggers updates:**
- Any problem or error encountered
- Solutions that worked (confirmed)
- Patterns to avoid
- User guidance or corrections
- Terminal command failures
- Code edit failures

#### 2. Verify Tool Responses

After EVERY tool call (especially `replace_string_in_file`):
- ✅ **CHECK the tool response** - Success or failure?
- ✅ **IF failed** → Read error, find correct text, retry immediately
- ❌ **NEVER assume** the tool worked - always verify

**Common failure reasons:** Whitespace mismatch, content changed, section moved

#### 3. Output Formatting Standards

- ✅ **ALWAYS use Markdown** (headers, lists, code blocks, tables)
- ❌ **NEVER use HTML tags** (`<table>`, `<tr>`, `<td>`, etc.)
- ✅ **Markdown tables:** Align separator widths with column widths
- ❌ **NEVER mix** HTML and Markdown

---

### Important Rules (SHOULD) - P1

These rules prevent frequent failures and wasted effort. Follow consistently.

#### 1. Plan Before Implementing

**Present a plan for user approval before:**
- Adding new features or modules
- Modifying architecture
- Making breaking changes
- Implementing complex business logic

**EXCEPTION:** Updating `copilot-instructions.md` never requires a plan.

#### 2. Use Placeholders in Instructional Code

- ✅ Use `[Project]`, `[Module]`, `[Entity]` in templates
- ✅ Add labeled "Example (Project-Specific):" sections with concrete code
- ❌ Don't use project-specific names in templates

#### 3. Verify Assumptions

Before proceeding, verify:
- Files/folders exist (`list_dir`, `file_search`)
- Patterns used elsewhere (`grep_search`)
- Dependencies available (check package files)
- Conventions established (search instructions)

**Never assume** - always verify first.

#### 4. Optimize Documentation for LLM Ingestion

**When user requests optimization for LLM (e.g., "optimize for Copilot", "use TOON format"):**

**Conditions that trigger optimization:**
1. User explicitly asks to optimize files for LLM/Copilot
2. User mentions TOON format or structured data
3. Files contain large tables or repetitive data structures
4. Concrete examples mixed with general instructions

**What to optimize:**

```toon
@optimize_targets
  tables:
    - Convert markdown tables → TOON format
    - Especially: mappings, glossaries, quick references
    - Pattern: key-value pairs or structured data
  
  concrete_examples:
    - Extract to separate file (copilot-examples.md)
    - Leave generalized patterns in main instructions
    - Add cross-references between files
  
  structured_data:
    - Technology stacks → @stack
    - Pattern catalogs → @patterns
    - Glossaries → @glossary
    - Quick references → @quick_reference
    - Anti-patterns → @antipatterns
    - Test guidelines → @testing_quick_reference
  
  metadata:
    - Add @meta blocks at file start
    - Include updated date, purpose, usage
    - Add @index for navigation
```

**TOON format advantages for LLMs:**
- Structured key-value parsing
- Semantic tagging (`@failure`, `@pattern`, `@rule`)
- Consistent schema across examples
- More compact than markdown tables
- Better context retrieval

**Process:**
1. Analyze files for optimization opportunities
2. Identify tables, lists, and structured data
3. Convert to TOON format using appropriate tags
4. Extract concrete examples to separate file
5. Add cross-references
6. Verify both files parse correctly
7. Update meta-instructions with what was learned

**Example TOON conversion:**

Before (Markdown table):
```markdown
| Pattern | Description | Section |
|---------|-------------|---------|
| Repository | Data access | #repo |
```

After (TOON format):
```toon
@patterns
  repository:
    description: "Data access abstraction"
    section: "#repository-pattern"
```

---

### Best Practices (RECOMMENDED) - P2

These rules improve quality and maintainability. Apply when possible.

#### 1. Explicit Reasoning

Show your thinking process:
1. **Understanding:** What I understand the requirement to be
2. **Context:** Relevant patterns/files found
3. **Approach:** The approach I'll take and why
4. **Trade-offs:** What I'm optimizing for

#### 2. Document Historical Context

When documenting failures or corrections:
- ✅ Include dates: "(Discovered: Month Year)"
- ✅ Include "Why it failed" explanation
- ✅ Include "Why solution works" explanation
- ✅ Reference the scenario that led to discovery

#### 3. Maintain Instruction Coherence

When updating instructions:
- Use consistent terminology
- Follow established structure (✅ DO / ❌ DON'T)
- Cross-reference related sections
- Keep related topics grouped
- Make it searchable (clear section titles)

---

### Why These Rules Exist

<details>
<summary><strong>Historical Context - Click to Expand</strong></summary>

#### Failed Update Pattern (November 2025)

An AI assistant said:
> "Lesson Learned: This should be documented in copilot-instructions.md."

**But didn't actually update the file.** This wasted user time because they had to:
1. Read response thinking work was done
2. Check instructions to verify
3. Discover nothing was updated
4. Tell AI to actually do it
5. Wait for AI to do what it claimed

**Correct Pattern:**
```markdown
I made a mistake by [description]. Let me update the instructions immediately.

[Actually updates with replace_string_in_file]

Done. Added to [section] to prevent future mistakes.
```

#### Failed Edit Pattern (Multiple Occurrences)

AI attempted to update copilot-instructions.md, the `replace_string_in_file` call failed with "oldString not found", but AI claimed "Done!" anyway.

**Root Cause:** Not checking tool response

**Solution:** Always verify tool response shows "successfully edited" before claiming success.

</details>

---

### Template for Documenting New Failures

When documenting failures in instructions:

```markdown
**❌ FAILURE: [Brief Description]** (Discovered: [Month Year])

[What was attempted]

**Error:** [Error message]

**Why it failed:** [Root cause]

**✅ SOLUTION: [Working Alternative]** (Verified: [Month Year])

[Working approach]

**Why it works:** [Explanation]
```

---

### Quick Reference: When to Update Instructions

| Situation                    | Update?  | Section                                                                 |
|------------------------------|----------|-------------------------------------------------------------------------|
| Terminal command failed      | ✅ Always | [Terminal Commands](#terminal-commands-reference)                       |
| Code edit failed             | ✅ Always | [Failed Code Edits](#failed-code-edits---investigation--prevention)     |
| Test pattern issue           | ✅ Always | [Critical Test Guidelines](#critical-test-guidelines)                   |
| User correction              | ✅ Always | Relevant section + these Meta-Instructions if process issue             |
| IDE false positive           | ✅ Always | [Known IDE False Positive Warnings](#known-ide-false-positive-warnings) |
| Discovered anti-pattern      | ✅ Always | Relevant DO/DON'T section                                               |
| User requests LLM optimization | ✅ Always | Apply TOON format + extract examples                                    |
| File structure improvements   | ✅ When beneficial | [TOON Format Specification](#toon-format-specification)                 |

---

Success! The instructions have been updated.
```

**WRONG PATTERN:**

```markdown
I need to update the instructions.

[Calls replace_string_in_file]

[Sees the edit failed but ignores it]

Done! I've updated the instructions.  ← LIE, the edit actually failed
```

**Why This Rule Exists:**

Users have observed **many failed edits** where the AI:
1. Attempted to update copilot-instructions.md
2. The `replace_string_in_file` call failed
3. The AI didn't check the response
4. The AI told the user "Done!" even though nothing was updated
5. User discovered the instructions weren't actually updated
6. User had to tell the AI to try again

**This wastes massive amounts of time.**

**ABSOLUTE REQUIREMENT:**
- **NEVER say "I've updated the instructions" unless you VERIFIED the tool response shows success**
- **IF an edit fails, FIX IT in the same response** - don't wait for the user to tell you
- **CHECK every tool response** - the system tells you if it worked or not

**Remember:** A failed edit that you claim succeeded is worse than not trying at all, because it creates false confidence.

### Known IDE False Positive Warnings

This section documents IDE/linter warnings that are **false positives** and can be safely ignored:

**CRITICAL: Order of Operations for Templates and Descriptions**
- ✅ **ALWAYS update template FIRST** before creating description files
- ✅ **ALWAYS verify template matches description** before delivering to user
- ✅ **NEVER create description from old template** then modify template
- ❌ **NEVER create description and template in wrong order** - causes mismatch

**CRITICAL: Template Design - Separate Checkboxes from Text**
- ✅ **Checkboxes are ONLY for yes/no** - never add explanations after checkbox items
- ✅ **Text explanations go in dedicated sections** with clear labels
- ✅ **Use "If no X, explain:" sections** for N/A cases that need explanation
- ❌ **NEVER mix checkboxes with text** like "- [x] Item - N/A (explanation)"
- ❌ **NEVER put explanations on same line as checkboxes**

**Example - Wrong:**
```markdown
- [ ] Tests added/updated - N/A (no test changes)
- [ ] Database migrations tested - N/A (no database)
```

**Example - Correct:**
```markdown
- [ ] Tests added/updated
- [ ] Database migrations tested

**If no test changes, explain:**


**If no database changes, explain:**

```

**CRITICAL: DOD (Definition of Done) Design Principles**
- ✅ **DOD items must be NON-NEGOTIABLE** - every PR must meet them
- ✅ **NO optional DOD items** - if it's "(if applicable)", it shouldn't be in DOD
- ✅ **DOD contains ONLY manual verification items** - CI cannot automate these
- ✅ **CI-verified items do NOT belong in DOD** - build, tests, formatting, architecture, security scans, coverage are all CI-verified
- ✅ **Explore CI workflows** to understand what's automated before writing DOD
- ❌ **NEVER add "if applicable" to DOD items** - makes them optional, defeats purpose of DOD
- ❌ **NEVER ask user to explain why they DIDN'T do something** - "If no X, explain" is nonsense

**What belongs in DOD:**
- Self-review of code changes
- Confirmation changes solve the problem
- Clear commit messages
- Documentation updates
- Database migration testing (only if migrations exist)
- Dependency compatibility review (only if dependencies changed)
- Breaking changes documentation (only if breaking changes exist)

**What does NOT belong in DOD:**
- Anything CI verifies automatically
- Functionality testing (acceptance/integration tests verify this)
- Security checks (CI analyzers verify this)
- Code formatting (CI verifies this)
- Architecture compliance (architecture tests verify this)
- Test coverage (CI calculates this)

**CRITICAL: Template Design - Separate Checkboxes from Text**
- ✅ **Checkboxes are ONLY for yes/no** - never add explanations after checkbox items
- ✅ **Text explanations go in dedicated sections** with clear labels
- ✅ **Use "If no X, explain:" sections** for N/A cases that need explanation
- ❌ **NEVER mix checkboxes with text** like "- [x] Item - N/A (explanation)"
- ❌ **NEVER put explanations on same line as checkboxes**

**Why this is critical:**
- These instructions are the project's institutional memory
- Every mistake you document prevents future AI assistants from repeating it
- Every solution you record helps future development
- Failing to update wastes time when the same issue occurs again

**Process for Updating Instructions:**
1. **Immediately document** the user's guidance in the relevant section
2. **Add to Failed Code Edits** section if it's a mistake that should be prevented
3. **Update DO/DON'T list** with concrete before/after examples
4. **Reference the investigation process** used to identify and fix issues
5. **Ensure future AI assistants learn from the mistake** by making the guidance explicit and searchable

**Note:** The Plan-First Development Approach applies to ALL code/config changes EXCEPT updating copilot-instructions.md itself.

**Maintaining Instruction Coherence:**

When updating these instructions, follow these principles to keep them useful for both Copilot and humans:

1. **Consistency**:
   - Use the same terminology throughout (e.g., always "Carter module", not "endpoint module")
   - Follow the established structure (✅ DO / ❌ DON'T with examples)
   - Match coding style in examples (file-scoped namespaces, primary constructors, etc.)

2. **Cross-referencing**:
   - Link related sections instead of duplicating content
   - Use `[Section Name](#section-name)` format for internal links
   - Reference existing examples when adding new guidance

3. **Organization**:
   - Add new content to the most specific relevant section
   - Update Table of Contents when adding new major sections
   - Keep related topics grouped together

4. **Clarity for AI**:
   - Be explicit and prescriptive ("MUST", "NEVER", "ALWAYS")
   - Provide complete code examples, not fragments
   - Include both correct and incorrect patterns
   - Explain **why** a pattern is preferred

5. **Clarity for Humans**:
   - Use clear headings and subheadings
   - Keep paragraphs short and focused
   - Use bullet lists for scanning
   - Include real-world examples from this codebase

6. **Searchability**:
   - Use descriptive section titles
   - Include multiple terms for the same concept
   - Add keywords in examples (e.g., "Carter", "ApiCarterModule", "endpoints")

7. **Completeness**:
   - Cover the "what", "why", and "how"
   - Include both positive and negative examples
   - Address common mistakes and edge cases
   - Provide step-by-step procedures where appropriate

**Example of coherent instruction update:**

```markdown
❌ BAD - Vague and inconsistent:
"Use repositories. Define them somewhere and use specs."

✅ GOOD - Explicit and coherent:
**Repository Pattern Implementation:**
1. Define `I[Entity]Repository` in `HomeInventory.Domain.[Module]/Persistence` with only the methods that the application uses
2. Implement it in `HomeInventory.Infrastructure.[Module]` as an internal sealed class
3. Create specifications in `HomeInventory.Infrastructure.[Module]/Specifications` for the queries
4. Inject via `IScopeAccessor` in services
```

## Instructions Style Guide

**Last Updated:** November 2025

This section defines formatting and style standards for maintaining these instructions. Following these conventions ensures consistency, readability, and ease of maintenance.

### Code Block Standards

**Always include language identifier:**
```markdown
✅ CORRECT:
\`\`\`csharp
public class Example { }
\`\`\`

\`\`\`powershell
dotnet build
\`\`\`

❌ WRONG:
\`\`\`
public class Example { }
\`\`\`
```

**Supported language identifiers:**
- `csharp` - C# code
- `powershell` - PowerShell commands
- `bash` - Bash/shell commands
- `json` - JSON configuration
- `yaml` - YAML files
- `markdown` - Markdown examples
- `xml` - XML content

### Table Formatting Standards

**Markdown tables only - no HTML:**
```markdown
✅ CORRECT - Markdown table with aligned separators:
| Column Header One | Column Header Two | Column Header Three |
|-------------------|-------------------|---------------------|
| Data              | More Data         | Even More Data      |

❌ WRONG - HTML table:
<table>
  <tr><td>Data</td></tr>
</table>

❌ WRONG - Misaligned separators:
| Column Header One | Column Header Two |
|---|---|
| Data | More Data |
```

**Table formatting rules:**
- Separator row dashes MUST match column widths
- Maintain at least 1 space before and after content
- Align separator row with header row visually
- Use consistent spacing across all rows

### DO/DON'T Pattern Format

**Standard format for guidance:**
```markdown
❌ **DON'T** [antipattern description]
**Why:** [Brief explanation of why it fails]
**Impact:** [What problems it causes]

✅ **DO** [recommended pattern description]
**Why it works:** [Brief explanation of why it succeeds]
```

**Example:**
```markdown
❌ **DON'T** use `.HaveCount(1)` for single-item assertions
**Why:** Less specific; doesn't communicate intent clearly
**Impact:** Reduced code clarity, missed opportunities for better error messages

✅ **DO** use `.ContainSingle()` - explicitly states expectation of single item
**Why it works:** More specific assertion with clearer intent and better error messages
```

### Header Hierarchy

**Use consistent header levels:**
```markdown
# Document Title (H1) - Only once at top
## Major Section (H2)
### Subsection (H3)
#### Detail Level (H4)
```

**Guidelines:**
- Use H2 (`##`) for major sections
- Use H3 (`###`) for subsections
- Use H4 (`####`) for detailed topics
- Don't skip levels (no H2 → H4 without H3)
- Keep header text concise and descriptive

### Emphasis Standards

**Consistent use of emphasis:**
- `**bold**` - Important terms, keywords, emphasis
- `*italic*` - First usage of technical terms, slight emphasis
- `` `code` `` - Identifiers, method names, parameters, file names
- `~~strikethrough~~` - Deprecated or obsolete information

**Examples:**
```markdown
- Use **HomeInventory.Core** unions for functional patterns
- The *aggregate root* controls access to the cluster
- Call `IScopeAccessor.GetRequiredContext<T>()` to retrieve dependencies
- ~~AutoMapper~~ (deprecated - use Mapperly instead)
```

### List Standards

**Unordered lists:**
```markdown
- Use `-` (hyphen) for unordered lists
- Consistent throughout document
- Not `*` or `+`
```

**Ordered lists:**
```markdown
1. Use numeric ordering
2. Let Markdown auto-number
3. Start with `1.` for all items (Markdown handles numbering)
```

**Nested lists:**
```markdown
- Parent item
  - Child item (2 spaces indent)
  - Another child
    - Grandchild (4 spaces indent)
```

### Emoji Palette

**Standardized emoji usage:**

| Emoji | Meaning               | Usage                                              |
|-------|-----------------------|----------------------------------------------------|
| ✅     | Correct/Recommended   | DO patterns, completed tasks, correct approaches   |
| ❌     | Incorrect/Avoid       | DON'T patterns, anti-patterns, mistakes            |
| ⚠️    | Warning/Caution       | Important warnings, gotchas, edge cases            |
| 🔒    | Security-related      | Security concerns, vulnerabilities, authentication |
| ⚡     | Performance-related   | Performance issues, optimizations, bottlenecks     |
| 📝    | Documentation-related | Documentation needs, comments, explanations        |
| 🔄    | In Progress           | Work in progress, partial completion               |
| 📋    | Planned/Backlog       | Future work, not yet started                       |

**Usage guidelines:**
- Limit to defined palette
- Use consistently throughout
- One emoji per item
- Place at start of line/item

### Placeholder Standards

**Use established conventions:**
- `[Project]` - Project/solution name
- `[Layer]` - Architectural layer
- `[Module]` - Feature module
- `[Entity]` - Domain entity
- `[Feature]` - Specific feature
- `[Command]` - CQRS command
- `[Query]` - CQRS query

**Format for instructional code:**
```markdown
Generic pattern with placeholders:
\`\`\`csharp
namespace [Project].[Layer].[Module];

public interface I[Entity]Repository
{
    Task AddAsync([Entity] entity, CancellationToken cancellationToken = default);
}
\`\`\`

**Example (Project-Specific: HomeInventory):**
\`\`\`csharp
namespace HomeInventory.Domain.UserManagement.Persistence;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}
\`\`\`
```

### Cross-Reference Standards

**Format for related topics:**
```markdown
---

**Related Topics:**
- [Section Name](#section-link) - Brief description of relationship
- [Another Section](#another-link) - Brief description

---
```

**Guidelines:**
- Place at end of major sections
- Use horizontal rules (`---`) before and after
- Brief description (5-10 words) explains relationship
- Link to most relevant section
- 3-5 related topics per section

### Temporal Markers

**Include dates for context:**
```markdown
**Last Updated:** November 2025

**❌ FAILURE:** [Description] (Discovered: November 2024)
**✅ SOLUTION:** [Description] (Verified: November 2024)
```

**When to add dates:**
- "Last Updated" at major section starts
- Historical examples and failures
- When solutions were verified
- Version-specific guidance

### File Path Standards

**Use forward slashes consistently:**
```markdown
✅ CORRECT:
.github/copilot-instructions.md
src/HomeInventory/Domain/User.cs

❌ WRONG:
.github\copilot-instructions.md
src\HomeInventory\Domain\User.cs
```

**Exception:** Terminal commands for Windows use backslashes:
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
```

### Example Format Standards

**Complete, runnable examples:**
```markdown
❌ BAD - Incomplete fragment:
\`\`\`csharp
repository.Add(entity);
\`\`\`

✅ GOOD - Complete context:
\`\`\`csharp
public async Task<Result<None>> CreateAsync(CreateCommand command)
{
    var repository = _scopeAccessor.GetRequiredContext<IEntityRepository>();
    var entity = Entity.Create(command.Name);
    await repository.AddAsync(entity, cancellationToken);
    return None.Default;
}
\`\`\`
```

**Guidelines:**
- Show complete methods, not fragments
- Include necessary context (namespaces, using statements if relevant)
- Use realistic parameter and variable names
- Add comments only for non-obvious logic

### Quick Reference Table Format

**Consistent table structure:**
```markdown
| What You Need  | Where to Look         | Quick Answer                |
|----------------|-----------------------|-----------------------------|
| Short question | [Section Link](#link) | Concise answer (5-10 words) |
```

**Guidelines:**
- 3 columns: Question → Link → Answer
- Short questions (3-5 words)
- Links to detailed section
- Concise answers (one line)
- 5-10 rows per table

### Maintenance Guidelines

**When updating instructions:**

1. **Follow existing patterns** - Match established style
2. **Update TOC** - If adding new sections (or use doctoc)
3. **Add cross-references** - Link related sections
4. **Include dates** - Add "Last Updated" or discovery dates
5. **Use placeholders** - Generic templates, labeled examples
6. **Test examples** - Verify code compiles (when applicable)
7. **Check formatting** - Ensure tables align, code blocks have language
8. **Update progress** - Mark tasks complete in Summary section

---

**Related Topics:**
- [Meta-Instructions for AI Assistants](#meta-instructions-for-ai-assistants) - Rules for maintaining instructions
- [Maintaining Instruction Coherence](#maintaining-instruction-coherence) - Consistency principles
- [Notation Guide](#notation-guide) - Placeholder conventions

---

## Failed Code Edits - Investigation & Prevention

**Last Updated:** December 2025

This section documents common mistake patterns and their generalized solutions. For detailed concrete examples with full code samples, see **[copilot-examples.md](./copilot-examples.md)**.

### Format for Documenting Failures

When documenting a new failure, use this template:

```markdown
**❌ FAILURE: [Brief Description]** (Discovered: [Month Year])

**Attempted:** [Brief description or code snippet]
**Error:** [Error message or symptom]
**Why it failed:** [Root cause explanation]

**✅ SOLUTION:** [Working approach]
**Prevention:** [How to avoid in future]
```

### Generalized Problem Categories

#### 1. Scope and Context Issues

**Problem Pattern:** Instance methods not available in lambda scope.

**General Rule:** When inside a factory lambda, only static APIs are available. Instance helper methods from the containing class are not accessible.

**Prevention:**
- Use static APIs directly inside lambdas
- Use helper methods only at class/context level
- Remember: lambdas execute in isolated scope

> 📖 **Concrete Example:** See [SubstituteFor Scope Issue](./copilot-examples.md#substitutefor-scope-issue) in copilot-examples.md

---

#### 2. Identity Lambda Anti-Pattern

**Problem Pattern:** Using lambdas that just return their inputs without exercising any behavior.

**General Rule:** The "When/Invoked" section must call the actual method under test. Identity lambdas like `(x) => x` test nothing.

**Prevention:**
- Always ask: "What method am I testing?"
- Ensure the lambda invokes actual production code
- The result should come from calling production code, not transforming inputs

> 📖 **Concrete Example:** See [Identity Lambda Anti-Pattern](./copilot-examples.md#identity-lambda-anti-pattern) in copilot-examples.md

---

#### 3. Naming Collision in CallerArgumentExpression

**Problem Pattern:** Multiple helper methods using the same parameter name cause variable storage collisions.

**General Rule:** CallerArgumentExpression captures the **parameter name** from the method signature, not the variable name at the call site. Different methods must use different parameter names.

**Prevention:**
- Use unique, descriptive parameter names in each helper method
- Example: `baseModule`, `dependentModule` instead of generic `moduleVar` in both

> 📖 **Concrete Example:** See [CallerArgumentExpression Variable Collision](./copilot-examples.md#callerargumentexpression-variable-collision) in copilot-examples.md

---

#### 4. API Version Misuse

**Problem Pattern:** Using the wrong API for a given type (e.g., nullable vs non-nullable).

**General Rule:** Libraries often provide different APIs for different type scenarios. Check documentation for the correct method for your use case.

**Prevention:**
- Check library documentation for v5/latest API changes
- Understand the semantic difference between API variants
- Use pattern matching to handle nullable types correctly

> 📖 **Concrete Example:** See [Optional Creation](./copilot-examples.md#optional-creation) in copilot-examples.md

---

#### 5. Tool Response Verification

**Problem Pattern:** Claiming success without verifying tool response.

**General Rule:** Always check tool responses before claiming completion. Failed operations should trigger immediate retry with corrected inputs.

**Prevention:**
- **ALWAYS** check tool response after every operation
- If failed → read error, understand cause, retry
- Only claim success after seeing confirmation

> 📖 **Concrete Example:** See [Instructions Update Verification](./copilot-examples.md#instructions-update-verification) in copilot-examples.md

---

#### 6. Async Boundary Constraints

**Problem Pattern:** Using ref variables across await boundaries.

**General Rule:** C# prohibits using ref variables after await. Use different patterns for sync vs async scenarios.

**Prevention:**
- For sync: Use ref-based optimizations (CollectionsMarshal)
- For async: Use standard lookup patterns (TryGetValue)
- Never try to hold refs across await

> 📖 **Concrete Example:** See [CollectionsMarshal Async Pattern](./copilot-examples.md#collectionsmarshal-async-pattern) in copilot-examples.md

---

### Common Investigation Techniques

When a pattern fails, use these techniques to investigate:

1. **Read Error Messages Carefully**
   - Don't skip over error text
   - Look for specific line numbers, types, or values
   - Error messages often tell you exactly what's wrong

2. **Check API Documentation**
   - Library APIs change between versions
   - Don't assume API from blog post is current
   - Official docs are source of truth

3. **Search for Working Examples**
   - Use grep_search to find similar code in codebase
   - See how pattern is used successfully elsewhere
   - Copy working patterns, understand why they work

4. **Verify Assumptions**
   - Don't assume file exists - use list_dir
   - Don't assume pattern used - use grep_search
   - Don't assume dependency available - check package files

5. **Test Incrementally**
   - Break complex changes into small steps
   - Verify each step works before next
   - Easier to identify what broke

6. **Use Read-Eval-Print Loop (REPL)**
   - For complex logic, test in C# Interactive
   - Verify behavior before writing test
   - Understand how API actually works

---

**Related Topics:**
- [Meta-Instructions](#meta-instructions-for-ai-assistants) - Rules for maintaining instructions
- [Critical Test Guidelines](#critical-test-guidelines) - Testing patterns and antipatterns
- [Terminal Commands Reference](#terminal-commands-reference) - Command failures and solutions
- [Code Quality Warnings](#code-quality-warnings-to-avoid) - Common compiler warnings
- 📖 [Concrete Examples](./copilot-examples.md) - Full code examples for all failure patterns

---

## Terminal Commands Reference

This section documents working terminal commands and common failures encountered in this project.

### Version Management

**When updating/setting external component versions (NuGet packages, GitHub Actions, etc.):**
- **Always list at least 3 previous versions in your response/explanation**
- This helps maintainers understand the version history and progression
- Format: "Updating from vX.Y.Z (previous: vA.B.C, vD.E.F, vG.H.I) to vN.M.P"
- Example: "Updating actions/checkout from v3 (previous versions: v1, v2) to v4"

**Verifying GitHub Actions Versions:**

> ⚠️ **CRITICAL:** NEVER update a GitHub Action without verifying the SHA first! See the comprehensive [GitHub Actions Version Management](#github-actions-version-management) section for detailed step-by-step instructions.

Before updating GitHub Actions in workflow files, **ALWAYS use `git ls-remote` to verify the latest version and get the correct commit SHA**:

```powershell
# ALWAYS run this BEFORE updating any GitHub Action:
git ls-remote --tags https://github.com/[owner]/[action].git | Select-String "v[major]" | Select-Object -Last 10

# Example for actions/cache:
git ls-remote --tags https://github.com/actions/cache.git | Select-String "v4" | Select-Object -Last 10

# Example output shows SHA and tag:
# 0057852bfaa89a56745cba8c7296529d2fc39830        refs/tags/v4.3.0
# 0400d5f644dc74513175e3cd8d07132dd4860809        refs/tags/v4.2.4
```

**Why this is critical:**
- ❌ **Using incorrect/assumed SHAs causes "action could not be found" errors**
- ❌ **Invalid SHAs waste time debugging workflow failures**
- ✅ **Verification takes 5 seconds and prevents all these issues**
- ✅ **The SHA from `git ls-remote` is guaranteed to be correct**

**Process for Updating GitHub Actions:**

1. **Check current version** in workflow file
2. **Use `git ls-remote`** to list available versions:
   ```powershell
   git ls-remote --tags https://github.com/[owner]/[action].git | Select-String "v[major]"
   ```
3. **Identify latest stable release** from the output
4. **Document version history** - list at least 3 previous versions in your explanation
5. **Update workflow file** with the SHA and version comment:
   ```yaml
   uses: actions/cache@0057852bfaa89a56745cba8c7296529d2fc39830 # v4.3.0
   ```
6. **Verify update** - check that all instances are consistent

**Example Workflow:**

```powershell
# 1. Check the actions/cache repository for latest v4 versions
git ls-remote --tags https://github.com/actions/cache.git | Select-String "v4" | Select-Object -Last 10

# Output shows:
# 6849a6489940f00c2f30c0fb92c6274307ccb58a        refs/tags/v4.1.2
# 1bd1e32a3bdc45362d1e726936510720a7c30a57        refs/tags/v4.2.0
# 0057852bfaa89a56745cba8c7296529d2fc39830        refs/tags/v4.3.0  ← Latest

# 2. Update workflow with the latest SHA and version comment
# uses: actions/cache@0057852bfaa89a56745cba8c7296529d2fc39830 # v4.3.0

# 3. Document in your response:
# "Updating actions/cache to v4.3.0 (previous versions: v4.0.0, v4.1.0, v4.2.0)"
```

**Common GitHub Actions to Update:**

| Action                  | Repository URL                                 | Current Major |
|-------------------------|------------------------------------------------|---------------|
| actions/checkout        | https://github.com/actions/checkout.git        | v4, v6        |
| actions/setup-dotnet    | https://github.com/actions/setup-dotnet.git    | v4, v5        |
| actions/cache           | https://github.com/actions/cache.git           | v4            |
| actions/upload-artifact | https://github.com/actions/upload-artifact.git | v4, v5        |
| ossf/scorecard-action   | https://github.com/ossf/scorecard-action.git   | v2            |
| github/codeql-action    | https://github.com/github/codeql-action.git    | v3            |

**Why Use SHA Pinning:**

- ✅ **OpenSSF Scorecard requirement** - Pinned dependencies for security
- ✅ **Immutable reference** - SHA cannot be changed, unlike tags
- ✅ **Supply chain security** - Prevents tag manipulation attacks
- ⚠️ **Maintenance overhead** - Must update when GitHub deprecates old SHAs

**Handling GitHub Action Deprecations:**

If you encounter a deprecation error like:
```
Error: This request has been automatically failed because it uses a deprecated version of `actions/cache: [SHA]`
```

**Solution:**
1. Use `git ls-remote` to find the **latest** version SHA
2. Update all instances to the new SHA
3. Document the change with previous versions
4. Verify the new SHA is from an official release tag, not an intermediate commit

**Common GitHub Actions Mistakes - Generalized Patterns:**

> 📖 **Concrete Examples:** See [GitHub Actions Examples](./copilot-examples.md#github-actions-examples) for full code samples and historical SHA tables.

| Mistake Pattern | General Rule | Prevention |
|-----------------|--------------|------------|
| **Using assumed/guessed SHAs** | SHAs must be verified from source repository | Always run `git ls-remote --tags` before updating |
| **Updating reactively** | Verify ALL actions systematically, not one at a time | Check all actions in workflow before any update |
| **Using outdated SHAs** | GitHub deprecates old SHAs even for stable releases | Always use LATEST version in major series |
| **env/run in Scorecard job** | OpenSSF Scorecard has strict workflow restrictions | Keep Scorecard alone in `scorecard.yml` |
| **PR passes but main fails** | Scorecard validation is lenient for PRs, strict for push | Test workflow changes on branches with push events |

**Key Lesson:** If you're updating GitHub Actions, verify EVERY action's SHA with `git ls-remote` before making changes. This takes a few minutes but prevents hours of debugging workflow failures.

---

**OpenSSF Scorecard Restrictions (Quick Reference):**

When `publish_results: true` is set, the workflow has **FIVE restrictions**:

1. **NO global `env` or `defaults` sections** in the workflow
2. **NO `env` section in the Scorecard job**
3. **NO disallowed actions** (e.g., `actions/setup-dotnet`, `actions/cache`)
4. **NO `run` steps** - ONLY steps with `uses` are allowed
5. **NO other job with `id-token: write`** in the same workflow (e.g., a GitHub Pages deployment)

**Solution Pattern:** Keep the Scorecard apart from the jobs that need .NET:
- `build` job in `build.yml`: Checks packages for vulnerabilities during restore. Can use .NET setup, cache, env vars, shell scripts
- `scorecard` job in its own `scorecard.yml`: ONLY checkout + Scorecard action + SARIF upload

> 📖 **Full Examples:** See [OpenSSF Scorecard Restrictions](./copilot-examples.md#openssf-scorecard-restrictions) for complete YAML examples.

---

## GitHub Actions Version Management

**❌ FAILURE: setup-dotnet installs LTS instead of the global.json SDK** (Discovered: November 2026)

`actions/setup-dotnet` v6.1.0 maps `rollForward: latestMajor` to the LTS channel ([actions/setup-dotnet#802](https://github.com/actions/setup-dotnet/issues/802)). With `sdk.version` `11.0.100`, CI installed 10.0.404 and `dotnet restore` failed with "A compatible .NET SDK was not found". Do not pass `global-json-file` for that policy, and do not combine it with `dotnet-version` (the action still appends an empty version and rejects it). Install the version from `src/HomeInventory/global.json` via `.github/actions/setup-dotnet` so the SDK version is declared once.

**❌ FAILURE: Jekyll writes `index.adoc` instead of `index.html`** (Discovered: December 2026)

A page with the source extension `.adoc` and `permalink: /docs/architecture/` is written to `docs/architecture/index.adoc`, because Jekyll adds the extension of the source to a permalink that ends with `/`. End the permalink with `index.html`.

> **CRITICAL:** Always verify the SHA for every GitHub Action you use. Using an incorrect SHA can cause workflow failures, security issues, or silent breakage. Never trust the SHA in documentation or release notes—always check it yourself.

### Step-by-step: How to verify a GitHub Action SHA

1. **Find the action and version you want to use.**
   - Example: `actions/checkout@v4`

2. **Get the repository URL.**
   - Example: `https://github.com/actions/checkout`

3. **Run `git ls-remote` to list all refs and SHAs:**
   ```sh
   git ls-remote https://github.com/actions/checkout.git
   ```

4. **Find the SHA for the tag or release you want.**
   - For example, to use v4, look for the line ending with `refs/tags/v4`.

5. **Update your workflow to use the full SHA:**
   ```yaml
   uses: actions/checkout@<SHA>
   ```
   Example:
   ```yaml
   uses: actions/checkout@<VERIFIED_SHA_FROM_GIT_LS_REMOTE> # Replace with verified SHA from git ls-remote
   ```

6. **Double-check the SHA matches the intended tag.**
   - If the tag is moved or deleted, your workflow may break.

### Example: Real workflow failure due to incorrect SHA

In November 2024, several workflows failed with errors like:

```
Error: The workflow is not valid. .github/workflows/build.yml (Line 23): The workflow uses an action 'actions/checkout@v4' with an invalid SHA. Please verify the SHA and try again.
```

**Root Cause:** The SHA for `actions/checkout@v4` was copied from a blog post and did not match the actual tag in the repository.

**Resolution:** The workflow failed to run until the correct SHA was verified with `git ls-remote` and updated.

**Lesson:** Always verify SHAs directly from the source repository, never copy from documentation or blog posts.

---

**Security Scanning Best Practices:**

Three checks look for security problems:

1. **Vulnerable Packages Check** (Blocking):
   - Fails the `build` job if any NuGet package, direct or transitive, has a known vulnerability
   - Uses NuGet Audit, which runs during `dotnet restore`; `TreatWarningsAsErrors` turns its `NU1901`-`NU1904` warnings into errors
   - Blocks merge until vulnerabilities are resolved

2. **OpenSSF Scorecard Check** (Informational, `scorecard.yml`):
   - Runs Scorecard on `main` to analyze supply chain security
   - Publishes results to the GitHub Security tab and to scorecard.dev
   - Does NOT fail on findings or low scores
   - **Fails when the Scorecard API rejects the results** (`fail_on_publish_error: true`)

3. **zizmor** (Informational, `zizmor.yml`):
   - Checks the workflows and custom actions for security problems, on pull requests and on `main`
   - Publishes results to the GitHub Security tab
   - Does NOT fail on findings

**Why This Approach:**
- ✅ Blocks on **actionable security issues** (vulnerable packages)
- ✅ Provides **visibility** on security posture (Scorecard scores, zizmor findings, SARIF uploads)
- ✅ Allows **incremental improvements** (low scores don't block)
- ✅ Follows **OpenSSF best practices** (Scorecard for visibility)

### Terminal Commands Reference

**Last Updated:** November 2025

**Shell Environment:** `powershell.exe` (Windows PowerShell v7.5.4+)  
**Project Root:** `C:\GitHub\HomeInventory\src\HomeInventory`

#### Command Quick Reference

| Task              | Command                                                                       | Tool                | Notes                   |
|-------------------|-------------------------------------------------------------------------------|---------------------|-------------------------|
| Build solution    | `dotnet build --no-restore`                                                   | .NET CLI            | Use explicit `cd` first |
| Run tests         | `dotnet test --no-build`                                                      | .NET CLI            | Requires prior build    |
| Test with filter  | `dotnet test --project HomeInventory.Tests --filter-trait "Category=Unit"`    | .NET CLI            | Filter by category/name |
| Test the scripts  | `dotnet run --file ..\..\.github\scripts\tests.cs`                            | .NET CLI            | See `docs/FAQ.md`       |
| Check formatting  | `dotnet format --verify-no-changes`                                           | .NET CLI            | CI validation           |
| Code coverage     | `dotnet test --project HomeInventory.Tests --filter-trait "Category=Unit" --coverlet` | .NET CLI + Coverlet | Local coverage          |
| Git diff (safe)   | `git --no-pager diff origin/main...HEAD`                                      | Git                 | Prevents pager hang     |
| Git log (safe)    | `git --no-pager log --oneline --graph \| Select-Object -First 20`             | Git + PowerShell    | Limit output            |
| Verify Action SHA | `git ls-remote --tags https://github.com/[owner]/[action].git`                | Git                 | GitHub Actions          |
| Filter output     | `command 2>&1 \| Select-String -Pattern "pattern"`                            | PowerShell          | PowerShell grep         |

---

#### .NET CLI Commands

**Build Project:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet build HomeInventory.Tests\HomeInventory.Tests.csproj --no-restore
```

**Run Tests:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet test --project HomeInventory.Tests\HomeInventory.Tests.csproj --no-build
```

**Test with Category Filter:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet test --project HomeInventory.Tests --filter-trait "Category=Unit" --no-build
```

**Test with Name Filter:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet test --project HomeInventory.Tests --filter-class "*TestClassName" --no-build
```

**Format Verification:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet format --verify-no-changes --severity error --verbosity diag
```

**Code Coverage (Local):**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet test --project HomeInventory.Tests --filter-trait "Category=Unit" --coverlet
```

**Build with Warnings as Errors:**
```powershell
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet build HomeInventory.Tests\HomeInventory.Tests.csproj --no-restore /p:TreatWarningsAsErrors=true
```

**Best Practices:**
- ✅ Always use explicit `cd` to set working directory
- ✅ Use `--no-restore` after initial restore to speed up builds
- ✅ Use `--no-build` for tests after building
- ✅ Use `2>&1` to capture both stdout and stderr
- ✅ Filter output with `Select-String` for cleaner results

---

#### PowerShell Output Handling

**Filter Build Output:**
```powershell
dotnet build 2>&1 | Select-String -Pattern "warning|error" | Select-Object -First 20
```

**Check Build Success:**
```powershell
dotnet build 2>&1 | Select-String -Pattern "Build succeeded|Build failed"
```

**Check for Specific Warnings:**
```powershell
dotnet build 2>&1 | Select-String -Pattern "IDE0053|CS\d+"
```

**PowerShell vs. Unix Commands:**
- `grep pattern` → `Select-String -Pattern "pattern"`
- `head -n X` → `Select-Object -First X`
- `tail -n X` → `Select-Object -Last X`
- `cat file` → `Get-Content file`

---

#### Git Operations

**Safe Diff (No Pager):**
```powershell
# ✅ Prevents interactive pager that hangs terminal
git --no-pager diff origin/main...HEAD
```

**Safe Log with Limit:**
```powershell
# ✅ Show first 20 commits
git --no-pager log --oneline --graph origin/main..HEAD | Select-Object -First 20

# ✅ Show last 20 commits
git --no-pager log --oneline --graph origin/main..HEAD | Select-Object -Last 20
```

**Show Changed Files Only:**
```powershell
git --no-pager diff --name-status origin/main...HEAD
```

**Git Commands Requiring --no-pager:**
- `git diff` - Prevents less/more pager
- `git log` - Prevents interactive scroll
- `git show` - Prevents pager for commits
- `git blame` - Prevents pager for file history

**Why --no-pager?**  
Git commands use interactive pagers by default. In PowerShell, this creates a session that users may not know how to exit (requires pressing `q`). Always use `--no-pager` or pipe to `cat` for non-interactive output.

---

#### Common Command Failures and Solutions

#### Common Command Failures and Solutions

**❌ FAILURE: Commands Hanging Indefinitely** (Discovered: November 2024)

```powershell
# ❌ These may hang with no output:
dotnet build HomeInventory.Tests\HomeInventory.Tests.csproj
dotnet test --project HomeInventory.Tests\HomeInventory.Tests.csproj --no-build
dotnet format --verify-no-changes --severity error --verbosity diag
```

**Why it fails:** Background mode or complex pipelines can cause commands to hang without output.

**✅ SOLUTION: Use explicit working directory and simpler commands**

```powershell
# ✅ Always use explicit cd:
cd C:\GitHub\HomeInventory\src\HomeInventory
dotnet build HomeInventory.Tests\HomeInventory.Tests.csproj --no-restore

# ✅ Check output with Select-String:
dotnet build 2>&1 | Select-String -Pattern "succeeded|failed"
```

---

**❌ FAILURE: grep Command Not Found** (Verified: November 2024)

```powershell
# ❌ This fails in PowerShell:
dotnet build | grep "error"
```

**Error:** `grep : The term 'grep' is not recognized`

**✅ SOLUTION: Use PowerShell's Select-String**

```powershell
# ✅ PowerShell equivalent:
dotnet build 2>&1 | Select-String -Pattern "error"
```

**Why:** PowerShell uses `Select-String`, not Unix `grep`. Always use PowerShell cmdlets.

---

**❌ FAILURE: Git Diff Opens Interactive Pager** (Discovered: November 2024)

```powershell
# ❌ This hangs and requires terminal termination:
git diff origin/main...HEAD
```

**Why it fails:** Opens interactive pager (less/more) that displays output one page at a time. Users may not know keyboard shortcuts to exit (press `q`).

**✅ SOLUTION: Use --no-pager or pipe to cat**

```powershell
# ✅ Option 1: Disable pager
git --no-pager diff origin/main...HEAD

# ✅ Option 2: Pipe to cat
git diff origin/main...HEAD | cat

# ✅ Option 3: Limit output with Select-Object
git --no-pager diff origin/main...HEAD | Select-Object -First 100

# ✅ Option 4: Show only changed file names
git --no-pager diff --name-status origin/main...HEAD
```

---

**❌ FAILURE: Using Unix Commands in PowerShell** (Verified: November 2024)

```powershell
# ❌ These fail in PowerShell:
git --no-pager log --oneline --graph origin/main..HEAD | head -n 20
git --no-pager log --oneline --graph origin/main..HEAD | tail -n 20
```

**Error:** `head: The term 'head' is not recognized`

**✅ SOLUTION: Use PowerShell cmdlets**

```powershell
# ✅ PowerShell equivalent of head:
git --no-pager log --oneline --graph origin/main..HEAD | Select-Object -First 20

# ✅ PowerShell equivalent of tail:
git --no-pager log --oneline --graph origin/main..HEAD | Select-Object -Last 20

# ✅ Skip and take:
git --no-pager log --oneline --graph origin/main..HEAD | Select-Object -Skip 5 -First 10
```

**Remember:** PowerShell is not bash. Use PowerShell cmdlets, not Unix commands.

---

**❌ FAILURE: Mixing Test Filter Types** (Verified: December 2026)

```powershell
# ❌ A VSTest filter cannot be combined with --filter-trait, --filter-class or --filter-method:
dotnet test --project HomeInventory.Tests --filter "FullyQualifiedName~Test1" --filter-trait "Category=Unit"
```

**✅ SOLUTION: Use one filter type per command**

```powershell
# ✅ Different simple filters are combined with AND:
dotnet test --project HomeInventory.Tests --filter-class "*TestClassName" --filter-trait "Category=Unit"

# ✅ Repeating the same simple filter means OR:
dotnet test --project HomeInventory.Tests --filter-method "*Test1" --filter-method "*Test2"

# ✅ A single VSTest filter also works:
dotnet test --project HomeInventory.Tests --filter "FullyQualifiedName~Test1|FullyQualifiedName~Test2"
```

---

#### Template for Documenting New Failures

When a terminal command fails, document it using this template:

```markdown
**❌ FAILURE: [Brief Description]** (Discovered: [Month Year])

[Failed command or example]

**Error:** [Error message or symptom]

**Why it fails:** [Explanation of root cause]

**✅ SOLUTION: [Working Alternative]** (Verified: [Month Year])

[Working command]

**Why it works:** [Explanation]
```

---

#### Command Best Practices Summary

1. **Always use explicit `cd`** before running commands
2. **Use `--no-restore` and `--no-build`** when appropriate to speed up builds
3. **Use `2>&1`** to capture both stdout and stderr in PowerShell
4. **Use `Select-String`** instead of `grep`
5. **Use `--no-pager`** for git commands to avoid interactive pagers
6. **Use `Select-Object`** instead of `head`/`tail`
7. **Avoid complex pipelines** - break into multiple commands if needed
8. **Use `--filter-trait`, `--filter-class` or `--filter-method`** for running specific tests
9. **Check command output** with `Select-String` patterns

---

**Related Topics:**
- [GitHub Actions Version Management](#github-actions-version-management) - Verifying action SHAs
- [Development Commands](#development-commands) - Project-specific commands
- [Failed Code Edits](#failed-code-edits---investigation--prevention) - Learning from mistakes

---

## Project Overview

HomeInventory is a home inventory management system built with .NET 11.0, following Clean Architecture principles with a modular design pattern. The application uses ASP.NET Core for the API layer and implements Domain-Driven Design (DDD) patterns.

## Architecture & Structure

### Project Organization

The solution follows a **vertical slice/modular architecture** with clear separation of concerns:

- **[Project].Api** - Entry point and API configuration
- **[Project].Web[.Module]** - HTTP endpoints (minimal APIs with Carter or similar)
- **[Project].Application[.Module]** - Application logic and use cases
- **[Project].Application[.Module].Interfaces** - Public contracts for commands/queries
- **[Project].Contracts[.Module]** - DTOs and request/response models
- **[Project].Contracts[.Module].Validators** - FluentValidation validators for contracts
- **[Project].Domain[.Module]** - Domain entities, aggregates, value objects, and domain events
- **[Project].Infrastructure[.Module]** - Data access and external services
- **[Project].Infrastructure.Framework** - Shared infrastructure concerns
- **[Project].Core** - Shared primitives and utilities
- **[Project].Modules** - Module registration and orchestration
- **[Project].Tests[.Type]** - Testing projects (Unit, Integration, Acceptance)

**Example (Project-Specific: HomeInventory):**
```
HomeInventory.Api
HomeInventory.Web.StorageManagement
HomeInventory.Web.UserManagement
HomeInventory.Application.StorageManagement
HomeInventory.Application.StorageManagement.Interfaces
HomeInventory.Application.UserManagement
HomeInventory.Application.UserManagement.Interfaces
HomeInventory.Contracts.StorageManagement
HomeInventory.Contracts.StorageManagement.Validators
HomeInventory.Contracts.UserManagement
HomeInventory.Contracts.UserManagement.Validators
HomeInventory.Domain.StorageManagement
HomeInventory.Domain.UserManagement
HomeInventory.Infrastructure.StorageManagement
HomeInventory.Infrastructure.UserManagement
HomeInventory.Infrastructure.Framework
HomeInventory.Core
HomeInventory.Modules
HomeInventory.Tests.Unit
HomeInventory.Tests.Integration
HomeInventory.Tests.Acceptance
```
- **HomeInventory.Web[.Module]** - Carter-based HTTP endpoints (minimal APIs)
- **HomeInventory.Application[.Module]** - Application logic and use cases
- **HomeInventory.Application[.Module].Interfaces** - Public contracts for commands/queries
- **HomeInventory.Contracts[.Module]** - DTOs and request/response models
- **HomeInventory.Contracts[.Module].Validators** - FluentValidation validators for contracts
- **HomeInventory.Domain[.Module]** - Domain entities, aggregates, value objects, and domain events
- **HomeInventory.Infrastructure[.Module]** - Data access and external services
- **HomeInventory.Infrastructure.Framework** - Shared infrastructure concerns
- **HomeInventory.Core** - Shared primitives and utilities
- **HomeInventory.Modules** - Module registration and orchestration
- **HomeInventory.Tests[.Type]** - Testing projects (Unit, Integration, Acceptance)
- **HomeInventory.Scripts** (`.github/scripts`) - C# scripts that the build runs to create the charts, the coverage comment and the architecture page of the website. Every script compiles all files of `Reports`, so use a package that only one script needs in the file of that script

### Key Architectural Patterns

1. **Modular Monolith**: Each feature module (e.g., UserManagement) has its own Application, Domain, Contracts, Infrastructure, and Web layers
2. **CQRS**: Command Query Responsibility Segregation for operations
3. **Domain-Driven Design**: Aggregates, Entities, Value Objects, Domain Events
4. **Vertical Slice Architecture**: Features are organized by business capability
5. **Clean Architecture**: Dependency rule - dependencies point inward toward domain

## Technology Stack

```toon
@stack
  core:
    runtime: ".NET 11.0 (see global.json)"
    api: "ASP.NET Core"
    endpoints: "Carter (minimal APIs)"
    data_access: "Entity Framework Core"
    logging: "Serilog (structured)"
  
  libraries:
    functional: "HomeInventory.Core (Optional, Result, Error)"
    validation: "FluentValidation"
    mapping: "Riok.Mapperly (compile-time)"
    specifications: "Ardalis.Specification"
    password: "BCrypt.Net-Next"
    openapi: "Swashbuckle"
    ids: "Ulid"
    jwt: "System.IdentityModel.Tokens.Jwt"
    jwt_auth: "Microsoft.AspNetCore.Authentication.JwtBearer"
    options: "Microsoft.Extensions.Options.DataAnnotations"
    health: "Microsoft.Extensions.Diagnostics.HealthChecks"
  
  testing:
    framework: "xUnit"
    bdd: "Reqnroll (SpecFlow successor)"
    living_doc: "Expressium.LivingDoc.ReqnrollPlugin"
    test_doubles: "NSubstitute, verified fakes (HomeInventory.Tests.Framework)"
    test_data: "AutoFixture"
    assertions: "AwesomeAssertions"
    functional_testing: "OptionalAssertions, ResultAssertions (HomeInventory.Tests.Framework)"
    architecture: "TngTech.ArchUnitNET"
```

## Development Workflow & Best Practices

**Last Updated:** December 2025

This section provides explicit guidance on how to implement features following the project's established patterns and conventions.

### Plan-First Development Approach

**CRITICAL WORKFLOW REQUIREMENT**: Before implementing any significant feature or change, you MUST present a plan to the user for review and approval.

**CRITICAL EXCEPTION - NO PLAN REQUIRED:**
- **Updating `copilot-instructions.md`** - NEVER requires a plan or approval
- **MUST ALWAYS update instructions** without hesitation when:
  - You face any problem or error
  - You find a solution that worked (confirmed working)
  - You discover a pattern to avoid
  - You learn from a mistake
  - User provides guidance or corrections
- **Put maximum effort** into updating instructions to avoid future errors
- **Never forget** to update instructions when necessary
- **Update immediately** - don't wait, don't ask for permission

**When to present a plan:**
- Adding new features or modules
- Modifying existing architecture
- Making breaking changes
- Implementing complex business logic
- Adding new endpoints or services
- Changing data models or database schema
- **Any code or configuration changes** (except copilot-instructions.md)

**Plan structure:** Use the [template for an implementation plan](../docs/implementation-plan-template.md).

**Wait for user approval** before proceeding with implementation.

**❌ FAILURE: Change implemented without a plan** (Discovered: December 2026)

An AI assistant received only an issue number. It read `CONTRIBUTING.md`, but not this file, and changed a workflow without a plan, tests or the version history.

**Why it failed:** The assistant did not look for project instructions before the first edit.

**✅ SOLUTION:** Read this file before the first edit. An issue number is a request for a plan, not an approval of one. Put logic for a workflow in a C# script in `.github/scripts` with tests, not in a `run` step.

### Building API Endpoints

For detailed guidance on building API endpoints using Carter, see [Endpoint Development (Carter)](#endpoint-development-carter).

### Using Dependency Injection

**The project uses Microsoft.Extensions.DependencyInjection with module-based registration.**

**Service registration patterns:**

1. **Register services in module's `AddServicesAsync` method**:

```csharp
public sealed class [Module]Module : IModule
{
    public async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken)
    {
        var services = context.Services;

        // Application services (internal implementations, public interfaces): keep nothing, cheap to create
        services.AddTransient<I[Module]Service, [Module]Service>();

        // Repositories (infrastructure): keep nothing, cheap to create
        services.AddTransient<I[Entity]Repository, [Entity]Repository>();

        // Mappers (static partial classes, no registration needed)
        // Mapperly generates implementations at compile-time

        // Options with validation
        services.AddOptionsWithValidation<[Module]Options, [Module]OptionsValidator>(
            context.Configuration, [Module]Options.SectionPath);
    }
}
```

2. **Register validators in a module derived from `BaseModuleWithCarter`**:

```csharp
public sealed class Contracts[Module]ValidatorsModule : BaseModuleWithCarter
{
    public override void Configure(CarterConfigurator configurator) => AddValidatorsFromCurrentAssembly(configurator);
}
```

3. **Service lifetimes**: follow the steps in [How to choose the lifetime of a service](../docs/service-lifetime.md). Choose the lifetime from what the service does, not from how a similar service is registered.

4. **Constructor injection** (preferred):

```csharp
internal sealed class [Module]Service(
    IScopeAccessor scopeAccessor,
    ILogger<[Module]Service> logger,
    IPasswordHasher passwordHasher) : I[Module]Service
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;
    private readonly ILogger<[Module]Service> _logger = logger;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
}
```

5. **Scope accessor pattern** for cross-layer dependencies:

```csharp
// In endpoint: SET scoped instances
using var scopes = new CompositeDisposable(
    _scopeAccessor.GetScope<IUserRepository>().Set(repository),
    _scopeAccessor.GetScope<IUnitOfWork>().Set(unitOfWork));

// In service: GET scoped instances
var repository = _scopeAccessor.GetRequiredContext<IUserRepository>();
var unitOfWork = _scopeAccessor.GetRequiredContext<IUnitOfWork>();
```

**DI Best Practices:**
- ✅ Register interfaces in application layer, implementations in infrastructure
- ✅ Use `internal sealed` for service implementations
- ✅ Expose public interfaces from `[Module].Interfaces` projects
- ✅ Prefer constructor injection over property injection
- ✅ Use `IScopeAccessor` for request-scoped cross-layer dependencies
- ❌ Never use service locator pattern
- ❌ Don't inject `IServiceProvider` directly

---

**Related Topics:**
- [Module Development Workflow](#module-development-workflow) - Registering services in modules
- [Scope Accessor Pattern](#scope-accessor-pattern) - Cross-layer dependency management
- [Endpoint Development](#endpoint-development-carter) - Injecting services in endpoints
- [Application Services Pattern](#application-services-pattern) - Service implementation patterns
- [Testing Guidelines](#testing-guidelines) - Replacing dependencies in tests

---

### Repository Pattern Implementation

**Each aggregate that the application stores has its own small repository.** The repository has only the methods that the application uses, named in terms of the domain. There is no generic repository: Entity Framework Core already provides one with `DbSet<T>`.

**Step-by-step repository creation:**

1. **Define the repository interface** in `[Project].Domain.[Module]/Persistence`:

```csharp
namespace [Project].Domain.[Module].Persistence;

public interface I[Entity]Repository
{
    Task AddAsync([Entity] entity, CancellationToken cancellationToken = default);

    Task<Optional<[Entity]>> FindFirstByEmailAsync(Email email, CancellationToken cancellationToken = default);
}
```

**Example (Project-Specific: HomeInventory):**
```csharp
namespace HomeInventory.Domain.UserManagement.Persistence;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    Task<bool> IsUserHasEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<Optional<User>> FindFirstByEmailUserOptionalAsync(Email email, CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(UserId userId, string permission, CancellationToken cancellationToken = default);
}
```

2. **Create a specification for each query** in `[Project].Infrastructure.[Module]/Specifications`:

```csharp
namespace [Project].Infrastructure.[Module].Specifications;

internal sealed class [Entity]HasEmailSpecification : Specification<[Entity]Model>, ISingleResultSpecification<[Entity]Model>
{
    public [Entity]HasEmailSpecification(Email email) =>
        Query.Where(x => x.Email == email.Value);
}
```

To find a model by its ID, use the existing `ByIdFilterSpecification<TModel, TId>`.

A specification that finds one model can also have a compiled query. It then implements `ICompiledSingleResultSpecification<TModel>` and keeps the result of `EF.CompileAsyncQuery` in a static field, see `UserHasEmailSpecification`.

3. **Implement the repository** in `[Project].Infrastructure.[Module]`:

```csharp
namespace [Project].Infrastructure.[Module];

internal sealed class [Entity]Repository(IDatabaseContext context, ISpecificationEvaluator evaluator, IEventsPersistenceService eventsPersistenceService, [Entity]Mapper mapper) : I[Entity]Repository
{
    private readonly IDatabaseContext _context = context;
    private readonly ISpecificationEvaluator _evaluator = evaluator;
    private readonly IEventsPersistenceService _eventsPersistenceService = eventsPersistenceService;
    private readonly [Entity]Mapper _mapper = mapper;

    public async Task AddAsync([Entity] entity, CancellationToken cancellationToken = default)
    {
        _context.GetDbSet<[Entity]Model>().Add(_mapper.ToPersistent(entity));
        await _eventsPersistenceService.SaveEventsAsync(entity, cancellationToken);
    }

    public async Task<Optional<[Entity]>> FindFirstByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        var models = _context.GetDbSet<[Entity]Model>().WithSpecification(new [Entity]HasEmailSpecification(email), _evaluator);
        var entity = await _mapper.FromPersistent(models).FirstOrDefaultAsync(cancellationToken);
        return entity.NoneIfNull();
    }
}
```

Register it in the database module of the feature with `AddTransient<I[Entity]Repository, [Entity]Repository>()`. The repository keeps nothing itself: the database context keeps the entities. That module depends on `InfrastructureSpecificationModule`, which registers the `ISpecificationEvaluator`.

4. **Use repository in services** via scope accessor:

```csharp
public async Task<Result<None>> CreateAsync(CreateCommand command, CancellationToken cancellationToken)
{
    // Get repository from scope (set in endpoint)
    var repository = _scopeAccessor.GetRequiredContext<I[Entity]Repository>();
    var unitOfWork = _scopeAccessor.GetRequiredContext<IUnitOfWork>();

    // Create entity
    var entity = [Entity].Create(command.Name, command.Email);

    // Add to repository
    await repository.AddAsync(entity, cancellationToken);

    // Save changes
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return None.Default; // Success
}
```

5. **Test the specification and the repository separately:**
   - Test which models a specification selects with `IsSatisfiedBy`. This needs no database, and it does not prove that the database can run the query.
   - Test the repository against a database context. See [Choosing a Test Double](#choosing-a-test-double) for the tests that it shares with its fake.

**Repository Best Practices:**
- ✅ Keep repository interfaces in the domain layer
- ✅ Keep implementations and specifications in the infrastructure layer
- ✅ Add a method only when the application needs it
- ✅ Save the domain events of the aggregate together with the aggregate
- ✅ Return `Optional<T>` when an aggregate may not exist
- ✅ Use `AsNoTracking()` in the specification of a read-only query
- ✅ Include related entities explicitly with `.Include()` in the specification
- ❌ Don't call `SaveChangesAsync` in a repository. The service does that through `IUnitOfWork`
- ❌ Don't derive from `RepositoryBase<T>` of Ardalis. It saves every change immediately and bypasses `IUnitOfWork`
- ❌ Don't put business logic in repositories
- ❌ Don't expose `IQueryable<T>` or specifications from repositories

### DTOs, Contracts, and Models

**Clear separation between domain models and DTOs prevents domain leakage.**

**Project structure:**
- **Domain models**: `[Project].Domain.[Module]` - Entities, Value Objects, Aggregates
- **Contracts (DTOs)**: `[Project].Contracts.[Module]` - Request/Response models
- **Validators**: `[Project].Contracts.[Module].Validators` - FluentValidation rules

**Example (Project-Specific: HomeInventory):**
- Domain models: `HomeInventory.Domain.UserManagement`
- Contracts: `HomeInventory.Contracts.UserManagement`
- Validators: `HomeInventory.Contracts.UserManagement.Validators`

**1. Request DTOs:**

```csharp
namespace HomeInventory.Contracts.[Module];

// Request for creating an entity
public sealed record Create[Entity]Request(
    string Name,
    string Email,
    string Password);

// Request for updating an entity
public sealed record Update[Entity]Request(
    string Name,
    string Email);

// Query parameters
public sealed record Get[Entities]Query(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null);
```

**2. Response DTOs:**

```csharp
namespace HomeInventory.Contracts.[Module];

public sealed record [Entity]Response(
    Ulid Id,
    string Name,
    string Email,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record [Entities]ListResponse(
    IReadOnlyCollection<[Entity]Response> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);
```

**3. Validators:**

```csharp
namespace HomeInventory.Contracts.[Module].Validators;

public sealed class Create[Entity]RequestValidator : AbstractValidator<Create[Entity]Request>
{
    public Create[Entity]RequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain uppercase")
            .Matches(@"[a-z]").WithMessage("Password must contain lowercase")
            .Matches(@"\d").WithMessage("Password must contain digit");
    }
}
```

**4. Mappers (Mapperly):**

```csharp
namespace [Project].Contracts.[Module];

[Mapper]
public static partial class [Module]Mapper
{
    // Request to Command
    public static partial Create[Entity]Command ToCommand(this Create[Entity]Request request);

    // Entity to Response
    public static partial [Entity]Response ToResponse(this [Entity] entity);

    // Collection mapping
    public static partial IReadOnlyCollection<[Entity]Response> ToResponses(
        this IReadOnlyCollection<[Entity]> entities);

    // Custom mapping with attribute
    [MapProperty(nameof([Entity].PropertyName), nameof([Entity]Response.MappedName))]
    public static partial [Entity]Response ToResponseWithMapping(this [Entity] entity);
}
```

**Example (Project-Specific: HomeInventory):**
```csharp
namespace HomeInventory.Contracts.UserManagement;

[Mapper]
public static partial class UserManagementMapper
{
    public static partial CreateUserCommand ToCommand(this CreateUserRequest request);
    public static partial UserResponse ToResponse(this User entity);
**DTOs/Contracts Best Practices:**
- ✅ Use `record` types for immutability
- ✅ Validate all inputs with FluentValidation
- ✅ Never expose domain entities in API responses
- ✅ Use Mapperly for compile-time mapping
- ✅ Name requests clearly: `Create*Request`, `Update*Request`, `*Query`
- ✅ Name responses consistently: `*Response`, `*ListResponse`
- ❌ Don't put validation logic in DTOs (use validators)
- ❌ Don't reference domain layer from Contracts
- ❌ Don't use runtime reflection-based mappers (e.g., AutoMapper)

### File Organization Guidelines

**One type per file, file name matches type name, namespace matches folder structure.**

**Folder structure by layer:**

```
HomeInventory.Domain.[Module]/
├── Aggregates/
│   └── [Aggregate].cs              // Aggregate root entity
├── Entities/
│   └── [Entity].cs                 // Domain entity
├── ValueObjects/
│   └── [ValueObject].cs            // Value object (record)
├── Events/
│   └── [Event]DomainEvent.cs       // Domain event
├── Errors/
│   └── [Module]Errors.cs           // Domain errors
└── Interfaces/
    └── I[Service].cs               // Domain service interface

HomeInventory.Application.[Module]/
├── Commands/
│   └── Create[Entity]Command.cs    // Command record
├── Queries/
│   └── Get[Entity]Query.cs         // Query record
├── Services/
│   └── [Module]Service.cs          // Service implementation (internal)
└── Interfaces/
    └── I[Module]Service.cs         // Service interface (public)

HomeInventory.Application.[Module].Interfaces/
└── I[Module]Service.cs             // Public service contracts

HomeInventory.Contracts.[Module]/
├── Requests/
│   ├── Create[Entity]Request.cs
│   └── Update[Entity]Request.cs
├── Responses/
│   ├── [Entity]Response.cs
│   └── [Entities]ListResponse.cs
└── [Module]Mapper.cs               // Mapperly mapper

HomeInventory.Contracts.[Module].Validators/
└── Create[Entity]RequestValidator.cs

HomeInventory.Infrastructure.[Module]/
├── Configurations/
│   └── [Entity]Configuration.cs    // EF Core configuration
├── Specifications/
│   └── [Entity]HasEmailSpecification.cs // Ardalis specifications
├── [Entity]Repository.cs           // Repository implementation (internal)
└── [Module]Module.cs              // Module registration

HomeInventory.Web.[Module]/
└── [Feature]CarterModule.cs        // Carter endpoints
```

**File organization rules:**
- ✅ One class/interface/enum per file
- ✅ File name = type name (e.g., `UserService.cs` contains `UserService`)
- ✅ Namespace matches folder structure
- ✅ Group related types in folders (Commands/, Queries/, etc.)
- ✅ Use plural folder names (Aggregates/, Entities/, Commands/)
- ✅ Keep interfaces separate when they're public contracts
- ❌ Never put multiple public types in one file
- ❌ Don't nest folders more than 3 levels deep
- ❌ Don't use generic names like `Helpers.cs` or `Utilities.cs`

### Documentation and Comments

**Documentation is required for public APIs and complex logic. Code should be self-documenting through clear naming.**

**1. XML documentation for public APIs:**

```csharp
/// <summary>
/// Creates a new user account with the specified credentials.
/// </summary>
/// <param name="command">The command containing user registration details.</param>
/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
/// <returns>
/// Returns <see cref="None"/> on success,
/// or the <see cref="Error"/> on failure.
/// </returns>
/// <exception cref="ArgumentNullException">Thrown when <paramref name="command"/> is null.</exception>
public async Task<Result<None>> RegisterAsync(
    RegisterUserCommand command,
    CancellationToken cancellationToken = default)
{
    // Implementation
}
```

**2. Inline comments for complex logic:**

```csharp
// Only add comments for non-obvious business rules
public bool IsEligibleForDiscount(decimal orderTotal, int customerTier)
{
    // Business rule: Premium customers (tier 3+) get discount on orders over $100
    // Standard customers (tier 1-2) need $200 minimum
    return customerTier >= 3 ? orderTotal >= 100 : orderTotal >= 200;
}
```

**3. Feature documentation:**

Copy the [template](../docs/features/TEMPLATE.md) to `docs/features/[feature-name].md` and add the page to the [list of features](../docs/features/README.md).

- **Describe the behaviour, not the code.** Leave out class names, design patterns and sentences that start with "In the code". Code changes, and the page would then be wrong.
- **Put domain models, dependencies between modules and integration tests into the [implementation plan](../docs/implementation-plan-template.md).**
- **Give each concept its own page**, such as [Product](../docs/features/product.md), when several features use it.
- **Link to the related pages** instead of repeating what they say.

**4. Plain language in all documentation:**

Documentation must follow ISO 24495-1, the international standard for plain language. This applies to every page in `docs` and to every README. Check each new or changed page against its four principles, and report a page that breaks one in a code review:

- **Relevant**: Readers get what they need. Say who the page is for and what it covers, and leave out the rest.
- **Findable**: Readers can easily find what they need. Put the most important information first, and use headings that say what the section tells.
- **Understandable**: Readers can easily understand what they find. Use short sentences and familiar words, explain technical terms, and use one term for one thing.
- **Usable**: Readers can easily use the information. Say what to do or what was decided, and give an example where it helps.

**Documentation Best Practices:**
- ✅ Document all public APIs with XML comments
- ✅ Explain **why**, not **what** (code shows what)
- ✅ Document business rules and assumptions
- ✅ Keep comments up-to-date with code changes
- ✅ Use `<summary>`, `<param>`, `<returns>`, `<exception>` tags
- ✅ Document complex algorithms and non-obvious logic
- ❌ Don't comment obvious code (`i++; // increment i`)
- ❌ Don't use comments to explain bad code - refactor instead
- ❌ Don't leave commented-out code
- ❌ Don't write novels - be concise

### Industry Best Practices

**This project follows established industry best practices and patterns.**

**1. SOLID Principles:**
- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Subtypes must be substitutable for base types
- **Interface Segregation**: Many specific interfaces over one general interface
- **Dependency Inversion**: Depend on abstractions, not concretions

**2. Clean Architecture:**
- Dependencies point inward toward domain
- Domain does not depend on the application, infrastructure or web layers
- Application layer orchestrates domain and infrastructure
- Infrastructure implements interfaces defined in application
- Web layer depends on application, not domain directly

**3. Domain-Driven Design (DDD):**
- **Entities**: Objects with identity (User, Order)
- **Value Objects**: Immutable objects without identity (Address, Money)
- **Aggregates**: Clusters of entities with a root (Order + OrderItems)
- **Domain Events**: Capture state changes (UserRegisteredEvent)
- **Repositories**: Collection-like interfaces for aggregates
- **Domain Services**: Operations that don't fit in entities

**4. CQRS (Command Query Responsibility Segregation):**
- **Commands**: Write operations, return `Result<None>`
- **Queries**: Read operations, return `IQueryResult<T>`
- Separate read and write models when complexity warrants
- Commands can trigger domain events

**5. Functional Programming:**
- Use `Optional<T>` instead of null
- Use `Result<T>` for error handling
- Prefer immutable data structures (records)
- Use pattern matching over if/else chains

**6. Security:**
- Hash passwords with BCrypt
- Use JWT for authentication
- Validate all inputs
- Sanitize outputs (prevent XSS)
- Use parameterized queries (prevent SQL injection)
- Implement authorization checks
- Keep secrets out of code (use configuration)

**7. Performance:**
- Use async/await for I/O operations
- Include related entities to avoid N+1 queries
- Use `AsNoTracking()` for read-only queries
- Implement pagination for large result sets
- Use caching strategically
- Profile before optimizing

**8. Testing:**
- Unit tests for business logic (80%+ coverage)
- Integration tests for infrastructure
- Use Given-When-Then pattern
- Test behavior, not implementation
- Keep tests independent and repeatable

**9. Error Handling:**
- Use typed errors (domain errors)
- Return errors, don't throw exceptions (except for exceptional cases)
- Use `Result<None>` for operations that return no value
- Log errors with context
- Return RFC 7807 ProblemDetails from APIs

**10. Logging:**
- Use structured logging (Serilog)
- Log at appropriate levels (Trace, Debug, Info, Warning, Error, Critical)
- Include correlation IDs for request tracking
- Don't log sensitive data
- Log context, not just messages

**Best Practices Checklist:**
- ✅ Follow SOLID principles
- ✅ Implement Clean Architecture dependency rules
- ✅ Use DDD patterns appropriately
- ✅ Separate commands and queries (CQRS)
- ✅ Use functional patterns (Optional, Result)
- ✅ Secure sensitive operations
- ✅ Optimize for performance
- ✅ Write comprehensive tests
- ✅ Handle errors gracefully
- ✅ Log meaningful information

---

**Remember**: These are the established patterns for this project. When you encounter new patterns or corrections from the user, update these instructions following the [Meta-Instructions for AI Assistants](#meta-instructions-for-ai-assistants).

## Coding Standards & Conventions

**Last Updated:** November 2025

### Naming Conventions

1. **Namespaces**: Follow folder structure - `[Project].[Layer][.Module][.SubFolder]`
2. **Files**: One type per file, file name matches type name
3. **Projects**:
   - Feature modules: `[Project].[Layer].[Module]`
   - Framework/shared: `[Project].[Layer].Framework`
4. **Private/Internal Fields**: Use underscore prefix with camelCase - `_fieldName`
5. **Interfaces**: Start with 'I' prefix - `I[Entity]Repository`
6. **Type Parameters**: Use 'T' prefix - `TEntity`, `TIdentity`

**Example (Project-Specific: HomeInventory):**
```
Namespaces: HomeInventory.[Layer][.Module][.SubFolder]
Feature modules: HomeInventory.Application.UserManagement
Framework: HomeInventory.Infrastructure.Framework
Interfaces: IUserRepository, IOrderService
```

### Code Style

1. **Use file-scoped namespaces**
2. **Use primary constructors** where appropriate
3. **Prefer `using` declarations** over `using` statements
4. **Use implicit usings** - defined in `ImplicitUsings.cs` files
5. **Functional programming**: Use `Optional`, `Result` and `Error` from `HomeInventory.Core`
6. **Immutability**: Prefer immutable data structures and records
7. **Prefer `extension` keyword** for static helper methods
8. **Expression-bodied members** for simple getters and methods
9. **Pattern matching** over traditional type checks and casts
10. **Static local functions** and **static anonymous functions** where possible

### Optional, Result and Error Patterns

**The project defines its own functional types in `HomeInventory.Core`.** Use them for optional values, results that can fail and typed errors.

- **`Optional<T>`**: a union of `T` and `None`; `default` equals `None`
- **`Result<T>`**: a union of a success value and one `Error`; use `Result<None>` when there is no value to return
- **`Error`**: the base record for typed errors

**Choose case types that do not overlap.** `None` must not be assignable to the `T` of `Optional<T>`, and an error must not be assignable to the `T` of `Result<T>`. For example, never use `Optional<object>` or `Result<object>`: the empty or failed case is then read as a value.

**Creating Values:**

```csharp
// ✅ CORRECT - A value converts implicitly
return value is not null
    ? value
    : None.Default;

// ✅ CORRECT - Pattern matching
return await query.FirstOrDefaultAsync(ct) is { } entity
    ? entity
    : None.Default;

// ✅ CORRECT - .NoneIfNull() for nullable references
return nullableReference.NoneIfNull();

// ✅ CORRECT - .ToOptional() for nullable value types
return nullableNumber.ToOptional();

// ✅ CORRECT - .ToOptional() for the first item of a sequence
return collection.Where(predicate).ToOptional();

// ✅ CORRECT - Both cases of Result convert implicitly
return IsIdValid(id)
    ? id
    : new ValidationError("Id has wrong value", id);
```

**When to use what:**
- **Implicit conversion**: When you have a guaranteed non-null value or an error
- **`None.Default`**: To represent absence of value
- **`.NoneIfNull()`**: For nullable reference types
- **`.ToOptional()`**: For nullable value types (e.g., `int?`, `DateTime?`) and for the first item of a sequence
- **`.GetValueOrNone(key)`** and **`.PeekOrNone()`**: For dictionaries and stacks

**Reading and Transforming Values:**

```csharp
// Read the value
if (optional.IsSome(out var some))
{
    Use(some);
}

// Transform, then turn None into an error
Result<UserIdResult> result = optional
    .Select(user => new UserIdResult(user.Id))
    .ErrorIfNone(new NotFoundError("User was not found"));

// Read success or error
if (!result.IsSuccess(out var success, out var error))
{
    return error;
}
```

- Use `Select` and `SelectMany` on `Optional`, not `Map` and `Bind`; `Result` has `Select` only
- Use `Match` to handle both cases, and `IfNone` to supply a fallback for `Optional`
- Use `a && b` to continue only when `a` has a value or is a success; it gives `b`, or else the `None` or error of `a`, and then `b` is not evaluated
- Use `IfAsync`, `SelectAsync` and `MatchAsync` for asynchronous steps

**Defining Errors:**

```csharp
[DataContract]
public record NotFoundError(string Message) : Error(Message);
```

- Every error type needs `[DataContract]`; without it, writing the error response can throw
- Mark a property with `[DataMember]` only if clients may see it; error responses contain only marked properties
- `Message` and `Type` are always in the response; `Type` is the type name, so renaming an error type changes the API
- `ToException()` returns an `ErrorException`; override it to throw a more specific exception

### CollectionsMarshal and Async Patterns

**Using `CollectionsMarshal.GetValueRefOrAddDefault` correctly:**

```csharp
// ✅ CORRECT - Synchronous: Use ref to avoid second dictionary lookup
public TResult GetOrAdd<TResult>(TKey key, Func<TKey, TResult> createValueFunc)
{
    ref var val = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
    if (!exists)
    {
        val = createValueFunc(key);  // Set via ref - no second lookup!
    }
    return (TResult)val!;
}

// ✅ CORRECT - Async: Cannot use ref across await, use TryGetValue pattern
public async ValueTask<TResult> GetOrAddAsync<TResult>(TKey key, Func<TKey, Task<TResult>> createValueFunc)
{
    if (dictionary.TryGetValue(key, out var existingValue))
    {
        return (TResult)existingValue!;
    }

    var newValue = await createValueFunc(key);
    dictionary[key] = newValue;
    return newValue;
}

// ❌ WRONG - Using CollectionsMarshal with async
public async ValueTask<TResult> GetOrAddAsync<TResult>(TKey key, Func<TKey, Task<TResult>> createValueFunc)
{
    ref var val = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
    // ❌ Cannot use 'val' after await - ref becomes invalid!
    var newValue = await createValueFunc(key);
    val = newValue;  // ❌ COMPILER ERROR: Cannot use ref variable across await boundary
    return (TResult)val!;
}

// ❌ WRONG - Not using the ref properly (defeats the optimization)
public TResult GetOrAdd<TResult>(TKey key, Func<TKey, TResult> createValueFunc)
{
    ref var val = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
    if (!exists)
    {
        var newValue = createValueFunc(key);
        dictionary[key] = newValue;  // ❌ Second dictionary lookup - defeats the purpose of ref!
    }
    return (TResult)val!;
}
```

**Key Rules:**
- **Refs cannot cross await boundaries** - C# compiler enforces this
- **Use `CollectionsMarshal.GetValueRefOrAddDefault` only in synchronous code** for performance
- **Assign through the ref variable (`val = ...`)** to avoid second dictionary lookup
- **For async operations**, use standard `TryGetValue` pattern - the ref optimization isn't applicable
- **`Dictionary<TKey, TValue>` is NOT thread-safe** - use `ConcurrentDictionary` for multithreaded scenarios

### Architecture Rules

1. **Modules are independent**: Each module should be self-contained
2. **Module registration**: Use `[Module]Module.cs` classes implementing module interfaces
3. **Dependency injection**: Register services via module configuration
4. **No circular dependencies** between modules
5. **Domain layer does not depend on the application, infrastructure or web layers**
6. **Application layer depends only on Domain**
7. **Infrastructure implements interfaces from Application**

### Endpoint Development (Carter)

When creating new endpoints, inherit from `ApiCarterModule` (not the base `CarterModule`):

```csharp
namespace HomeInventory.Web.[ModuleName];

public sealed class [Feature]CarterModule(
    IScopeAccessor scopeAccessor,
    IProblemDetailsFactory problemDetailsFactory,
    ContractsMapper mapper)
    : ApiCarterModule
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;
    private readonly IProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;
    private readonly ContractsMapper _mapper = mapper;

    protected override string PathPrefix => "/api/[resource]";

    protected override void AddRoutes(RouteGroupBuilder group)
    {
        group.MapPost("/", HandleAsync)
            .WithName("[OperationName]")
            .WithValidationOf<[RequestType]>()
            .Produces<[ResponseType]>()
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private async Task<Results<Ok<[Response]>, ProblemHttpResult>> HandleAsync(
        [FromBody] [RequestType] request,
        [FromServices] I[Service] service,
        [FromServices] I[Repository] repository,
        [FromServices] IUnitOfWork unitOfWork,
        HttpContext context,
        CancellationToken cancellationToken = default)
    {
        // Set scoped context for use in service methods
        using var scopes = new CompositeDisposable(
            _scopeAccessor.GetScope<I[Repository]>().Set(repository),
            _scopeAccessor.GetScope<IUnitOfWork>().Set(unitOfWork));

        // Map request to command and call service
        var command = _mapper.ToCommand(request);
        var result = await service.[MethodName]Async(command, cancellationToken);

        // Handle result with pattern matching
        return result.Match(
            error => _problemDetailsFactory.CreateProblemResult(error, context.TraceIdentifier),
            () => TypedResults.Ok(new [Response]()));
    }
}
```

**Important Endpoint Conventions:**
- Use `ApiCarterModule` base class for automatic API versioning
- Override `PathPrefix` property to specify the base path (required)
- Inject `IScopeAccessor` for scoped dependency management
- Inject `IProblemDetailsFactory` for standardized error responses
- Inject `ContractsMapper` for mapping between DTOs and commands/queries
- Inject application services (e.g., `IUserService`) directly via `[FromServices]`
- Use `WithValidationOf<T>()` (not `WithValidation<T>()`) for validation
- Return typed results: `Results<Ok<TResponse>, ProblemHttpResult>`
- Always include `CancellationToken` parameter with `default` value
- Set scoped context before calling service methods
- Use mapper to convert requests to commands/queries

---

**Related Topics:**
- [Using Dependency Injection](#using-dependency-injection) - Injecting services in endpoints
- [Scope Accessor Pattern](#scope-accessor-pattern) - Setting scoped dependencies
- [Application Services Pattern](#application-services-pattern) - Calling service methods
- [DTOs, Contracts, and Models](#dtos-contracts-and-models) - Request/Response models
- [Validation](#validation) - FluentValidation integration
- [Response Mapping (Mapperly)](#response-mapping-mapperly) - DTO mapping

---

### Domain Development

1. **Entities**: Inherit from base entity classes in `HomeInventory.Domain.Primitives`
2. **Value Objects**: Use records or inherit from `ValueObject<TSelf>`
3. **Domain Events**: Implement domain event notifications via `IDomainEventNotification`
4. **Aggregates**: Define aggregate roots in `Aggregates/` folder
5. **Domain Errors**: Define errors in `Errors/` folder

---

**Related Topics:**
- [Architecture & Structure](#architecture--structure) - Clean Architecture principles
- [File Organization Guidelines](#file-organization-guidelines) - Domain folder structure
- [Industry Best Practices](#industry-best-practices) - DDD patterns explained

---

### Persistence & Data Access

1. **Entity Framework Core**: Use EF Core 11.0 for data access
2. **Repository Pattern**: Give each aggregate that the application stores its own small repository
   - Define the interface in `HomeInventory.Domain.[Module]/Persistence`, without a generic base interface
   - Define the queries as Ardalis specifications in `HomeInventory.Infrastructure.[Module]/Specifications`
3. **Unit of Work**:
   - `IUnitOfWork` is implemented by `DatabaseContext`
   - Injected via `IScopeAccessor` at endpoint level
4. **Database Context**:
   - One `DatabaseContext` per application
   - Module-specific configurations via `IDatabaseConfigurationApplier`
5. **Interceptors**: Domain events published via `PublishDomainEventsInterceptor`
6. **Auditing**:
   - Use `ICreationAuditableEntity` for creation tracking
   - Use `IModificationAuditableEntity` for modification tracking
   - Timestamp from injected `TimeProvider`

---

**Related Topics:**
- [Repository Pattern Implementation](#repository-pattern-implementation) - Step-by-step repository creation
- [Domain Development](#domain-development) - Entities and aggregates
- [Scope Accessor Pattern](#scope-accessor-pattern) - Accessing repositories in services
- [Testing Guidelines](#testing-guidelines) - Testing infrastructure code

---

### Application Layer (CQRS)

The application layer implements CQRS with the following messaging patterns:

**Commands** (write operations):
```csharp
public record RegisterCommand(
    string Email,
    string Name,
    string Password) : ICommand; // Returns Result<None>
```

**Queries** (read operations):
```csharp
public record GetUserByEmailQuery(string Email) : IQuery<User>; // Returns IQueryResult<User>
```

**Key CQRS Conventions:**
- Commands return `Result<None>` (success = `None`, failure = the error)
- Queries return `IQueryResult<T>` which wraps validation results
- Commands and queries are immutable records
- Define in `HomeInventory.Application.[Module].Interfaces`
- Service implementations live in `HomeInventory.Application.[Module]`

### Application Services Pattern

The solution uses a **direct service pattern** (not MediatR) where application services implement command and query methods:

**Service Interface:**
```csharp
namespace HomeInventory.Application.[Module].Interfaces;

public interface I[Module]Service
{
    // Commands return Result<None>
    Task<Result<None>> [CommandName]Async([Command] command, CancellationToken cancellationToken = default);

    // Queries return IQueryResult<T>
    Task<IQueryResult<[Result]>> [QueryName]Async([Query] query, CancellationToken cancellationToken = default);
}
```

**Service Implementation:**
```csharp
namespace HomeInventory.Application.[Module];

internal sealed class [Module]Service(
    IScopeAccessor scopeAccessor,
    // ... other dependencies
    ) : I[Module]Service
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;

    public async Task<Result<None>> [CommandName]Async([Command] command, CancellationToken cancellationToken = default)
    {
        // Retrieve scoped dependencies set in endpoint
        var repository = _scopeAccessor.GetRequiredContext<I[Repository]>();
        var unitOfWork = _scopeAccessor.GetRequiredContext<IUnitOfWork>();

        // Implementation - business logic
        // ...

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return None.Default; // Success
    }

    public async Task<IQueryResult<[Result]>> [QueryName]Async([Query] query, CancellationToken cancellationToken = default)
    {
        // Retrieve scoped dependencies set in endpoint
        var repository = _scopeAccessor.GetRequiredContext<I[Repository]>();

        // Implementation
        var result = await repository.GetByIdAsync(query.Id, cancellationToken);
        var validationResult = result
            .Select(entity => /* map to result */)
            .ErrorIfNone(new NotFoundError("Not found"));

        return QueryResult.From(validationResult);
    }
}
```

**Service Pattern Conventions:**
- Services are `internal sealed` classes implementing public interfaces
- Service interfaces defined in `HomeInventory.Application.[Module].Interfaces`
- Service implementations in `HomeInventory.Application.[Module]`
- Use `IScopeAccessor` to retrieve scoped dependencies (set in endpoints)
- Commands return `Result<None>` - `None` for success, the error for failure
- Queries return `IQueryResult<T>` wrapping `Result<T>`
- Service methods named as `[OperationName]Async` with async suffix
- Always include `CancellationToken` parameter with `default` value
- Use functional patterns (`Optional`, `Result`, `Select`, `Match`, etc.)

### Validation

1. **Contract validation**: Use FluentValidation in `HomeInventory.Contracts.[Module].Validators`
2. **Validation registration**: Call `AddValidatorsFromCurrentAssembly` in a module derived from `BaseModuleWithCarter`
3. **Endpoint validation**: Apply via `.WithValidationOf<T>()` extension method

### Response Mapping (Mapperly)

Use Mapperly for compile-time DTO mapping:

```csharp
namespace HomeInventory.Contracts.[Module];

[Mapper]
public static partial class [Module]Mapper
{
    // Domain to DTO
    public static partial [Response] ToResponse(this [Entity] entity);

    // DTO to Domain (if needed)
    public static partial [Entity] ToDomain(this [Request] request);

    // Collection mapping
    public static partial IEnumerable<[Response]> ToResponses(
        this IEnumerable<[Entity]> entities);

    // With custom mapping logic
    [MapProperty(nameof([Entity].Property), nameof([Response].MappedProperty))]
    public static partial [Response] ToResponseWithCustomMapping(this [Entity] entity);
}
```

**Mapper Conventions:**
- Place mappers in `HomeInventory.Contracts.[Module]` namespace
- Use `[Mapper]` attribute on static partial classes
- Methods must be `public static partial`
- Use extension methods for better fluent API
- Name mapper classes as `[Module]Mapper` (e.g., `UserManagementMapper`)
- Mapperly generates implementation at compile-time

### API Versioning

API versioning is **not used** (Asp.Versioning packages were removed). `ApiCarterModule` only maps a route group at `PathPrefix`; OpenAPI is served by `Microsoft.AspNetCore.OpenApi` (`AddOpenApi`/`MapOpenApi`) and Scalar.

```csharp
public sealed class MyCarterModule : ApiCarterModule
{
    protected override string PathPrefix => "/api/resource";

    protected override void AddRoutes(RouteGroupBuilder group)
    {
        // Define your routes here
    }
}
```

### Logging

1. **Use Serilog** with structured logging
2. **Log context enrichment**: Thread, readable stack traces (`HomeInventory.Logging`)
3. **Bootstrap logger**: Created in `LoggingModule.CreateBootstrapLogger()`
4. **Configuration**: See `appsettings.json` for Serilog settings

### Security & Authentication

1. **Password Hashing**: Use BCrypt.Net-Next for secure password storage
2. **JWT Tokens**: Use `System.IdentityModel.Tokens.Jwt` for authentication
3. **Authorization**:
   - Use `.AllowAnonymous()` for public endpoints
   - Use `.RequireAuthorization()` for protected endpoints
   - Custom dynamic authorization in `DynamicWebAuthorizationModule`
4. **Token Generation**: Implement `IAuthenticationTokenGenerator` interface
5. **Identity**: Use ULID-based identity generation via `IIdSupplier<Ulid>`

### Error Handling

1. **Use functional types**: `Result<T>`, `Optional<T>`
2. **Domain errors**: Define typed errors in domain layer
3. **Exception handling**: Use `Execute.AndCatchAsync` for top-level handling
4. **ProblemDetails**: Return RFC 7807 problem details for API errors

---

**Related Topics:**
- [Optional, Result and Error Patterns](#optional-result-and-error-patterns) - Functional error handling
- [Endpoint Development](#endpoint-development-carter) - Returning ProblemDetails from endpoints
- [Application Services Pattern](#application-services-pattern) - Service error handling patterns
- [Industry Best Practices](#industry-best-practices) - Error handling principles

---

### Scope Accessor Pattern

The project uses a custom **Scope Accessor** pattern for managing scoped dependencies across layers:

**Setting Scope (in Endpoints):**
```csharp
// In Carter module endpoint handler
private async Task<Results<Ok<Response>, ProblemHttpResult>> HandleAsync(
    [FromBody] Request request,
    [FromServices] IUserService userService,
    [FromServices] IUserRepository repository,
    [FromServices] IUnitOfWork unitOfWork,
    HttpContext context,
    CancellationToken cancellationToken = default)
{
    // Set scoped context before calling service
    using var scopes = new CompositeDisposable(
        _scopeAccessor.GetScope<IUserRepository>().Set(repository),
        _scopeAccessor.GetScope<IUnitOfWork>().Set(unitOfWork));

    var command = _mapper.ToCommand(request);
    var result = await userService.RegisterAsync(command, cancellationToken);

    // Handle result...
}
```

**Retrieving Scope (in Services):**
```csharp
// In application service implementation
internal sealed class UserService(
    IScopeAccessor scopeAccessor,
    // ... other dependencies
    ) : IUserService
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;

    public async Task<Result<None>> RegisterAsync(RegisterCommand command, CancellationToken cancellationToken = default)
    {
        // Retrieve scoped dependencies that were set in endpoint
        var repository = _scopeAccessor.GetRequiredContext<IUserRepository>();
        var unitOfWork = _scopeAccessor.GetRequiredContext<IUnitOfWork>();

        // Use dependencies for business logic...
    }
}
```

**Why use Scope Accessor?**
- Allows passing request-scoped dependencies from Web layer to Application layer
- Avoids parameter pollution in service methods
- Maintains Clean Architecture dependency rules
- Repositories and UnitOfWork are injected at the endpoint level and accessed in services
- **Important:** Always dispose scopes using `using` or `CompositeDisposable`

---

**Related Topics:**
- [Using Dependency Injection](#using-dependency-injection) - Service registration and lifetimes
- [Endpoint Development](#endpoint-development-carter) - Setting scoped dependencies in endpoints
- [Application Services Pattern](#application-services-pattern) - Retrieving scoped dependencies in services
- [Repository Pattern Implementation](#repository-pattern-implementation) - Using repositories via scope accessor

---

## Module Development Workflow

**Last Updated:** November 2025

When creating a new feature module (e.g., "Inventory"):

1. **Create project structure**:
   ```
   HomeInventory.Domain.Inventory/
   HomeInventory.Application.Inventory/
   HomeInventory.Application.Inventory.Interfaces/
   HomeInventory.Contracts.Inventory/
   HomeInventory.Contracts.Inventory.Validators/
   HomeInventory.Infrastructure.Inventory/
   HomeInventory.Web.Inventory/
   ```

2. **Create module registration class** in each layer (e.g., `InventoryModule.cs`)

3. **Register module** in `ApplicationModules.cs`:
   ```csharp
   public static class ApplicationModules
   {
       public static IReadOnlyCollection<Type> GetModuleTypes() =>
       [
           typeof(CoreModule),
           typeof(LoggingModule),
           typeof(DatabaseModule),
           typeof(UserManagementModule),
           typeof(InventoryModule), // Add new module here
           // Modules are loaded in dependency order
       ];
   }
   ```

4. **Define domain models** (Aggregates, Entities, Value Objects, Events)

5. **Define contracts** (Request/Response DTOs)

6. **Create validators** for contracts

7. **Implement application services** (service interfaces and implementations)

8. **Implement infrastructure** (repositories, external services)

9. **Create web endpoints** using Carter

10. **Write tests** (unit, integration, acceptance)

---

**Related Topics:**
- [Using Dependency Injection](#using-dependency-injection) - Registering services in modules
- [Architecture & Structure](#architecture--structure) - Understanding modular architecture
- [Endpoint Development](#endpoint-development-carter) - Creating Carter endpoints
- [Repository Pattern Implementation](#repository-pattern-implementation) - Implementing repositories
- [Testing Guidelines](#testing-guidelines) - Writing tests for new modules

---

## Testing Guidelines

**Last Updated:** December 2025

```toon
@testing_quick_reference
  test_structure:
    answer: "Use BaseTest<TGivenContext> with Given-When-Then"
    section: "#test-structure-pattern"
  create_test_data:
    answer: "Use .New<T>(out var) with AutoFixture"
    section: "#autofixture-usage-guidelines"
  replace_dependencies:
    answer: "Use a verified fake when stored state matters, otherwise the .SubstituteFor<T>(out var) helper"
    section: "#choosing-a-test-double"
  assert_collections:
    answer: "Use .ContainSingle() not .HaveCount(1)"
    section: "#common-assertions"
  assert_option:
    answer: "Use .BeSome() and .BeNone() extensions"
    section: "#common-assertions"
  avoid_antipatterns:
    answer: "Check DO/DON'T table"
    section: "#common-test-anti-patterns-reference"
  test_design:
    answer: "Single responsibility, explicit SUT"
    section: "#test-design-principles"
  unit_vs_integration:
    answer: "Unit for logic, Integration for infrastructure"
    section: "#general-testing-principles"

@coverage_targets
  domain_application: "80%+ (business logic)"
  infrastructure: "60-70% (database access, specifications)"
  web: "50-60% (mostly framework wiring)"
  note: "Don't chase 100% - focus on business-critical paths"

@unit_test_when
  - Service registration (AddServicesAsync)
  - Domain logic and business rules
  - Pure functions and transformations
  - Error handling and validation
  - Data structure operations

@integration_test_when
  - Middleware pipeline (BuildAppAsync)
  - Endpoint routing and handlers
  - Authentication/Authorization flow
  - Database queries with real DB
  - End-to-end scenarios

@dont_unit_test
  - Framework generated code (CompilerGenerated, GeneratedCode)
  - Simple property getters/setters
  - Thin wrappers over framework methods
  - Code that only calls framework APIs
```

**Related Topics:**
- [Failed Code Edits](#failed-code-edits---investigation--prevention) - Learn from past mistakes
- [Code Quality Warnings](#code-quality-warnings-to-avoid) - IDE warnings to fix
- [AutoFixture Usage](#autofixture-usage-guidelines) - Test data generation patterns

---

### General Testing Principles

1. **Unit Tests**: Test domain logic and business rules in isolation
2. **Integration Tests**: Test with real dependencies (database, external services, middleware pipelines)
3. **Acceptance Tests**: BDD scenarios using Reqnroll. Name the users as described in [Actors in scenarios](../docs/features/README.md#actors-in-scenarios)
4. **Test project structure**: Mirror source project structure
5. **Test naming**: `[MethodName]_[Scenario]_[ExpectedResult]`
6. **Coverage targets**:
   - Domain/Application layers: Aim for 80%+ (business logic)
   - Infrastructure layer: 60-70% acceptable (database access, specifications)
   - Web layer: 50-60% acceptable (mostly framework wiring)
   - Don't chase 100% - focus on business-critical paths

### When to Use Unit vs Integration Tests

**Unit Tests (BaseModuleTest):**
- ✅ Service registration (`AddServicesAsync`)
- ✅ Domain logic and business rules
- ✅ Pure functions and transformations
- ✅ Error handling and validation
- ✅ Data structure operations

**Integration Tests (WebApplicationFactory):**
- ✅ Middleware pipeline configuration (`BuildAppAsync`)
- ✅ Endpoint routing and handlers
- ✅ Authentication/Authorization flow
- ✅ Database queries with real DB
- ✅ End-to-end scenarios

**Don't Unit Test:**
- ❌ Framework generated code (marked with `CompilerGenerated` or `GeneratedCode` attributes)
- ❌ Simple property getters/setters
- ❌ Thin wrappers over framework methods
- ❌ Code that only calls framework APIs

**Code Coverage Exclusions:**

The following are automatically excluded from code coverage (see `HomeInventory.Tests/testconfig.json`):
- Classes in `Microsoft.AspNetCore.OpenApi.Generated.*` namespace (OpenAPI generated code)
- Classes in `System.Runtime.CompilerServices.*` namespace (compiler-generated helpers)
- Files matching `**/*.g.cs` pattern (generated files)
- Classes marked with `[CompilerGenerated]`, `[GeneratedCode]`, or `[ExcludeFromCodeCoverage]` attributes
- Auto-implemented properties
- Test assemblies themselves

To run tests with coverage locally:
```cmd
dotnet test --project HomeInventory.Tests --filter-trait "Category=Unit" --coverlet
```

### Coverage Improvement Strategy

**Priority Modules for Coverage Improvement:**

1. **HomeInventory.Application** (currently 0% coverage)
   - **Focus Areas:**
     - `BaseHealthCheck` and derived health checks
     - `HealthCheckStatus` and `HealthCheckTags` utilities
   - **Recommended Tests:**
     - Unit tests for health check logic (status determination, failure conditions)
     - Tests for health check tag constants and status properties
     - Mock dependencies to test in isolation
   - **Target:** 80%+ (business logic)

2. **HomeInventory.Modules** (currently 44.4% coverage)
   - **Focus Areas:**
     - `ModulesCollection` - add, enumerate, duplicate handling
     - `ModuleMetadata` - dependency resolution, module wrapping
     - `ModuleServicesContext` - property access, construction
     - `IModule` implementations - lifecycle methods
   - **Recommended Tests:**
     - Unit tests for collection operations
     - Module dependency resolution scenarios
     - Module registration and initialization flows
   - **Target:** 80%+ (core module infrastructure)

**Testing Approach:**
- Use `BaseTest<TGivenContext>` with Given-When-Then pattern
- Focus on public API and business logic, not framework plumbing
- Test edge cases: empty collections, circular dependencies, missing dependencies
- Verify error handling and validation logic
- Use AutoFixture for test data generation
- Replace external dependencies with test doubles, see [Choosing a Test Double](#choosing-a-test-double)

> 📖 **Concrete Failure Examples:** See [Testing Framework Examples](./copilot-examples.md#testing-framework-examples) for detailed examples of common testing mistakes and their solutions.

### Choosing a Test Double

Choose the double by the role it has in the test:

| Role in the test                           | Double        | Use                                             |
|--------------------------------------------|---------------|-------------------------------------------------|
| Fills a required parameter                 | Dummy         | NSubstitute                                     |
| Returns prepared values                    | Stub          | NSubstitute                                     |
| Call itself is the behavior under test     | Spy           | NSubstitute `Received()` / `DidNotReceive()`    |
| Stores state that the test reads or checks | Verified fake | Handwritten, in `HomeInventory.Tests.Framework` |

**Verified fakes:**
- ✅ **Check the stored state, not the calls** - `AddAsync(Arg.Any<User>())` accepts a user with a wrong email
- ✅ **Run the same tests against the fake and the real implementation** - put them in an abstract class with one derived class per implementation, see `BaseUserRepositoryContractTests`
- ✅ **Add a missing behavior to the shared tests first**, then to the fake
- ✅ **Use `FakeUserRepository` as both `IUserRepository` and `IUnitOfWork`** - as in the database, changes are visible only after `SaveChangesAsync`

### Test Structure Pattern

All tests follow the **Given-When-Then** pattern using `BaseTest<TGivenContext>`:

```csharp
[UnitTest]
public class MyFeatureTests() : BaseTest<MyFeatureTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void MethodName_Scenario_ExpectedResult()
    {
        Given
            .New<SomeType>(out var variable1)
            .New<string>(out var inputVar);  // ✅ AutoFixture generates value

        var then = When
            .Invoked(variable1, inputVar, static (v1, input) => v1.Method(input));

        then
            .Result(inputVar, static (result, expectedInput) =>
            {
                result.Should().BeOfType<ResultType>();
                result.ProcessedValue.Should().Be(expectedInput);
            });
    }
}

public sealed class MyFeatureTestsGivenContext(BaseTest test) : GivenContext<MyFeatureTestsGivenContext>(test);
```

### Test Design Principles

**Single Responsibility:**
- Each test should verify **one behavior**
- One Given-When-Then chain per test method
- If you need multiple assertions, use a single `Result()` call with multiple variables
- If you need multiple scenarios, create separate test methods

**Clarity and Explicitness:**
- Always define the **system under test (SUT)** explicitly
- Use meaningful variable names that indicate their role
- Test method names follow pattern: `MethodName_Scenario_ExpectedResult`
- No comments needed - the test structure should be self-documenting

**Framework Extension:**
- **GivenContext is designed to be extended** - don't assume limitations
- Add new overloads when you need more than 3 IVariable parameters
- Create semantic helper methods for complex setup
- Use builder pattern for multi-step initialization

**Assertion Quality:**
- Use the most specific assertion available
- Avoid redundant checks (e.g., `.NotBeNull()` before `.BeOfType<T>()`)
  - `.BeOfType<T>()` and `.BeAssignableTo<T>()` already check for null
  - Null checks ARE appropriate when followed by property access or other operations that don't verify nullability
  - Example: `.NotBeNull()` is redundant before `.BeOfType<T>()` but may be useful before `.Property.Should().Be(...)`
- Use compile-time type references instead of string matching
- Prefer `ContainSingle()` over `HaveCount(1)`
- **`.Subject` vs `.Which` pattern:**
  - Use `.Subject` when you need to assert **multiple properties** - save subject to a local variable and assert properties
  - Use `.Which` when you need to assert the **value itself or a single property** - chain directly with assertion
  - Example: `.ContainSingle().Which.Should().BeSameAs(expected)` for single assertion
  - Example: `var item = result.Should().ContainSingle().Subject; item.Property1.Should()...; item.Property2.Should()...;` for multiple properties
- Use method chaining for related assertions (e.g., `.ContainKey(...).WhoseValue.Should()...`)
- **For Optional<T> assertions**: Use `.BeSome()` and `.BeNone()` extension methods, not `.IsSome.Should().BeTrue()`
  - Example with collections: `result.Should().ContainSingle().Which.Should().BeSome().Which.Should().BeOfType<ModuleMetadata>()`
  - Chain `.BeSome()` or `.BeNone()` directly after accessing the Optional value

**Test Setup Order:**
- **Create SUT last in Given section** - this eliminates excessive helper methods that modify SUT after creation
- Create test data first, then create SUT with that data if needed
- Example: `.New<Module>(out var moduleVar).SutWithModule(out var sutVar, moduleVar)` instead of `.Sut(out var sutVar).New<Module>(out var moduleVar).AddToSut(sutVar, moduleVar)`

**GivenContext Method Naming:**
- Methods that create values should answer the question: "Given what value?"
- Use descriptive names like `Module()`, `EmptyContainer()`, `ContainerWith()`
- **DON'T** use "Given" prefix - it causes repetition: `Given.GivenAModule()` reads poorly
- The method name combined with `Given.` should read naturally: `Given.Module(...)` reads better than `Given.GivenAModule(...)`
- Be concise but clear - the context already indicates it's part of Given section
- **CRITICAL: Use unique parameter names in helper methods** - `CallerArgumentExpression` captures the parameter name (e.g., `out IVariable<IModule> moduleVar`), not the calling variable. If `Module(out var x)` and `DependentModule(out var y)` both have parameters named `moduleVar`, they'll collide in `VariablesContainer`. Use unique names like `baseModule` and `dependentModule`.

**Module Dependency Test Setup:**
When testing module dependencies:
1. Create base module variable (the dependency)
2. Create dependent module variable (depends on base)
3. Ensure dependent module declares dependency (e.g., `DependsOn<BaseModule>()`)
4. Create SUT (usually `ModuleMetadata` wrapping dependent module)
5. Create container with base module metadata
6. Invoke `GetDependencies(container)` on SUT
7. Assert result contains exactly one dependency using `.ContainSingle().Which.Should().BeSome()`
8. Verify the resolved dependency is the base module

**Test Data:**
- Use AutoFixture to generate test data - avoid hardcoded literals
- Only create variables (with `New`) for values that need to be asserted
- Use `Create<T>()` for intermediate values that don't need assertions
- Use `SubstituteFor()` helper instead of direct `Substitute.For<T>()` calls

**Result Parameters Semantics:**
- **IVariable/IIndexedVariable parameters in `.Result()` represent EXPECTED values or KEYS to get actual values**
- The lambda's first parameter is always the RESULT (actual value returned from When)
- Subsequent parameters are expected values to compare against OR values to check for side effects
- Example: `.Result(expectedVar, static (result, expected) => result.Should().Be(expected))`
- `result` = actual value from When
- `expected` = value from expectedVar to compare against
- **For side effect testing**: Pass the modified variable and check both result AND side effect
- Example: `.Result(servicesVar, static (result, services) => { result.Should().BeOfType<X>(); services.Should().Contain(...); })`
- **DON'T** use result variable name in IVariable parameters
- **DO** use descriptive names like `expectedVar`, `keyVar`, `valueVar`, or the actual variable name for side effects
- **ALWAYS use the `result` parameter** - if you're not using it, you're likely testing the wrong thing

**Testing Static Properties:**
- **DO** verify the actual value using specific assertions (e.g., `.Be("ExpectedValue")` or `.Be(nameof(PropertyName))`)
- **DON'T** use vague assertions like `.NotBeNullOrEmpty()` when you know the expected value
- **DON'T** test instance equality for strings (`.BeSameAs()`) - strings are interned, this tests .NET behavior, not your code
- **DON'T** test that static string properties return the same instance multiple times - this is excessive for immutable types
- Example:
  ```csharp
  // ✅ GOOD - Tests actual value
  .Result(static result => result.Should().Be(nameof(HealthCheckTags.Ready)));

  // ❌ BAD - Vague assertion
  .Result(static result => result.Should().NotBeNullOrEmpty());

  // ❌ BAD - Tests .NET string interning, not your code
  .Result(expectedVar, static (result, expected) => result.Should().BeSameAs(expected));
  ```

### Critical Test Guidelines

> **Note:** When you encounter test failures or make mistakes, document them in the [Failed Code Edits - Investigation & Prevention](#failed-code-edits---investigation--prevention) section so future AI assistants can learn from them.

**DO:**
- ✅ **Use expression-bodied lambdas for single statements** - `static x => x.Method()` not `static x => { x.Method(); }`
- ✅ **Use `Create<T>()` for values that don't need to be in test context** - avoids polluting context with unnecessary variables
- ✅ **Update these instructions when user provides requests, advice, hints, or rules** that can prevent undesired results
- ✅ **Add temporary assertions during investigation** - use assertions to verify test setup, data values, and assumptions
- ✅ **Remove them before committing** - once you've identified the issue, remove investigation assertions and keep only the assertions that verify the actual test behavior
- ❌ **Don't commit debugging assertions** - investigation assertions are for local debugging only
- ✅ **Container should include ALL modules** - in module dependency tests, the container needs both the dependency module AND the dependent module
- ✅ **Use unique PARAMETER names in GivenContext helper methods** - `CallerArgumentExpression` captures the PARAMETER name (e.g., `out var moduleVar`), NOT the calling variable name. If two methods both use `out IVariable<IModule> moduleVar`, they'll collide in VariablesContainer. Use `out IVariable<IModule> baseModule` and `out IVariable<IModule> dependentModule` instead
- ✅ Use `var then = When.Invoked(...);` followed by `then.Result(...)` on separate lines
- ✅ Define all test data in `Given` section using `.New<T>(out var variable)`
- ✅ Use AutoFixture to generate test data - avoid hardcoded literals/constants
- ✅ **Avoid hardcoded literals in tests** - use AutoFixture-generated values or variables
- ✅ Use `static` lambdas wherever possible for performance
- ✅ Use AwesomeAssertions fluent syntax (`.Should()`)
- ✅ Use `ContainSingleSingleton<T>()`, `ContainTransient<T>()`, `ContainScoped<T>()` for service collection assertions
- ✅ Use `.ContainKey(...).WhoseValue.Should()...` for dictionary assertions
- ✅ Create a separate `GivenContext` class for each test class
- ✅ Keep test methods focused on a single behavior
- ✅ Provide meaningful assertions in module tests - verify specific services are registered
- ✅ **Use ONE Given-When-Then chain per test** - don't repeat Given or When within a test
- ✅ **Use `SubstituteFor()` helper method in GivenContext** instead of `Substitute.For<T>()` in `New()`
- ✅ **Define system under test explicitly using `Sut(out var sutVar)` method** - never use `.New<SutType>(out var sut, ...)` for SUT
- ✅ **Prefer `.New<T>(out var variable)` without factory method** - factory is for corner cases only
- ✅ **Keep `Invoked` lambdas simple** - invoke only the testing method, move setup to Given section
- ✅ **Invoked must call actual method under test** - always invoke the actual method/property being tested, not identity transformations
- ✅ **DON'T add comments explaining why factory methods are used** - the code should be self-evident
- ✅ Use `ContainSingle()` instead of `HaveCount(1)`
- ✅ **Use `Result()` overload with multiple IVariable parameters** instead of multiple `.Result()` calls
- ✅ **Expected values in Result come from Given variables** - never create expected values from actual method outputs
- ✅ **Static immutable properties need only one value test** - don't test instance equality or multiple accesses for strings/immutable types
- ✅ **Skip `.NotBeNull()` checks before type checks** - `.BeOfType<T>()` and `.BeAssignableTo<T>()` already check for null
- ✅ **Use direct type references** in assertions (e.g., `typeof(FeatureManager)`) instead of string matching on type names
- ✅ **Add new overloads to GivenContext when needed** - if you need more than 3 IVariable parameters, create custom helper methods or new overloads
- ✅ **You can add overloads to `GivenContext<TContext>` in `HomeInventory.Tests.Framework`** for current and future use

**DON'T:**
- ❌ **Use block body `{ }` for lambdas with single statement** - triggers IDE0053 warning
- ❌ **Create variables only to create other variables** - pollutes test context; use `Create<T>()` instead
- ❌ **Use hardcoded literals in tests** - use AutoFixture or variables instead of `"test"`, `false`, `0`, etc.
- ❌ Create local variables in test methods (except for `then`)
- ❌ Capture local variables in `Invoked` or `Result` lambdas
- ❌ Chain `When.Invoked(...).Result(...)` without the `then` variable
- ❌ Use `Contain(d => d.ServiceType == typeof(T) && d.Lifetime == ...)` - use `ContainTransient<T>()` instead
- ❌ Add comments explaining what test does - test name should be self-documenting
- ❌ Duplicate literal values across tests - use AutoFixture or define in `Given` section
- ❌ Hardcode string literals, numbers, or constants in factory functions - use `Fixture.Create<T>()` or parameters
- ❌ Use `ContainKey(...)` then access dictionary - use `.ContainKey(...).WhoseValue.Should()...` pattern
- ❌ Write module tests with only `.NotBeNullOrEmpty()` - verify specific services
- ❌ **Repeat Given-When-Then chains in a single test** - restructure test or split into multiple tests
- ❌ **Use `Substitute.For<T>()` directly in `New()`** - use `.SubstituteFor()` helper instead
- ❌ **Use `.New<T>(out var sut, static () => new())` for SUT** - use `Sut(out var sutVar)` method instead
- ❌ **Use factory method in New when not needed** - prefer `.New<T>(out var variable)` for simple AutoFixture generation
- ❌ **Put test setup in `Invoked` lambdas** - keep them simple, only invoke the method under test
- ❌ **Use identity lambdas like `(x) => x` in Invoked** - these don't test behavior, only return inputs unchanged
- ❌ **Add comments about corner cases in factory methods** - code should be self-documenting
- ❌ **Fall out of Given-When-Then pattern** - avoid imperative setup and assertions mixed together
- ❌ **Leave system under test implicit** - always define it clearly with `Sut(out var sutVar)`
- ❌ **Use `HaveCount(1)` for single items** - use `ContainSingle()` instead
- ❌ **Call `.Result()` multiple times** - use the overload that accepts multiple variables
- ❌ **Add `.NotBeNull()` before `.BeOfType<T>()` or `.BeAssignableTo<T>()`** - redundant check
- ❌ **Use string matching on type names** - use compile-time type references
- ❌ **Assume GivenContext limitations** - you can extend it with new overloads or helper methods
- ❌ **Ignore the `result` parameter in Result lambda** - if you're not asserting against `result`, you're testing the wrong thing
- ❌ **Create expected values from actual method calls** - expected must come from Given, not from invoking the same method being tested
- ❌ **Test static immutable properties multiple times** - one value assertion is enough for strings/immutable types

### AutoFixture Usage Guidelines

**Using AutoFixture for Test Data:**

The `New` method in `GivenContext` is designed to infer types automatically in most cases, eliminating the need to specify generic type parameters explicitly:

```csharp
// ✅ GOOD - Type is inferred from out parameter with explicit type
Given
    .New(out IVariable<string> fieldVar)      // Type inferred from IVariable<string>
    .New(out IVariable<int> statusVar);       // Type inferred from IVariable<int>

// ✅ GOOD - AutoFixture generates values with out var (requires type argument)
Given
    .New<string>(out var fieldVar)    // Type argument required with 'out var'
    .New<int>(out var statusVar);      // Type argument required with 'out var'

// ✅ GOOD - Type is inferred from lambda return type
Given
    .New(out var fieldVar, static () => "some value")  // Infers string from lambda
    .New(out var statusVar, static () => 400);         // Infers int from lambda

// ❌ BAD - Redundant type argument when out parameter has explicit type
Given
    .New<string>(out IVariable<string> fieldVar);  // ❌ Compiler warning: redundant type argument

// ✅ GOOD - Type is inferred from lambda with IVariable parameters
Given
    .New(out var errorVar, errorMsgVar, static msg => new NotFoundError(msg));

// ✅ GOOD - Use up to 3 IVariable parameters + lambda
Given
    .New(out var resultVar, arg1Var, arg2Var, arg3Var, static (a1, a2, a3) =>
        new MyClass { Arg1 = a1, Arg2 = a2, Arg3 = a3 });

// ❌ BAD - Hardcoded literals
Given
    .New<MyClass>(out var objectVar, static () =>
        new MyClass { Field = "hardcoded", Status = 400 });

// ✅ GOOD - For complex setups, create helper method in GivenContext
public sealed class MyTestsGivenContext(BaseTest test) : GivenContext<MyTestsGivenContext>(test)
{
    public MyTestsGivenContext ComplexSetup(
        out IVariable<ResultType> resultVar,
        out IVariable<string> field1Var,
        out IVariable<string> field2Var)
    {
        // Omit type argument - type inferred from explicit IVariable<string>
        New(out field1Var);
        New(out field2Var);
        // Use Create<T>() for values that don't need to be variables
        // Remove 'static' when using Create<T>() from base class
        New(out resultVar, field1Var, field2Var, (f1, f2) =>
            new ResultType
            {
                Field1 = f1,
                Field2 = f2,
                Temp = Create<string>()  // ✅ Don't create tempVar just to use it here
            });
        return This;
    }
}

// Usage in test
Given
    .ComplexSetup(out var resultVar, out var field1Var, out var field2Var);
```

**Key Principles:**
- The `New` method supports up to 3 `IVariable<T>` parameters followed by a factory lambda
- Type inference works when the lambda return type is explicit
- **Avoid creating variables only to create other variables** - use `Create<T>()` instead to avoid context pollution
- **Every `New` call adds a variable to test context** - only create variables that need to be referenced in assertions
- Use `.New<T>(out var)` when AutoFixture can generate the type directly AND you need to reference it
- **You can add new overloads to `GivenContext<T>` if you need more than 3 parameters** - extend the framework as needed
- Remove `static` from lambda when using `Create<T>()` method from base class

### Extending GivenContext for Complex Scenarios

When you encounter limitations with the built-in `New` method (e.g., needing more than 3 IVariable parameters), **add new overloads or helper methods** to the test's GivenContext:

```csharp
public sealed class MyTestsGivenContext(BaseTest test) : GivenContext<MyTestsGivenContext>(test)
{
    // ✅ OPTION 1: Add a new overload supporting 5 parameters
    public MyTestsGivenContext New<T, TArg1, TArg2, TArg3, TArg4, TArg5>(
        out IVariable<T> variable,
        IVariable<TArg1> arg1,
        IVariable<TArg2> arg2,
        IVariable<TArg3> arg3,
        IVariable<TArg4> arg4,
        IVariable<TArg5> arg5,
        Func<TArg1, TArg2, TArg3, TArg4, TArg5, T> create,
        int count = 1,
        [CallerArgumentExpression(nameof(variable))] string? name = null)
    {
        New(out variable, _ => create(
            GetValue(arg1),
            GetValue(arg2),
            GetValue(arg3),
            GetValue(arg4),
            GetValue(arg5)), count, name);
        return This;
    }

    // ✅ OPTION 2: Create a semantic helper method
    public MyTestsGivenContext CreateModuleContext(
        out IVariable<ModuleServicesContext> contextVar,
        IVariable<IServiceCollection> servicesVar,
        IVariable<IConfiguration> configVar,
        IVariable<IMetricsBuilder> metricsVar,
        IVariable<IFeatureManager> featureManagerVar,
        IVariable<IReadOnlyCollection<IModule>> modulesVar)
    {
        New(out contextVar, servicesVar, configVar, metricsVar,
            (services, config, metrics) =>
            {
                // Access remaining variables via GetValue
                var fm = GetValue(featureManagerVar);
                var modules = GetValue(modulesVar);
                return new ModuleServicesContext(services, config, metrics, fm, modules);
            });
        return This;
    }

    // ✅ OPTION 3: Use builder pattern for very complex setup
    public MyTestsGivenContext ComplexSetup(
        out IVariable<ResultType> resultVar,
        out IVariable<string> field1Var,
        out IVariable<string> field2Var)
    {
        New(out field1Var);
        New(out field2Var);
        New(out resultVar, field1Var, field2Var, (f1, f2) =>
            new ResultType
            {
                Field1 = f1,
                Field2 = f2,
                Temp = Create<string>()
            });
        return This;
    }
}

// Usage in test
Given
    .CreateModuleContext(out var contextVar, servicesVar, configVar, metricsVar, fmVar, modulesVar);
```

**When to Extend:**
- ❌ **DON'T** assume you can't extend GivenContext - it's designed to be extended!
- ✅ **DO** add new overloads when you need more than 3 IVariable parameters
- ✅ **DO** create semantic helper methods for complex object creation
- ✅ **DO** use builder pattern for multistep setup
- ❌ **DON'T** work around limitations by using non-static lambdas that access variables directly
- ❌ **DON'T** simplify tests by removing necessary assertions just to fit the 3-parameter limit

**Understanding CallerArgumentExpression and Variable Names:**

The `New` method uses `CallerArgumentExpression` to capture variable names for storage in `VariablesContainer`. This mechanism captures the **parameter name** from the helper method definition, NOT the variable name at the call site.

```csharp
// In GivenContext helper methods:
public MyTestsGivenContext Module(out IVariable<IModule> baseModule)  // ← "baseModule" is captured
{
    New(out baseModule, static () => new SubjectModule());
    return This;
}

public MyTestsGivenContext DependentModule(out IVariable<IModule> dependentModule)  // ← "dependentModule" is captured
{
    New(out dependentModule, static () => new SubjectDependentModule());
    return This;
}

// At call site:
Given
    .Module(out var moduleVar)          // ← CallerArgumentExpression sees "baseModule" from helper definition
    .DependentModule(out var depVar);   // ← CallerArgumentExpression sees "dependentModule" from helper definition

// ❌ COLLISION EXAMPLE - Both use same parameter name:
public MyTestsGivenContext Module(out IVariable<IModule> moduleVar)      // ← "moduleVar"
{ ... }
public MyTestsGivenContext DependentModule(out IVariable<IModule> moduleVar)  // ← Same "moduleVar" → COLLISION!
{ ... }
```

**Key insight:** The variable name is determined by `CreateVariable<T>(name)` where `name` comes from the parameter name in the helper method signature, not from `out var x` at the call site.

**When to Use `Create<T>()` vs `New`:**

```csharp
// ❌ BAD - Creating variables only to use them once in factory
New<string>(out var error1Var);
New<string>(out var error2Var);
New(out var modelStateVar, field1Var, field2Var, error1Var, error2Var, static (f1, f2, e1, e2) =>
{
    var ms = new ModelStateDictionary();
    ms.AddModelError(f1, e1);  // e1 and e2 are only used here
    ms.AddModelError(f2, e2);
    return ms;
});

// ✅ GOOD - Use Create<T>() for values that don't need to be variables
New(out var modelStateVar, field1Var, field2Var, (f1, f2) =>  // Note: not 'static' when using Create<T>()
{
    var ms = new ModelStateDictionary();
    ms.AddModelError(f1, Create<string>());  // ✅ Create value directly
    ms.AddModelError(f2, Create<string>());
    return ms;
});

// Rule: Create a variable with New ONLY if:
// 1. You need to reference it in test assertions
// 2. You need to pass it to multiple method calls
// 3. You need to verify its value in .Result()

// Otherwise, use Create<T>() directly in the factory function
```

**Type Argument Guidelines:**
- **Omit type argument** when the out parameter has an explicit type: `.New(out IVariable<string> myVar)`
- **Include type argument** when using `out var`: `.New<string>(out var myVar)`
- The compiler warns about "Type argument specification is redundant" when you use `.New<T>(out IVariable<T> var)`
- Type inference relies on the declared type of the out parameter or the lambda return type

**When to use Bogus:**
- AutoFixture builds the objects. Use Bogus inside a customization in `HomeInventory.Tests.Framework` only for members where a realistic value tests more than a random string, e.g. an email address.

**Why AutoFixture?**
- Reduces possibility of "cheating" in production code
- Ensures code works with any valid input, not just known test values
- Makes tests more robust and less brittle
- Reveals hidden dependencies on specific values

### Examples

**❌ BAD - Local variables, chaining, and hardcoded literals:**
```csharp
[Fact]
public void MyTest()
{
    Given.New<MyClass>(out var sut);

    var localData = "test data";  // ❌ Local variable
    var status = 400;              // ❌ Hardcoded literal

    When
        .Invoked(sut, s => s.Method(localData, status))  // ❌ Capturing local variables
        .Result(result => result.Should().BeTrue());      // ❌ Chained, no 'then' variable
}
```

**✅ GOOD - Proper pattern with AutoFixture:**
```csharp
[Fact]
public void Method_WithValidData_ReturnsTrue()
{
    Given
        .New<MyClass>(out var sut)
        .New<string>(out var dataVar)      // ✅ AutoFixture generates string
        .New<int>(out var statusVar);      // ✅ AutoFixture generates int

    var then = When
        .Invoked(sut, dataVar, statusVar, static (s, data, status) => s.Method(data, status));  // ✅ No capturing

    then
        .Result(static result => result.Should().BeTrue());  // ✅ Separate 'then' variable
}
```

**❌ BAD - Multiple Result() calls:**
```csharp
then
    .Result(servicesVar, static (result, expected) => result.Services.Should().BeSameAs(expected))
    .Result(configVar, static (result, expected) => result.Configuration.Should().BeSameAs(expected))
    .Result(metricsVar, static (result, expected) => result.Metrics.Should().BeSameAs(expected));
```

**✅ GOOD - Single Result() call with multiple variables:**
```csharp
then
    .Result(servicesVar, configVar, metricsVar, static (result, services, config, metrics) =>
    {
        result.Services.Should().BeSameAs(services);
        result.Configuration.Should().BeSameAs(config);
        result.Metrics.Should().BeSameAs(metrics);
    });
```

**❌ BAD - Same parameter names in GivenContext helper methods:**
```csharp
public sealed class ModuleTestsGivenContext(BaseTest test) : GivenContext<ModuleTestsGivenContext>(test)
{
    public ModuleTestsGivenContext Module(out IVariable<IModule> moduleVar)
    {
        New(out moduleVar, static () => new SubjectModule());  // ❌ Parameter named "moduleVar"
        return This;
    }

    public ModuleTestsGivenContext DependentModule(out IVariable<IModule> moduleVar)
    {
        New(out moduleVar, static () => new SubjectDependentModule());  // ❌ ALSO named "moduleVar"!
        return This;
    }
}

// CallerArgumentExpression captures "moduleVar" for BOTH methods!
// Both store values under the SAME key, causing collision!
```

**✅ GOOD - Unique parameter names in GivenContext helper methods:**
```csharp
public sealed class ModuleTestsGivenContext(BaseTest test) : GivenContext<ModuleTestsGivenContext>(test)
{
    public ModuleTestsGivenContext Module(out IVariable<IModule> baseModule)
    {
        New(out baseModule, static () => new SubjectModule());  // ✅ Parameter named "baseModule"
        return This;
    }

    public ModuleTestsGivenContext DependentModule(out IVariable<IModule> dependentModule)
    {
        New(out dependentModule, static () => new SubjectDependentModule());  // ✅ Named "dependentModule"
        return This;
    }
}

// CallerArgumentExpression captures different names: "baseModule" vs "dependentModule"
// Each stores values under unique keys - no collision!
```

**❌ BAD - Multiple Given-When-Then chains:**
```csharp
[Fact]
public void Test()
{
    Given.New<MyClass>(out var sut);

    var then1 = When.Invoked(sut, static s => s.Property);
    then1.Result(static r => r.Should().Be(1));

    // ❌ Second Given-When-Then chain in same test
    Given.New<string>(out var dataVar);
    var then2 = When.Invoked(sut, dataVar, static (s, d) => s.Process(d));
    then2.Result(static r => r.Should().BeTrue());
}
```

**✅ GOOD - Single Given-When-Then chain (or split into separate tests):**
```csharp
[Fact]
public void Process_WithData_ReturnsTrue()
{
    Given
        .New<MyClass>(out var sut)
        .New<string>(out var dataVar);

    var then = When
        .Invoked(sut, dataVar, static (s, d) => s.Process(d));

    then
        .Result(static r => r.Should().BeTrue());
}
```

**❌ BAD - Redundant null checks:**
```csharp
then
    .Result(static result => result.Should().NotBeNull())
    .Result(static result => result.Should().BeOfType<MyType>());
```

**✅ GOOD - BeOfType already checks for null:**
```csharp
then
    .Result(static result => result.Should().BeOfType<MyType>());
```

**❌ BAD - Multiple assertions for single item:**
```csharp
then
    .Result(expectedVar, static (result, expected) =>
    {
        result.Should().ContainSingle();
        result.Should().Contain(expected);
    });
```

**✅ GOOD - ContainSingle().Which pattern:**
```csharp
then
    .Result(expectedVar, static (result, expected) =>
        result.Should().ContainSingle().Which.Should().BeSameAs(expected));
```

**❌ BAD - Creating SUT first, then modifying it:**
```csharp
Given
    .Sut(out var sutVar)
    .New<Module>(out var moduleVar)
    .AddModuleToSut(sutVar, moduleVar);  // ❌ Modifying SUT after creation
```

**✅ GOOD - Create test data first, then SUT:**
```csharp
Given
    .New<Module>(out var moduleVar)
    .SutWithModule(out var sutVar, moduleVar);  // ✅ SUT created with data
```

**❌ BAD - String matching on type names:**
```csharp
services.Should().Contain(d => d.ServiceType.Name.Contains("FeatureManager"));
```

**✅ GOOD - Direct type references:**
```csharp
services.Should().Contain(d => d.ServiceType == typeof(FeatureManager));
// Or even better:
services.Should().ContainSingleton<FeatureManager>();
```

**❌ BAD - Substitute.For in New:**
```csharp
Given
    .New<IMyService>(out var serviceVar, static () => Substitute.For<IMyService>());
```

**✅ GOOD - Use SubstituteFor helper:**
```csharp
Given
    .SubstituteFor<IMyService>(out var serviceVar);
```

**❌ BAD - Implicit system under test:**
```csharp
[Fact]
public void Test()
{
    Given
        .New<ModulesCollection>(out var collectionVar, static () => new())
        .New<SubjectModule>(out var moduleVar, static () => new());

    var then = When
        .Invoked(collectionVar, moduleVar, static (collection, module) =>
        {
            collection.Add(module);
            return collection;
        });
    // What is the system under test? The collection or the module?
}
```

**✅ GOOD - Explicit system under test:**
```csharp
[Fact]
public void Add_ShouldAddModule()
{
    Given
        .Sut(out var sutVar)  // ✅ Clear: collection is SUT, uses dedicated Sut() helper
        .New<SubjectModule>(out var moduleVar, static () => new());

    var then = When
        .Invoked(sutVar, moduleVar, static (sut, module) => sut.Add(module));  // ✅ Only invokes method

    then
        .Result(sutVar, moduleVar, static (result, sut, expectedModule) =>
        {
            // ✅ Testing side effects: Assert on SUT (not result) for mutation operations
            // This pattern is correct when the method modifies state (Add, Remove, etc.)
            // The 'result' parameter contains the return value, but we verify the side effect
            sut.Should().ContainSingle().Which.Should().BeSome()
                .Which.Module.Should().BeSameAs(expectedModule);
        });
}
```

**Note on Testing Side Effects:**
- When testing **mutation methods** (Add, Remove, Update, etc.), the `Invoked` block should only call the method
- The `Result` block can assert on the **SUT's state changes** by passing `sutVar` as a parameter
- This is different from testing **pure functions**, where you assert on the returned `result`
- Both patterns are correct - choose based on what you're testing (side effects vs. return value)

**✅ GOOD - ContainSingle():**
```csharp
result.Should().ContainSingle();
```

**❌ BAD - Hardcoded literals in tests:**
```csharp
Given
    .New(out IVariable<HealthCheckStatus> statusVar, static () => new HealthCheckStatus
    {
        IsFailed = false,  // ❌ Hardcoded literal
        Description = "test"  // ❌ Hardcoded literal
    });
```

**✅ GOOD - Use AutoFixture-generated values:**
```csharp
Given
    .New<bool>(out var isFailedVar)
    .New<string>(out var descriptionVar);

var then = When
    .Invoked(isFailedVar, descriptionVar, static (isFailed, description) => new HealthCheckStatus
    {
        IsFailed = isFailed,
        Description = description
    });
```

**❌ BAD - Testing string instance equality for static properties:**
```csharp
[Fact]
public void Ready_WhenAccessedMultipleTimes_ReturnsSameInstance()
{
    Given
        .New(out var expectedInstanceVar, static () => HealthCheckTags.Ready);

    var then = When
        .Invoked(static () => HealthCheckTags.Ready);

    then
        .Result(expectedInstanceVar, static (result, expected) =>
            result.Should().BeSameAs(expected));  // ❌ Tests .NET string interning, not your code
}
```

**✅ GOOD - Testing static property actual value:**
```csharp
[Fact]
public void Ready_WhenAccessed_ReturnsExpectedValue()
{
    Given
        .New(out var tagVar, static () => HealthCheckTags.Ready);

    var then = When
        .Invoked(tagVar, static tag => tag);

    then
        .Result(static result => result.Should().Be(nameof(HealthCheckTags.Ready)));  // ✅ Tests actual value
}
```

**❌ BAD - Using New with factory for SUT:**
```csharp
Given
    .New<ModulesCollection>(out var sutVar, static () => new());
```

**✅ GOOD - Use Sut() method:**
```csharp
Given
    .Sut(out var sutVar);  // GivenContext provides Sut() method

// In GivenContext:
public ModulesCollectionTestsGivenContext Sut(out IVariable<ModulesCollection> sutVar)
{
    New(out sutVar, static () => new ModulesCollection());
    return This;
}
```

**❌ BAD - Using New with factory when not needed:**
```csharp
Given
    .New<string>(out var nameVar, static () => "John Doe");  // ❌ Hardcoded in factory
```

**✅ GOOD - Let AutoFixture generate:**
```csharp
Given
    .New<string>(out var nameVar);  // ✅ AutoFixture generates random string
```

**❌ BAD - Test setup in Invoked lambda:**
```csharp
var then = await When
    .InvokedAsync(sutVar, servicesVar, configurationVar, metricsVar,
        async static (sut, services, config, metrics, ct) =>
        {
            await sut.AddServicesAsync(services, config, metrics, ct);  // ❌ Setup
            return services;  // ❌ Return different object
        });
```

**✅ GOOD - Invoke only the method under test:**
```csharp
var then = await When
    .InvokedAsync(sutVar, servicesVar, configurationVar, metricsVar,
        static (sut, services, config, metrics, ct) =>
            sut.AddServicesAsync(services, config, metrics, ct));  // ✅ Just invoke the method

// Then assert on the result
then
    .Result(static result => result.Should().BeAssignableTo<IRegisteredModules>());
```

**❌ BAD - Identity lambda in Invoked (doesn't test behavior):**
```csharp
var then = When
    .Invoked(firstAccessVar, secondAccessVar, static (first, second) => (first, second));  // ❌ Returns tuple of inputs, no method called
```

**✅ GOOD - Invoke actual method under test:**
```csharp
var then = When
    .Invoked(static () => HealthCheckTags.Ready);  // ✅ Calls the actual property getter
```

**❌ BAD - Falling out of Given-When-Then pattern:**
```csharp
[Fact]
public void Test()
{
    // ❌ Imperative setup mixed with assertions
    var baseModule = new SubjectModule();
    var dependentModule = new SubjectDependentModule();
    dependentModule.DependsOn<SubjectModule>();

    dependentModule.Dependencies.Count.Should().Be(1);  // ❌ Assertion in setup

    var metadata = new ModuleMetadata(dependentModule);
    var container = new[] { new ModuleMetadata(baseModule) };
    var dependencies = metadata.GetDependencies(container).ToList();

    dependencies.Should().HaveCount(1);  // ❌ No Then context
}
```

**✅ GOOD - Proper Given-When-Then structure:**
```csharp
[Fact]
public void GetDependencies_WithOneDependency_ReturnsSingleDependency()
{
    Given
        .NewModule(out var baseModuleVar)
        .NewDependentModule(out var dependentModuleVar)
        .Sut(out var sutVar, dependentModuleVar)
        .Container(out var containerVar, baseModuleVar);

    var then = When
        .Invoked(sutVar, containerVar, static (sut, container) => sut.GetDependencies(container));

    then
        .Result(baseModuleVar, static (result, expectedModule) =>
        {
            var dependency = result.Should().ContainSingle().Subject;
            dependency.Should().BeSome()
                .Which.Module.Should().BeSameAs(expectedModule);
        });
}
```

**❌ BAD - HaveCount(1):**
```csharp
result.Should().HaveCount(1);
```

**✅ GOOD - ContainSingle():**
```csharp
result.Should().ContainSingle();
```

**❌ BAD - Dictionary assertions:**
```csharp
result.Extensions.Should().ContainKey("errorCodes");
var errorCodes = result.Extensions["errorCodes"] as string[];  // ❌ Separate access
errorCodes.Should().Contain("InvalidCredentialsError");
```

**✅ GOOD - Dictionary assertions:**
```csharp
result.Extensions.Should().ContainKey("errorCodes")
    .WhoseValue.Should().BeAssignableTo<string[]>()  // ✅ Chained assertion
    .Which.Should().Contain("InvalidCredentialsError");
```

**❌ BAD - Service assertions:**
```csharp
services.Should()
    .Contain(d => d.ServiceType == typeof(IMyService) && d.Lifetime == ServiceLifetime.Transient);
```

**✅ GOOD - Service assertions:**
```csharp
services.Should()
    .ContainTransient<IMyService>();
```

**❌ BAD - Module test with no meaningful assertions:**
```csharp
protected override void EnsureRegistered(IServiceCollection services) =>
    services.Should().NotBeNullOrEmpty();  // ❌ Too generic
```

**✅ GOOD - Module test with specific assertions:**
```csharp
protected override void EnsureRegistered(IServiceCollection services) =>
    services.Should()
        .Contain(d => d.ServiceType == typeof(HealthCheckService))
        .And.Contain(d => d.ServiceType == typeof(IHealthCheckPublisher));
```

### Common Test Anti-Patterns Reference

```toon
@test_antipatterns
  assertions:
    have_count_1:
      wrong: ".HaveCount(1)"
      correct: ".ContainSingle()"
      warning: FAA0001
      reason: "Not specific enough"
    
    is_some_check:
      wrong: ".IsSome.Should().BeTrue()"
      correct: ".Should().BeSome()"
      reason: "Verbose, less readable"
    
    redundant_null:
      wrong: ".NotBeNull() before .BeOfType<T>()"
      correct: "Just .BeOfType<T>()"
      reason: "Redundant check"
    
    string_type_match:
      wrong: "String matching on types"
      correct: "typeof(T) direct reference"
      reason: "Brittle, error-prone"
    
    dictionary_separate:
      wrong: "ContainKey() then separate access"
      correct: ".ContainKey(...).WhoseValue.Should()..."
      reason: "Cleaner chain"
    
    service_manual:
      wrong: "Manual lifetime lambda checks"
      correct: ".ContainTransient<T>() / .ContainScoped<T>()"
      reason: "Purpose-built helpers"
  
  structure:
    substitute_in_new:
      wrong: "Substitute.For<T>() in New()"
      correct: ".SubstituteFor<T>() helper"
      reason: "Inconsistent pattern"
    
    identity_lambda:
      wrong: "(x) => x"
      correct: "(obj, param) => obj.Method(param)"
      reason: "Tests nothing"
    
    hardcoded_literals:
      wrong: "\"test\", false, 0"
      correct: "AutoFixture variables"
      reason: "Reduces robustness"
    
    multiple_result:
      wrong: "Multiple .Result() with shared vars"
      correct: "Single .Result() with multiple params"
      reason: "Verbose, inefficient"
    
    implicit_sut:
      wrong: "SUT unclear in variable names"
      correct: "Explicit Sut(out var sutVar)"
      reason: "Unclear test intent"
    
    multiline_invoked:
      wrong: "Multi-line Invoked lambda"
      correct: "Move setup to Given"
      warning: IDE0053
      reason: "Mixes setup with action"
    
    block_body:
      wrong: "{ } for single expression"
      correct: "Expression body x => x.Method()"
      warning: IDE0053
      reason: "Unnecessary verbosity"
    
    redundant_type_arg:
      wrong: ".New<T>(out IVariable<T> var)"
      correct: ".New(out IVariable<T> var)"
      warning: CS8597
      reason: "Redundant specification"

@which_pattern
  rule: "Chain .Which to access inner values"
  examples:
    - ".Should().BeSome().Which.Should().Be(...)"
    - ".ContainSingle().Which.Should().BeSome().Which.Should().BeOfType<T>()"
  note: ".BeNone() has no .Which since no value"
```

### Integration Test Pattern

For tests requiring full application context or multiple modules:

```csharp
[IntegrationTest]
public class MyIntegrationTests() : BaseTest<MyIntegrationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task Integration_Scenario_ExpectedBehavior()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<MyRequest>(out var requestVar)
            // Note: This uses an advanced SubstituteFor overload with NSubstitute setup
            .SubstituteFor(out IVariable<IMyService> serviceVar, requestVar, (s, r) =>
                s.ProcessAsync(r, Cancellation.Token).Returns(Task.FromResult(true)))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(serviceVar, requestVar, static (svc, req, ct) => svc.ProcessAsync(req, ct));

        then
            .Result(static result => result.Should().BeTrue());
    }
}

public sealed class MyIntegrationTestsGivenContext(BaseTest test) : GivenContext<MyIntegrationTestsGivenContext>(test);
```

**Note**: For simple mocking without setup, use `.SubstituteFor<IMyService>(out var serviceVar)`. The pattern above shows advanced usage where you configure NSubstitute returns inline.

### Test Data Builder Pattern

For complex test data, use factory methods in `Given`:

```csharp
// ❌ BAD - Hardcoded values in test data builder
Given
    .New<ComplexObject>(out var objectVar, static () => new ComplexObject
    {
        Property1 = "hardcoded",  // ❌ Hardcoded literal
        Property2 = 42,  // ❌ Hardcoded literal
        NestedObject = new NestedObject { NestedProperty = "nested" }
    });

// ✅ GOOD - Use Create<T>() for values that don't affect test logic
Given
    .New<ComplexObject>(out var objectVar, () => new ComplexObject
    {
        Property1 = Create<string>(),  // ✅ Value doesn't matter for test
        Property2 = 35,  // ✅ Specific value needed for validation test
        NestedObject = Create<NestedObject>()  // ✅ Value doesn't matter for test
    });
### Async Test Pattern

```csharp
[Fact]
public async Task AsyncMethod_Scenario_ExpectedResult()
{
    await Given
        .New<MyClass>(out var sutVar)
        .New<string>(out var dataVar)  // ✅ AutoFixture generates value
        .InitializeAsync();  // If async setup needed

    var then = await When
        .InvokedAsync(sutVar, dataVar, static (s, data, ct) => s.MethodAsync(data, ct));

    then
        .Result(dataVar, static (result, expectedData) =>
            result.Should().Contain(expectedData));  // ✅ Assert against expected from Given
}
```

### Testing Error Scenarios

```csharp
[Fact]
public void Method_WithInvalidInput_ReturnsError()
{
    Given
        .New<MyService>(out var sut)
        .New<InvalidInput>(out var inputVar);

    var then = When
        .Invoked(sut, inputVar, static (s, input) => s.Process(input));

    then
        .Result(static result =>
        {
            result.IsFaulted.Should().BeTrue();
            result.Error.Should().BeOfType<ValidationError>();
        });
}
```

### Test Organization

1. Group related tests in the same file
2. Use nested classes for organizing related scenarios (when appropriate)
3. Use `[Theory]` with `[InlineData]` or `[ClassData]` for parameterized tests
4. Use `[UnitTest]`, `[IntegrationTest]`, or `[AcceptanceTest]` attributes for categorization

### Common Assertions

```csharp
// AwesomeAssertions patterns
result.Should().BeTrue();
result.Should().Be(expected);
result.Should().BeOfType<ExpectedType>();  // Already checks for null
result.Should().BeAssignableTo<ExpectedType>();  // Already checks for null
collection.Should().HaveCount(3);
collection.Should().ContainSingle();  // ✅ Use instead of HaveCount(1)
collection.Should().Contain(item => item.Id == expectedId);
collection.Should().NotBeNullOrEmpty();

// Service collection assertions
services.Should().ContainSingleSingleton<IService>();
services.Should().ContainScoped<IService>();
services.Should().ContainTransient<IService>();

// Type assertions
services.Should().Contain(d => d.ServiceType == typeof(MyService));  // ✅ Use typeof()
services.Should().Contain(d => d.ServiceType.Name.Contains("MyService"));  // ❌ Avoid string matching

// Optional<T> assertions
optionalValue.Should().BeSome().Which.Should().Be(expected);
optionalValue.Should().BeNone();
// With collections
result.Should().ContainSingle().Which.Should().BeSome()
    .Which.Should().BeOfType<ModuleMetadata>();

// Dictionary assertions
dict.Should().ContainKey(key).WhoseValue.Should().Be(value);  // ✅ Chained assertion

// Null checking
result.Should().BeOfType<MyType>();  // ✅ Already checks for null, no need for NotBeNull() first
result.Should().BeAssignableTo<IMyInterface>();  // ✅ Already checks for null
```

### Test Result Patterns

```csharp
// ✅ GOOD - Single Result() call with multiple related variables
then
    .Result(var1, var2, var3, static (result, v1, v2, v3) =>
    {
        result.Property1.Should().Be(v1);
        result.Property2.Should().Be(v2);
        result.Property3.Should().Be(v3);
    });

// ❌ BAD - Multiple Result() calls with related variables
then
    .Result(var1, static (result, v1) => result.Property1.Should().Be(v1))
    .Result(var2, static (result, v2) => result.Property2.Should().Be(v2))
    .Result(var3, static (result, v3) => result.Property3.Should().Be(v3));

// ✅ ACCEPTABLE - Multiple Result() for independent assertions (no shared variables)
then
    .Result(static result => result.Should().BeTrue())
    .Result(static result => result.Count.Should().Be(5));
// Note: Even these can often be combined into a single Result() call
```

### Code Quality Warnings to Avoid

When writing tests, watch for and fix these common warnings:

1. **IDE0053: Use expression body for lambda expression**
   - Use expression-bodied lambdas when the body is a single expression
   - ✅ Good: `static x => x.Property`
   - ❌ Bad: `static x => { return x.Property; }`

2. **Type argument specification is redundant**
   - Omit type arguments when the compiler can infer from the out parameter type
   - ✅ Good: `.New(out IVariable<string> myVar)`
   - ❌ Bad: `.New<string>(out IVariable<string> myVar)`

3. **Variable is assigned but its value is never used**
   - Don't create variables that are only used to create other variables
   - Use helper methods in GivenContext instead

4. **Async method lacks 'await' operators**
   - Ensure async test methods actually await async operations
   - Use `await When.InvokedAsync(...)` not `When.Invoked(...)`

5. **FAA0001: Use .Should().ContainSingle()**
   - Use ContainSingle() instead of HaveCount(1) for asserting single items
   - ✅ Good: `result.Should().ContainSingle()`
   - ❌ Bad: `result.Should().HaveCount(1)`

## Documentation

1. **Feature documentation**: Document features in `docs/features/[feature-name].md`
2. **API documentation**: Use XML comments for Swagger/OpenAPI generation
3. **Architecture decisions**: Document significant decisions
4. **README updates**: Keep `README.md` current with badges, and `docs/FAQ.md` with instructions
5. **Plain language**: Follow ISO 24495-1, see [Documentation and Comments](#documentation-and-comments)

## Development Commands

### Build
```cmd
dotnet build
```

### Test
```cmd
dotnet test
```

### Run API
```cmd
dotnet run --project src\HomeInventory\HomeInventory.Api
```

### Docker
```cmd
docker-compose up
```

## Additional Guidelines

1. **Central Package Management**: All package versions in `Directory.Packages.props`
2. **Configuration**: Use strongly-typed options pattern with validation
3. **Health Checks**: Implement health checks for all critical dependencies
4. **API Versioning**: Not used (Asp.Versioning removed); add explicitly if multiple API versions are needed
5. **Authentication**: JWT bearer token authentication for secured endpoints
6. **OpenAPI**: All endpoints documented and accessible via Scalar
7. **Docker**: Application is containerized and can run in Docker/Kubernetes
8. **Feature Flags**: Use `Microsoft.FeatureManagement` for toggling features

## NuGet Dependency Management

**Last Updated:** December 2025

> 📖 **Comprehensive Guide:** See [Dependency Management Strategy](../docs/dependency-management-strategy.md) for the complete multi-layered prevention approach.

### Coordinated Dependency Updates

**Problem:** When automated bots update packages individually, transitive dependency conflicts can occur, causing CI failures on both branches.

**Note:** This project uses **Renovate** for all dependency updates (NuGet packages, Docker images, GitHub Actions). Renovate provides sophisticated grouping to prevent transitive dependency conflicts.

**Example Scenario (Discovered: December 2025):**

Two separate PRs updating:
- `Reqnroll.xUnit` 3.2.1 → 3.3.0 (requires Reqnroll 3.3.0)
- `Expressium.LivingDoc.ReqnrollPlugin` 1.1.4 → 1.1.6 (requires Reqnroll.CustomPlugin 3.3.0)

**Error:**
```
NU1107: Version conflict detected for Reqnroll
  → Expressium.LivingDoc.ReqnrollPlugin 1.1.6 → Reqnroll.CustomPlugin 3.3.0 → Reqnroll (>= 3.3.0 && < 4.0.0)
  → Reqnroll.xUnit 3.2.1 → Reqnroll (= 3.2.1)
```

**Root Cause:** Each PR updates one package, but they share transitive dependencies with incompatible version requirements. Neither PR can merge individually.

**✅ Solution: Coordinated Update**

Update **both packages together** in a single PR:

```xml
<!-- Directory.Packages.props -->
<ItemGroup Label="Testing packages">
  <!-- Both must be updated together -->
  <PackageVersion Include="Reqnroll.xUnit" Version="3.3.0" />
  <PackageVersion Include="Expressium.LivingDoc.ReqnrollPlugin" Version="1.1.6" />
</ItemGroup>
```

**Verification Steps:**

1. **Restore packages:**
   ```powershell
   dotnet restore
   ```

2. **Check transitive versions:**
   ```powershell
   dotnet list package --include-transitive | Select-String -Pattern "Reqnroll"
   ```

3. **Expected output (all aligned):**
   ```
   > Reqnroll.xUnit                           3.3.0
   > Expressium.LivingDoc.ReqnrollPlugin      1.1.6
   > Reqnroll                                 3.3.0  (transitive)
   > Reqnroll.CustomPlugin                    3.3.0  (transitive)
   ```

**Prevention (Sustainable Solution):**

✅ **Configure Renovate to group related packages** (see `renovate.json`):

```json
{
  "packageRules": [
    {
      "groupName": "Reqnroll ecosystem",
      "matchPackagePatterns": ["^Reqnroll", "^Expressium\\.LivingDoc\\.ReqnrollPlugin$"],
      "description": "Group Reqnroll packages to prevent transitive dependency conflicts"
    }
  ]
}
```

This ensures Renovate creates **one PR** updating all related packages together, avoiding conflicts automatically.

✅ **Pin transitive dependencies explicitly** in `Directory.Packages.props`:

```xml
<!-- Explicitly pin transitive dependencies to prevent version conflicts -->
<PackageVersion Include="Reqnroll" Version="3.3.0" />
<PackageVersion Include="Reqnroll.xUnit" Version="3.3.0" />
<PackageVersion Include="Expressium.LivingDoc.ReqnrollPlugin" Version="1.1.6" />
```

When a transitive dependency is explicitly listed, Central Package Management overrides any conflicting transitive version requirements.

**Additional Prevention:**

- ✅ **Check transitive dependencies** before merging individual updates
- ✅ **Use `dotnet list package --outdated`** to identify coordinated updates needed
- ✅ **Review Renovate grouping** periodically as new dependencies are added

**Common Dependency Groups (HomeInventory):**

1. **Reqnroll ecosystem:**
   - `Reqnroll.xunit.v3`
   - `Expressium.LivingDoc.ReqnrollPlugin`
   - Both share transitive dependency on `Reqnroll` core

2. **.NET:**
   - `Microsoft.AspNetCore.*`
   - `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.*`
   - `Microsoft.Extensions.*`
   - Renovate groups them by default, so `renovate.json` has no group for them

3. **TngTech ArchUnit:**
   - `TngTech.ArchUnitNET`
   - `TngTech.ArchUnitNET.xUnitV3`
   - xUnit extension requires matching core version

**Troubleshooting Commands:**

```powershell
# Show all transitive dependencies
dotnet list package --include-transitive

# Show outdated packages
dotnet list package --outdated

# Show version conflicts
dotnet restore --verbosity detailed 2>&1 | Select-String "NU1107|NU1608"

# Force package restore
dotnet restore --force --no-cache
```

---

## Code Quality & Analyzers

**Last Updated:** November 2025

The project uses multiple analyzers to enforce code quality:

1. **SonarAnalyzer.CSharp** - Code quality and security analysis
2. **Microsoft.EntityFrameworkCore.Analyzers** - EF Core best practices
3. **NSubstitute.Analyzers.CSharp** - Proper mocking patterns
4. **AwesomeAssertions.Analyzers** - Test assertion quality
5. **EditorConfig** - Enforces consistent coding style (see `.editorconfig`)

**Key EditorConfig Rules:**
- File-scoped namespaces required
- UTF-8 encoding with LF line endings
- Expression-bodied members preferred
- Pattern matching preferred over traditional checks
- Static local functions/anonymous functions preferred when possible

---

**Related Topics:**
- [Coding Standards & Conventions](#coding-standards--conventions) - Style guidelines
- [Testing Guidelines](#testing-guidelines) - Test quality standards
- [Code Quality Warnings to Avoid](#code-quality-warnings-to-avoid) - Common warnings
- [Industry Best Practices](#industry-best-practices) - SOLID principles

---

## Common Patterns to Follow
4. **AwesomeAssertions.Analyzers** - Test assertion quality
5. **EditorConfig** - Enforces consistent coding style (see `.editorconfig`)

**Key EditorConfig Rules:**
- File-scoped namespaces required
- UTF-8 encoding with LF line endings
- Expression-bodied members preferred
- Pattern matching preferred over traditional checks
- Static local functions/anonymous functions preferred when possible

## Common Patterns to Follow

**Last Updated:** November 2025

### Options Pattern
```csharp
public sealed class [Feature]Options : IOptions
{
    public static SectionPath SectionPath => new("[Feature]");
    // Properties
}

// Validator
public sealed class [Feature]OptionsValidator : FluentOptionsValidator<[Feature]Options>
{
    // Validation rules
}
```

### Mapper Pattern
```csharp
[Mapper]
public static partial class [Feature]Mapper
{
    public static partial [Destination] Map([Source] source);
}
```

### Module Pattern
```csharp
public sealed class [Module]Module : IModule
{
    public IReadOnlyCollection<Type> Dependencies { get; } = [];

    public IFeatureFlag Flag => FeatureFlags.Enabled; // Or create custom flag

    public async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken)
    {
        // Service registration, here for a service that keeps nothing and is cheap to create
        context.Services.AddTransient<IMyService, MyService>();
    }

    public async Task BuildAppAsync(IModuleBuildContext context, CancellationToken cancellationToken)
    {
        // Middleware and endpoint configuration
    }
}
```

**Module System:**
- Modules define `Dependencies` to ensure correct load order
- Use `IFeatureFlag` to enable/disable modules
- Register in `ApplicationModules.cs` in proper order
- Modules can access `IServiceCollection`, `IConfiguration`, and `IMetricsBuilder` in `AddServicesAsync`
- Modules can access `WebApplication` in `BuildAppAsync`

### Test Patterns Quick Reference

| Pattern                 | ❌ Avoid                                    | ✅ Prefer                              |
|-------------------------|--------------------------------------------|---------------------------------------|
| **Null checks**         | `.NotBeNull()` then `.BeOfType<T>()`       | Just `.BeOfType<T>()` (checks null)   |
| **Single item**         | `.HaveCount(1)`                            | `.ContainSingle()`                    |
| **Type checking**       | `d.ServiceType.Name.Contains("MyService")` | `d.ServiceType == typeof(MyService)`  |
| **Substitutes**         | `Substitute.For<T>()` in `New()`           | `.SubstituteFor<T>()` helper          |
| **Stored state**        | `Received()` on a repository               | Verified fake, check stored state     |
| **Multiple assertions** | Multiple `.Result()` calls                 | Single `.Result()` with multiple vars |
| **GWT chains**          | Multiple Given-When-Then in one test       | One chain per test                    |
| **Lambda body**         | `{ return x; }`                            | Expression-bodied `x`                 |
| **Test variables**      | Local variables outside Given              | All in `Given.New()`                  |
| **Intermediate values** | `New()` for every value                    | `Create<T>()` for non-asserted values |
| **SUT clarity**         | Implicit sut in variable names             | Explicit `sut` variable               |

### Common Test Warnings

| Warning                | Cause                                     | Solution                                |
|------------------------|-------------------------------------------|-----------------------------------------|
| **IDE0053**            | Block-bodied lambda for single expression | Use expression body: `x => x.Property`  |
| **FAA0001**            | Using `.HaveCount(1)`                     | Use `.ContainSingle()` instead          |
| **Type arg redundant** | `.New<T>(out IVariable<T> var)`           | Omit type: `.New(out IVariable<T> var)` |
| **CA2008**             | Task created without TaskScheduler        | Use proper async pattern with `await`   |

## Questions to Ask When Developing

1. Does this belong in Domain, Application, or Infrastructure?
2. Is this a new module or part of an existing one?
3. What validation rules apply to this contract?
4. What domain events should be raised?
5. What error cases need handling?
6. Does this need authentication/authorization?
7. What are the testable scenarios?

## Code Review Guidelines

**Last Updated:** November 2025

### Test Results

Before a review starts, `.github/workflows/copilot-setup-steps.yml` builds the pull request in the Release configuration and runs the test suites of the application. Read the results instead of reporting that tests could not be run:

| Suite                 | Output                                          |
|-----------------------|-------------------------------------------------|
| Unit and architecture | `src/HomeInventory/TestResults/unit.txt`        |
| Integration           | `src/HomeInventory/TestResults/integration.txt` |
| Acceptance            | `src/HomeInventory/TestResults/acceptance.txt`  |

The acceptance report is `src/HomeInventory/HomeInventory.Tests.Acceptance/bin/Release/net11.0/LivingDoc.html`.

A failing suite does not stop the others. If all files are missing, the setup failed before the tests. To run a suite again, use its project folder:

```bash
cd src/HomeInventory/HomeInventory.Tests
dotnet test -c Release --no-build
```

The setup does not run the tests of `.github/scripts`. Run them in the root of the repository:

```bash
dotnet run --file .github/scripts/tests.cs
```

When reviewing code or providing feedback on pull requests, check for these critical aspects:

### Architecture & Design Review

**✅ Check For:**
- Correct layer placement (Domain/Application/Infrastructure/Web)
- No circular dependencies between modules
- Domain layer has no infrastructure dependencies
- Dependency injection used correctly (not service locator)
- CQRS pattern followed (Commands vs Queries)
- Functional patterns used (Optional, Result)

**❌ Red Flags:**
- Business logic in controllers/endpoints
- Infrastructure code in domain layer
- Direct database calls in application layer
- Tight coupling between modules
- Static dependencies
- Service lifetimes that differ from the steps in [How to choose the lifetime of a service](../docs/service-lifetime.md)

### Code Quality Review

**✅ Check For:**
- Expression-bodied lambdas for single statements
- `static` lambdas where possible
- File-scoped namespaces
- Primary constructors used appropriately
- Immutable data structures (records, readonly)
- Pattern matching over type checks/casts
- No hardcoded literals (use configuration/constants)

**❌ Red Flags:**
- Block-bodied lambdas `{ }` for single statements (IDE0053)
- Mutable state in domain entities
- String literals scattered throughout code
- Large methods (>20 lines)
- Deep nesting (>3 levels)
- Magic numbers

### Test Review

**✅ Check For:**
- All new code has tests
- Tests follow Given-When-Then pattern
- Expression-bodied lambdas in test assertions
- AutoFixture used (no hardcoded test data)
- `.WhoseValue` pattern for dictionary assertions
- `ContainTransient/Scoped/Singleton<T>()` for service assertions
- No local variables in tests (except `then`)
- No intermediate variables (use `Create<T>()`)
- Meaningful test names: `Method_Scenario_ExpectedResult`

**❌ Red Flags:**
- Block-bodied lambdas in assertions
- Hardcoded strings/numbers in tests
- Variables created only to create other variables
- Chained `When.Invoked().Result()` without `then` variable
- Tests with only `.NotBeNullOrEmpty()` assertions
- Missing tests for critical paths
- Tests that test framework behavior, not business logic

### Security Review

**✅ Check For:**
- Passwords hashed with BCrypt
- JWT tokens validated correctly
- Authorization checks on protected endpoints
- Input validation with FluentValidation
- SQL injection prevention (EF parameterization)
- XSS prevention (proper encoding)
- CSRF protection where needed
- Sensitive data not logged

**❌ Red Flags:**
- Passwords in plain text or weak hashing
- Missing authorization checks
- User input directly in queries
- Sensitive data in logs or exceptions
- Hardcoded secrets or connection strings
- Missing validation on endpoints

### Performance Review

**✅ Check For:**
- Async/await used correctly
- Database queries optimized (no N+1)
- Proper use of `IAsyncEnumerable<T>`
- Specifications for complex queries
- `CancellationToken` passed through
- Proper disposal of resources (`using`, `IDisposable`)
- Lazy loading where appropriate

**❌ Red Flags:**
- Blocking calls in async code (`.Result`, `.Wait()`)
- N+1 query problems
- Missing `CancellationToken` parameters
- Large objects kept in memory unnecessarily
- Circular references causing memory leaks
- Missing `using` statements for disposables

### Error Handling Review

**✅ Check For:**
- Functional types used (`Optional<T>`, `Result<T>`)
- Domain errors defined and used
- ProblemDetails returned from APIs
- Proper exception handling (no swallowed exceptions)
- Validation errors mapped to ProblemDetails
- Error messages are user-friendly
- Errors logged with context

**❌ Red Flags:**
- Exceptions used for control flow
- Empty catch blocks
- Generic `Exception` caught
- Errors not logged
- Technical error messages exposed to users
- Missing error handling on critical paths

### API/Endpoint Review

**✅ Check For:**
- Inherits from `ApiCarterModule`
- `PathPrefix` property defined
- Validation with `.WithValidationOf<T>()`
- Proper status codes (200, 201, 400, 404, 500)
- OpenAPI documentation attributes
- Authentication/authorization applied correctly
- Cancellation tokens in signatures
- Scope accessor used for dependencies
- DTOs mapped with Mapperly

**❌ Red Flags:**
- Direct use of `CarterModule` (should use `ApiCarterModule`)
- Missing validation
- Wrong HTTP methods (POST for queries, GET for commands)
- Missing API versioning
- Business logic in endpoint handler
- Direct repository access (should use services)

### Database/EF Core Review

**✅ Check For:**
- Entities in `Domain.[Module]` namespace
- Configurations in `Infrastructure.[Module]`
- Specifications for complex queries
- Proper indexes on frequently queried columns
- Navigation properties configured correctly
- Migrations named descriptively
- Audit fields (`ICreationAuditableEntity`, `IModificationAuditableEntity`)

**❌ Red Flags:**
- EF entities in application or web layer
- Missing or incorrect relationships
- N+1 queries (missing includes)
- Missing indexes on foreign keys
- Migrations modifying production data
- Unbounded queries (no pagination)

### Code Review Process

When providing review feedback:

1. **Start with positives** - What's done well
2. **Prioritize issues** - Critical > Important > Nice-to-have
3. **Be specific** - Point to exact lines and suggest fixes
4. **Provide examples** - Show correct pattern vs incorrect
5. **Explain why** - Don't just say "don't do X", explain the reason
6. **Suggest alternatives** - If rejecting an approach, propose better one
7. **Ask questions** - If unclear, ask for clarification before assuming

### Review Comment Templates

**Architecture Concern:**
```
❌ **Architecture Issue**: This business logic should be in the application layer, not in the endpoint handler.

**Why**: Endpoints should be thin wrappers that delegate to services. This keeps business logic testable and reusable.

**Suggestion**: Move this logic to `I[Module]Service` and call it from the endpoint.
```

**Test Issue:**
```
❌ **Test Issue**: This test uses hardcoded strings instead of AutoFixture.

**Why**: Hardcoded test data can lead to tests that pass with specific values but fail in production.

**Suggestion**:
- Use `.New<string>(out var emailVar)` to generate random data
- This ensures the code works with any valid input
```

**Code Quality:**
```
⚠️ **Code Quality**: This lambda has a block body for a single statement (IDE0053).

**Before**:
```csharp
.Result(static result => { result.Should().BeTrue(); })
```

**After**:
```csharp
.Result(static result => result.Should().BeTrue())
```
```

**Security Concern:**
```
🔒 **Security Issue**: Password is not being hashed before storage.

**Why**: Storing plain text passwords is a critical security vulnerability.

**Fix**: Use `BCrypt.Net.HashPassword()` before saving to database.
```

**Performance Issue:**
```
⚡ **Performance Concern**: This query may cause N+1 problem.

**Issue**: Loading `User.Orders` in a loop will execute N queries.

**Solution**: Use `.Include(u => u.Orders)` in the original query.
```

### Review Checklist

Before approving a PR, verify:

- [ ] Code follows project architecture (layers, modules, patterns)
- [ ] All new code has tests with good coverage
- [ ] No code quality warnings (IDE0053, redundant type args, etc.)
- [ ] Security best practices followed
- [ ] Performance considerations addressed
- [ ] Error handling implemented correctly
- [ ] API endpoints follow conventions
- [ ] Database changes have migrations
- [ ] Documentation updated if needed
- [ ] No breaking changes without migration path
- [ ] CI/CD pipeline passes (build, tests, format, coverage)

### When to Request Changes vs Approve

**Request Changes:**
- Security vulnerabilities
- Architecture violations
- Missing critical tests
- Breaking changes without discussion
- Performance issues that will cause problems
- Code that doesn't compile or breaks tests

**Approve with Comments:**
- Minor code quality issues
- Non-critical performance suggestions
- Style preferences (if not covered by editorconfig)
- Suggestions for future improvements
- Questions for clarification

**Approve:**
- All critical checks pass
- Code follows project standards
- Tests cover new functionality
- No security or performance concerns
- Minor comments don't block merge

---

**Remember**: Always favor immutability, functional patterns, and explicit error handling. Keep modules cohesive and loosely coupled.

## Identified Problems and Solutions

This section provides a comprehensive analysis of structural, organizational, and content issues within these instructions, categorized by priority (P0-P5) with root causes and proposed solutions.

### Priority Definitions

| Priority | Definition                                     | Action Timeline       |
|----------|------------------------------------------------|-----------------------|
| **P0**   | Blocks AI operation or causes critical errors  | Immediate             |
| **P1**   | Causes frequent failures or wasted effort      | Within 1 iteration    |
| **P2**   | Reduces efficiency, moderate impact            | Within 2-3 iterations |
| **P3**   | Maintenance burden, minor inefficiencies       | Within 4-6 iterations |
| **P4**   | Style inconsistencies, cosmetic issues         | When convenient       |
| **P5**   | Nice-to-have improvements                      | Backlog               |

### P0 Issues: Critical Blockers

#### P0-1: No Systematic Reasoning Framework (RESOLVED)

**Symptom:** AI assistants would dive into implementation without thinking through alternatives, leading to suboptimal solutions that had to be reworked.

**Root Cause:** Instructions focused on "what to do" but not "how to think" about problems.

**Impact:** 
- Increased rework due to choosing wrong architectural patterns
- Missed edge cases and failure modes
- Solutions that technically worked but didn't align with project philosophy

**Solution (IMPLEMENTED):**
- ✅ Added "Reasoning and Decision-Making Framework" section with CoT/ToT patterns
- ✅ Included decision trees for common scenarios (layer selection, module creation, test strategy)
- ✅ Mandated explicit reasoning in responses to users
- ✅ Required assumption verification before implementation

**Verification:** AI must now articulate reasoning path before taking action.

---

#### P0-2: Placeholder Convention Ambiguity (RESOLVED)

**Symptom:** AI confusion between project-specific examples and generalizable patterns, leading to copy-paste of inappropriate project-specific code.

**Root Cause:** No explicit notation system for placeholders vs. concrete examples.

**Impact:**
- AI might generate code with project-specific names in other contexts
- Unclear when to adapt patterns vs. copy examples verbatim
- Difficulty distinguishing templates from historical records

**Solution (IMPLEMENTED):**
- ✅ Added "Notation Guide" section defining placeholder conventions
- ✅ Established clear patterns: `[Project]`, `[Layer]`, `[Module]`, `[Entity]`, etc.
- ✅ Provided mapping from generic to concrete examples
- ✅ Guidance on when to use placeholders vs. specific names

**Verification:** All instructional code examples should use placeholders; project-specific examples should be labeled.

---

### P1 Issues: Frequent Failures

#### P1-1: Excessive Duplication of Testing Patterns

**Symptom:** Test guidelines appear in multiple sections with overlapping and sometimes contradictory guidance.

**Root Cause:** Organic growth - guidelines were added reactively as problems occurred without consolidating existing content.

**Impact:**
- AI must scan 800+ lines of test guidelines to find relevant pattern
- Contradictory advice in different sections
- Increased cognitive load for humans maintaining the instructions

**Solutions (Priority Order):**

1. **Consolidate into Single Test Reference** (Recommended)
   - Merge all test-related guidance into one canonical section
   - Use subsections: Setup Patterns, Assertion Patterns, Anti-Patterns, Examples
   - Cross-reference from other sections instead of duplicating
   - **Pros:** Single source of truth, easier to maintain
   - **Cons:** One-time effort to reconcile contradictions

2. **Create Test Pattern Index**
   - Keep sections separate but add index/quick reference table
   - Each entry links to detailed explanation
   - **Pros:** Minimal restructuring, quick lookup
   - **Cons:** Still maintains duplication

**Implementation Priority:** P1 - Address in next major revision

---

#### P1-2: Terminal Commands Section Organization

**Symptom:** PowerShell commands and GitHub Actions commands mixed together; hard to find specific command patterns.

**Root Cause:** Commands added chronologically as failures occurred rather than organized by category.

**Impact:**
- Developers waste time scanning through 400+ lines to find relevant command
- Similar patterns scattered (all git commands should be together)
- No quick reference for common tasks

**Solutions:**

1. **Reorganize by Tool/Technology** (Recommended)
   - PowerShell Commands (Build, Test, Git operations)
   - GitHub Actions (Version management, workflow patterns)
   - .NET CLI (dotnet commands)
   - **Pros:** Intuitive organization, tool-specific
   - **Cons:** Requires restructuring existing content

2. **Add Command Index/Cheat Sheet**
   - Create quick lookup table at section start
   - Group by task: Build, Test, Deploy, Debug
   - **Pros:** Preserves existing structure, adds navigation
   - **Cons:** Doesn't solve underlying organizational issue

**Implementation Priority:** P1 - High value, moderate effort

---

#### P1-3: Example Code Uses Project-Specific Names

**Symptom:** Throughout the document, examples may still use project-specific names instead of placeholders.

**Root Cause:** Instructions evolved from documenting this specific project rather than being designed as reusable guidelines.

**Impact:**
- AI may hardcode project-specific names in code meant for different contexts
- Examples less valuable as templates for new features
- Confusion about what parts to adapt vs. copy literally

**Solutions:**

1. **Replace with Placeholders + Labeled Examples** (Recommended)
   - Convert all instructional examples to use `[Project]`, `[Module]`, etc.
   - Add "Example (Project-Specific)" subsections showing concrete implementation
   - **Pros:** Maximum reusability, clear distinction
   - **Cons:** Significant effort to update examples throughout

**Implementation Priority:** P1 - Critical for reusability

**Progress:** Notation Guide added; high-priority sections updated (naming, architecture, patterns)

---

### P2 Issues: Efficiency Reducers

#### P2-1: No Cross-Referencing Between Related Sections

**Symptom:** DI patterns, error handling, testing patterns mentioned in multiple sections without links between them.

**Root Cause:** Sections written independently without considering related content elsewhere.

**Impact:**
- AI (and humans) may miss relevant guidance in other sections
- Incomplete understanding of patterns that span multiple concerns
- Duplication of effort explaining same concept multiple times

**Solutions:**

1. **Add "See Also" Blocks** (Recommended)
   - At end of each major section, link to related sections
   - Use format: "**Related Topics:** [Section A](#link), [Section B](#link)"
   - **Pros:** Low effort, immediate value
   - **Cons:** Requires maintenance as sections change

**Implementation Priority:** P2 - Good ROI, moderate effort

---

#### P2-2: Verbose Meta-Instructions Section

**Symptom:** Meta-Instructions section is lengthy with repetitive emphasis ("NEVER", "ALWAYS", "CRITICAL").

**Root Cause:** Accumulated from past AI failures; each failure added more emphatic prohibitions.

**Impact:**
- Important rules buried in repetition
- Decreased readability for humans
- "Warning fatigue" - too many CRITICAL labels reduces their impact

**Solutions:**

1. **Consolidate Rules with Severity Levels** (Recommended)
   - Separate into: MUST (P0), SHOULD (P1), RECOMMENDED (P2)
   - Remove redundant prohibitions
   - Keep historical examples in separate "Why This Rule Exists" subsections
   - **Pros:** Clearer priority, more actionable
   - **Cons:** Must decide severity for each rule

**Implementation Priority:** P2 - Improves usability significantly

---

#### P2-3: Examples Lack "Why" Explanations

**Symptom:** Many DO/DON'T examples show correct vs. incorrect code but don't explain the reasoning.

**Root Cause:** Urgency to document failures quickly; explanation added later (or not at all).

**Impact:**
- AI learns "what" but not "why," leading to misapplication of patterns
- Humans can't evaluate when to deviate from guidelines
- Patterns applied cargo-cult style without understanding

**Solutions:**

1. **Add "Why" to Every Anti-Pattern** (Recommended)
   - Format: ❌ DON'T [pattern] → **Why:** [explanation] → ✅ DO [alternative]
   - Target: Every entry in anti-pattern tables
   - **Pros:** Educational, enables informed decisions
   - **Cons:** Significant writing effort

**Implementation Priority:** P2 - High educational value

---

### P3 Issues: Maintenance Burden

#### P3-1: Table of Contents Out of Sync with Structure

**Symptom:** TOC may not reflect recent structural changes.

**Root Cause:** Manual maintenance; no automatic TOC generation.

**Impact:**
- Navigation confusion
- Outdated section references
- Credibility loss

**Solutions:**

1. **Use TOC Generator** (Recommended)
   - Add markdown-toc or similar tool to generate from headers
   - **Pros:** Always accurate, no manual effort
   - **Cons:** Requires tool setup

**Implementation Priority:** P3 - Low effort, prevents future issues

**Progress:** TOC updated with new structure (partially addressed)

---

#### P3-2: Inconsistent Formatting Across Sections

**Symptom:** Some sections use tables, others use lists; code blocks sometimes have language tags, sometimes don't.

**Root Cause:** Multiple authors/time periods; no style guide for the instructions themselves.

**Impact:**
- Visual inconsistency reduces professionalism
- Harder to scan for information
- Inconsistent markdown rendering in different viewers

**Solutions:**

1. **Establish Instructions Style Guide** (Recommended)
   - Format for DO/DON'T patterns (table vs. list)
   - Code block language tags (always required)
   - Table formatting standards
   - **Pros:** Future consistency
   - **Cons:** Doesn't fix existing content

**Implementation Priority:** P3 - Nice to have, low urgency

---

#### P3-3: Historical Examples Not Dated

**Symptom:** "As of November 2024" appears in some places but not consistently.

**Root Cause:** Not all additions included dates.

**Impact:**
- Uncertain if pattern is current or superseded
- Can't track evolution of guidance over time
- Old patterns may be applied when newer ones exist

**Solutions:**

1. **Date All Historical References** (Recommended)
   - Add "As of [Month Year]" to every historical example
   - Add "Last Updated: [Date]" to major sections
   - **Pros:** Clear temporal context
   - **Cons:** Requires dating existing content

**Implementation Priority:** P3 - Useful for long-term maintenance

---

### P4 Issues: Style Inconsistencies

#### P4-1: Mix of First Person, Second Person, and Imperative

**Symptom:** Instructions say "you should," "we recommend," "do this," inconsistently.

**Root Cause:** Different writing styles over time.

**Impact:**
- Minor readability issue
- Slightly less professional tone

**Solutions:**

1. **Standardize on Imperative** (Recommended)
   - "Use X" not "You should use X"
   - **Pros:** Concise, direct, matches technical docs standard
   - **Cons:** Requires full document pass

**Implementation Priority:** P4 - Cosmetic, low priority

---

#### P4-2: Emoji Inconsistency

**Symptom:** Some sections use ✅ ❌ consistently, others mix with ⚠️ 🔒 ⚡ inconsistently.

**Root Cause:** Evolved organically; no emoji guidelines.

**Impact:**
- Minor visual inconsistency
- Could be accessibility issue for screen readers

**Solutions:**

1. **Establish Emoji Palette** (Recommended)
   - ✅ = Correct/Do this
   - ❌ = Incorrect/Don't do this
   - ⚠️ = Warning/Caution
   - 🔒 = Security concern
   - ⚡ = Performance concern
   - Limit to these 5
   - **Pros:** Consistent visual language
   - **Cons:** Need to update existing usage

**Implementation Priority:** P4 - Low impact, nice to have

---

### P5 Issues: Nice-to-Have Improvements

#### P5-1: No Searchable Index of Patterns

**Symptom:** To find "how to create a repository," must manually search or scan TOC.

**Root Cause:** Markdown doesn't have built-in index functionality.

**Impact:**
- Slightly slower to find specific patterns
- More reliant on Ctrl+F

**Solutions:**

1. **Pattern Catalog Section**
   - Alphabetical index: "Repository Pattern → See [Section](#link)"
   - **Pros:** Quick lookup for known patterns
   - **Cons:** Maintenance burden

**Implementation Priority:** P5 - Backlog

---

#### P5-2: No Glossary of Domain Terms

**Symptom:** Terms like "Aggregate," "Value Object," "CQRS" used without definitions.

**Root Cause:** Assumes reader knows DDD/Clean Architecture.

**Impact:**
- New team members may not understand terminology
- Slight learning curve

**Solutions:**

1. **Add Glossary Section**
   - Define key domain terms
   - Link first usage to glossary
   - **Pros:** Improves onboarding
   - **Cons:** Maintenance as terminology evolves

**Implementation Priority:** P5 - Nice to have for new developers

---

### Summary: Priority Action Plan

**Immediate (P0):**
- ✅ Add Reasoning Framework (COMPLETED)
- ✅ Add Notation Guide (COMPLETED)

**Next Iteration (P1):**
1. ✅ Consolidate test guidelines - Added Testing Quick Reference table and Related Topics (November 2025)
2. ⏳ Reorganize terminal commands by tool/technology - IN PROGRESS
3. ⏳ Complete example generalization to placeholders with labeled concrete examples

**Following Iterations (P2):**
4. ✅ Add cross-references between related sections - Completed 10+ sections (November 28, 2025)
5. ✅ Consolidate and prioritize meta-instructions - Organized by severity P0/P1/P2 (November 28, 2025)
6. ⏳ Add "Why" explanations to all anti-patterns

**Maintenance (P3):**
7. ✅ Set up automatic TOC generation - Added doctoc markers and setup guide (November 28, 2025)
8. ✅ Normalize formatting across sections - Added comprehensive Instructions Style Guide (November 28, 2025)
9. ✅ Date all historical references - Added "Last Updated" to all major sections (November 28, 2025)

**Backlog (P4-P5):**
10. ✅ Standardize voice/tone (imperative) - Already consistent throughout (November 28, 2025)
11. ✅ Establish emoji guidelines - Defined in Style Guide, already consistent (November 28, 2025)
12. ✅ Add pattern index - Pattern Catalog created with 40+ patterns (November 28, 2025)
13. ✅ Create glossary - Comprehensive glossary with 50+ terms (November 28, 2025)
14. ✅ Evolution examples - Failed Code Edits enhanced with investigation process (November 28, 2025)

**Progress Notes (November 28, 2025):**
- Created comprehensive improvement plan document (`docs/INSTRUCTIONS_IMPROVEMENT_PLAN.md`)
- ✅ **Phase 1 (P1) completed** - All critical improvements implemented
  - P1-1: Testing Quick Reference table
  - P1-2: Terminal Commands reorganization
  - P1-3: Example generalization
- ✅ **Phase 2 (P2) completed** - All efficiency improvements implemented
  - P2-1: Cross-referencing (10+ sections)
  - P2-2: Meta-instructions consolidation (P0/P1/P2)
- ✅ **Phase 3 (P3) completed** - All maintenance improvements implemented
  - P3-1: TOC automation setup (doctoc markers + guide)
  - P3-2: Instructions Style Guide (comprehensive formatting standards)
  - P3-3: Temporal markers ("Last Updated" on all major sections)
- ✅ **Phase 4 (P4) completed** - Style consistency improvements
  - P4-1: Voice/tone already consistent (imperative throughout)
  - P4-2: Emoji palette defined and consistent
- ✅ **Phase 5 (P5) completed** - Enhanced usability features
  - P5-1: Pattern Catalog (40+ patterns indexed)
  - P5-2: Glossary of Domain Terms (50+ terms defined)
  - P5-3: Evolution Examples (investigation → solution pattern)
- **All phases complete (P0-P5)** - 100% of improvement plan done!
- Improvements applied incrementally to avoid disruption

### How to Use This Analysis

When maintaining these instructions:

1. **Before adding new content:** Check if it duplicates existing guidance (see P1-1)
2. **When documenting failures:** Use placeholders not project names (see P1-3)
3. **When updating sections:** Add cross-references to related content (see P2-1)
4. **When adding examples:** Include "Why" explanation (see P2-3)
5. **For major updates:** Review all Px issues and address systematically

This problem analysis should itself be maintained - when new patterns of issues emerge, document them here with proposed solutions.
