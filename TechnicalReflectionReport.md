# Technical Reflection Report

## DevOps and Automated Testing

Automated integration testing is a core control in a CI/CD pipeline because it verifies how deployed components behave at the HTTP boundary instead of only proving isolated methods compile. A passing unit test suite can still miss issues such as broken routing, invalid JSON contracts, authentication failures, or persistence regressions. Integration tests reduce that gap by exercising the API the same way real clients do.

In a pipeline, these tests run on every pull request or deployment candidate. If a contract endpoint starts returning the wrong status code, breaks its payload shape, or fails authentication, the pipeline can stop before the change reaches production. That shifts detection earlier, when rollback cost is low and the blast radius is limited. For TechMove, this is especially important because the MVC frontend now depends on the API boundary rather than talking to the database directly.

## Containerization

Docker improves consistency by packaging the application code together with its runtime, dependencies, and startup command into immutable images. That means the same API image that runs on a developer laptop can run in test and production without rebuilding the app in a different environment. The SQL Server, API, and MVC services also share the same Docker networking model everywhere, so service discovery and environment variables remain predictable.

This directly addresses the "it works on my machine" problem. Without containers, a developer may have a different SDK version, missing native dependency, or mismatched configuration compared to the CI server or production host. With Docker Compose, the entire TechMove stack starts with the same images, service names, ports, and secrets layout each time, which makes defects more reproducible and deployments more reliable.