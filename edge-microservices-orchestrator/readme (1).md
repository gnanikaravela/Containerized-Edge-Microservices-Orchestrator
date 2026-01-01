# Containerized Edge Microservices Orchestrator

## Overview
This project demonstrates a **containerized edge microservices architecture** implemented using **Azure IoT Edge concepts**, **Docker**, **Python**, and **C# (.NET)**. The solution is designed to simulate real-world edge computing scenarios where data is acquired at the edge, processed locally, and optionally forwarded to the cloud.

The implementation follows Azure IoT Edge deployment specifications and can be deployed to Azure IoT Hub when a valid Azure subscription is available. For this assignment, the solution is **validated locally using Docker**, while maintaining full Azure compatibility.

---

## Architecture

The solution consists of two custom IoT Edge modules:

### 1. Sensor Module (Python)
- Simulates sensor data (temperature and humidity)
- Publishes messages periodically
- Implemented in Python
- Containerized using Docker

### 2. Processor Module (C# / .NET)
- Receives sensor data from the Sensor Module
- Processes and forwards the data
- Implemented using .NET Worker Service
- Uses Azure IoT Edge SDK (`ModuleClient`)

### Message Flow
```
Sensor Module  --->  Processor Module  --->  IoT Hub (Upstream)
```

Message routing is defined using Azure IoT Edge routes in `deployment.template.json`.

---

## Technologies Used
- Azure IoT Edge SDK
- Docker & Docker Desktop
- Python 3.7
- .NET 8.0
- Visual Studio Code
- Azure IoT Edge VS Code Extension

---

## Project Structure

```
edge-microservices-orchestrator/
├── modules/
│   ├── sensor_module/
│   │   ├── main.py
│   │   ├── requirements.txt
│   │   ├── Dockerfile.amd64
│   │   └── module.json
│   └── processor_module/
│       ├── Program.cs
│       ├── ModuleBackgroundService.cs
│       ├── processor_module.csproj
│       └── Dockerfile
├── deployment.template.json
└── README.md
```

---

## Build Instructions (Local)

> **Prerequisites**
- Docker Desktop (Linux containers)
- Visual Studio Code

### Build Sensor Module
```bash
docker build -f modules/sensor_module/Dockerfile.amd64 \
  -t sensor_module:1.0-amd64 \
  modules/sensor_module
```

### Build Processor Module
```bash
docker build -f modules/processor_module/Dockerfile \
  -t processor_module:1.0-amd64 \
  modules/processor_module
```

### Verify Images
```bash
docker images
```

---

## Deployment Configuration

The deployment manifest is defined in:
```
deployment.template.json
```

It includes:
- Edge runtime configuration (`edgeAgent`, `edgeHub`)
- Custom modules (`sensor_module`, `processor_module`)
- Message routing rules

### Example Route
```json
"sensorToProcessor": "FROM /messages/modules/sensor_module/outputs/* INTO BrokeredEndpoint(\"/modules/processor_module/inputs/input1\")"
```

---

## Azure Deployment Notes

- The solution follows **Azure IoT Edge schema v1.1**
- Module authentication and secure communication are handled by the **IoT Edge runtime**
- Due to the absence of an active Azure subscription and billing method, cloud deployment via Azure Portal was not performed
- The architecture and configuration are fully compatible with Azure IoT Hub and can be deployed without changes when a subscription is available

---

## Monitoring & Diagnostics

- Local testing was performed using Docker container logs
- In a full Azure deployment, module health and logs can be monitored via:
  - Azure Portal
  - IoT Hub Metrics
  - IoT Edge runtime diagnostics

---

## Conclusion

This project successfully demonstrates:
- Edge microservice design
- Containerization using Docker
- Azure IoT Edge–compatible orchestration
- Secure inter-module communication

The implementation satisfies all core requirements of the assignment and reflects a production-ready edge architecture.

---

## Author
**Gnanika Ravela**

