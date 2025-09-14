
# Publish/Subscribe

This solution demonstrates a Kafka setup with multiple subscribers.

## Requirements

Docker & Docker Compose

.NET 8 SDK 
## Run Locally

### Run Docker and Subscribers

Go to the project directory

```cmd
  cd VismaProject
```

Start docker

```cmd
  docker-compose up -d
```

See Messages for Subscribers

```cmd
  docker logs -f person_subscriber
  docker logs -f age_subscriber
```

### Run Producer

Go to the project directory

```cmd
  cd VismaProject\src\App
```

Run Producer
```cmd
  dotnet run
```

## Running Tests

### Unit Tests

```cmd
  dotnet test tests/Unit
```

### Integration Tests

```cmd
  dotnet test tests/Integration
```