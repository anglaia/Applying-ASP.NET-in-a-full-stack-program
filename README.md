# .NET Full Stack Demo Projects

This repository contains three demo projects showcasing different approaches to building web applications with .NET, from basic API to full-stack implementation.

## Projects

### Project 1: Basic Blog API
- **Description**: A minimal API implementation using .NET 8.0 with in-memory storage
- **Technologies**: 
  - .NET 8.0
  - Minimal API
  - Swagger/OpenAPI
- **Features**: 
  - CRUD operations for blog posts
  - Swagger UI for API documentation
  - In-memory data storage

### Project 2: MongoDB Blog API
- **Description**: An enhanced version of the Blog API using MongoDB for persistent storage
- **Technologies**: 
  - .NET 8.0
  - MongoDB Driver
  - Minimal API
  - Swagger/OpenAPI
- **Features**: 
  - Persistent data storage with MongoDB
  - CRUD operations for blog posts
  - Swagger UI with examples
  - MongoDB configuration management

### Project 3: Full Stack Blog Application
- **Description**: A complete full-stack application with frontend and backend integration
- **Technologies**: 
  - .NET 8.0 Backend
  - MongoDB
  - Modern Frontend Framework
  - RESTful API
- **Features**: 
  - Complete blog management system
  - Frontend-Backend integration
  - Persistent data storage
  - Modern UI/UX

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- MongoDB (for Project 2 and 3)
- Node.js and npm (for Project 3 frontend)

### Installation
```bash
# Clone the repository
git clone 

# Navigate to project directory
cd your-repo-name
```

### Running the Projects
```bash
# Project 1: Basic Blog API
cd BlogApi
dotnet watch run

# Project 2: MongoDB Blog API
cd BlogApiWithMongoDB
dotnet watch run

# Project 3: Full Stack Application
cd fullstack/backend
dotnet watch run
# In another terminal
cd fullstack/frontend
npm install
npm run dev
```

## Author
- **Congyu Zhao** - [My GitHub](https://github.com/anglaia)
- Email: czha577@aucklanduni.ac.nz

## Acknowledgments
- Microsoft .NET Team 
- MongoDB Team 
- Swagger/OpenAPI 