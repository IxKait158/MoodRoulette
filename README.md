# Mood Roulette

A web application that suggests personalized activities based on your current mood. Built with ASP.NET Core MVC and Clean Architecture.

## Overview

Mood Roulette helps users discover activities tailored to their emotional state. Select your mood, get a random activity suggestion, and provide feedback to improve future recommendations.

## Features

- **8 Mood Categories**: Bored, Sad, Anxious, Happy, Energetic, Tired, Lonely, Restless
- **40+ Activities**: Physical, Creative, Mindful, and Social activities
- **Feedback System**: Like or dislike activities to personalize recommendations
- **Activity History**: Track your mood journey and favorite activities
- **Admin Panel**: Manage activities, moods, and content
- **Authentication**: Cookie-based auth with role management (User/Admin)

## Architecture

Built with **Clean Architecture** principles:

```
MoodRoulette/
├── Domain/           # Entities, Interfaces, Enums, Exceptions
├── Application/      # DTOs, MediatR Handlers, Validators
├── Infrastructure/   # EF Core, Repositories, UnitOfWork
└── Web/              # Controllers, Views, ViewModels
```

## Tech Stack

- **Framework**: ASP.NET Core 8 MVC
- **Database**: Entity Framework Core (SQLite/PostgreSQL)
- **Architecture**: Clean Architecture, CQRS
- **Patterns**: Repository, Unit of Work, MediatR
- **Auth**: Cookie Authentication, Role-based Authorization
- **Validation**: FluentValidation, Data Annotations
- **Mapping**: AutoMapper