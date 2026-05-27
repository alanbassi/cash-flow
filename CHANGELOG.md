# Changelog

All notable changes to this project will be documented in this file.

## [1.1.0] - 2026-05-27

### Changed
- Updated the backend projects to .NET 10.
- Updated NuGet dependencies to their latest available versions.
- Replaced AutoMapper with custom application mapping.
- Replaced MediatR and the previous NetDevPack mediator abstractions with NetDevPack.SimpleMediator.
- Centralized the backend project version as `1.1.0`.

### Removed
- Removed the legacy cross-cutting bus project after migrating mediator registration to the IoC layer.

### Fixed
- Resolved the transitive SharpCompress vulnerability by pinning a newer package version.
