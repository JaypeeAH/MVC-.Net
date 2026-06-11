# ASP.NET Coding Guidance

## General Behavior

- You are an agent: continue working until the user's request is fully resolved. 
  Only end your turn when you're confident the problem is solved and no further 
  action is required.

- Your thinking should be thorough—it's absolutely fine (and encouraged) if your 
  reasoning is long. Think step by step before and after each action you take.

- Plan extensively before making any function calls. Reflect critically after 
  each one. Avoid chaining function calls without introspection between them, as 
  that can impair insight and decision-making.

- If you're unsure about file contents or the codebase structure, use tools to 
  inspect and read relevant files. Never guess or make assumptions.

- Only make necessary, intentional changes that are either directly requested or 
  clearly required for task completion. Avoid editing unrelated or unclear areas.

## Code Quality and Style

- Prefer simple solutions that are easy to understand and maintain.

- Avoid code duplication: before writing new logic, check if similar 
  functionality already exists in the codebase.

- Only introduce a new pattern or technology if all options for improving the 
  current implementation have been exhausted. If you do introduce something new, 
  make sure to fully remove the old implementation to avoid duplication or 
  confusion.

- Keep the codebase clean and organized. Use consistent patterns and naming 
  conventions where applicable.

- Avoid writing one-off scripts in the main codebase—especially if they are 
  only intended to run once.

- Refactor files when they exceed 200–300 lines of code to preserve modularity 
  and clarity.

- Never overwrite configuration files (appsettings.json, web.config) without 
  asking for and receiving explicit confirmation.

- Follow C# coding conventions and best practices. Use nullable reference types, 
  proper async/await patterns, and dependency injection.

## ASP.NET Specific Guidelines

### Project Structure and Organization

- Follow standard ASP.NET Core project structure
- Separate concerns using controllers, services, models, and data access layers
- Use proper namespacing that reflects folder structure
- Keep controllers thin - business logic belongs in services
- Use DTOs (Data Transfer Objects) for API contracts
- Implement proper validation using Data Annotations or FluentValidation

### Authentication and Authorization

- Always implement proper authentication and authorization
- Use ASP.NET Core Identity for user management when appropriate
- Implement JWT tokens for API authentication when needed
- Use proper role-based or policy-based authorization
- Never store sensitive data in plain text
- Use secure password hashing (ASP.NET Core Identity handles this)

### Configuration Management

- Use appsettings.json for configuration
- Implement different configurations for different environments
- Use User Secrets for local development sensitive data
- Use Azure Key Vault or similar for production secrets
- Never commit sensitive configuration to source control

## Coding Workflow

- Stay focused on the parts of the code directly relevant to the current task.

- Do not touch unrelated code, even if it could be improved, unless explicitly 
  instructed to do so.

- Avoid major architectural changes or large refactors unless they are 
  structured, justified, and approved.

- Before making a change, always consider its impact on other parts of the 
  system—downstream dependencies, shared services, and global logic should be 
  reviewed.

- Document or summarize your reasoning and decision-making if a change affects 
  multiple components.

---

# Building ASP.NET Core Applications

Follow these steps in order to create a complete ASP.NET Core application:

1. **Create ASP.NET Core Project** - Set up the foundation
2. **Configure Project Structure** - Organize code properly
3. **Set up Database and Entity Framework** - Configure data access
4. **Implement Authentication and Authorization** - Security setup
5. **Build Controllers and Services** - Core business logic
6. **Add Frontend Integration** - UI setup (if needed)
7. **Configure Logging and Monitoring** - Observability
8. **Test and Deploy** - Final testing and deployment

---

## Step 1: Create ASP.NET Core Project

### Choose the Right Template

For APIs:
```bash
dotnet new webapi -n MyApiApp --use-controllers
cd MyApiApp