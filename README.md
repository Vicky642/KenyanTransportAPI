# 🚍 Kenyan Public Transport Routes API

A comprehensive ASP.NET Core Minimal API that serves data on Nairobi matatu routes, stage names, fares, and destinations, complete with an interactive web map built using Leaflet.js.

## ✨ Features

- **RESTful API** for matatu routes, stages, and fare management
- **Interactive Web Map** with Leaflet.js showing real-time route visualization
- **Geolocation Support** for finding nearby stages
- **Search Functionality** for routes and stages
- **Real-time Fare Calculation** between different stages
- **Responsive Design** that works on desktop and mobile
- **Swagger Documentation** for easy API exploration
- **SQLite Database** with Entity Framework Core

## 🛠️ Tech Stack

- **Backend**: ASP.NET Core 8.0 Minimal API
- **Database**: SQLite with Entity Framework Core
- **Frontend**: HTML5, CSS3, JavaScript
- **Mapping**: Leaflet.js
- **Documentation**: Swagger/OpenAPI

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A code editor (Visual Studio, VS Code, or Rider)

### Installation

1. **Clone or download the project**
   ```bash
   cd "c:\Users\vpoze\OneDrive\Desktop\Public Transport API"
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access the application**
   - API Documentation: `https://localhost:5001/swagger`
   - Interactive Map: `https://localhost:5001/`
   - API Base URL: `https://localhost:5001/api`

The database will be automatically created and seeded with sample Nairobi matatu data on first run.

## 📊 Database Schema

### Routes
- `Id` (Primary Key)
- `Name` - Route name (e.g., "Kawangware - CBD")
- `RouteNumber` - Route identifier (e.g., "46")
- `Description` - Route description
- `IsActive` - Whether the route is currently active
- `CreatedAt` - Creation timestamp

### Stages
- `Id` (Primary Key)
- `Name` - Stage name (e.g., "Westlands")
- `Latitude` - GPS latitude coordinate
- `Longitude` - GPS longitude coordinate
- `Order` - Position in the route sequence
- `Description` - Stage description
- `IsTerminal` - Whether this is a terminal station
- `RouteId` (Foreign Key)

### Fares
- `Id` (Primary Key)
- `Amount` - Fare amount in KSh
- `EffectiveDate` - When the fare became effective
- `IsActive` - Whether the fare is currently active
- `RouteId` (Foreign Key)
- `FromStageId` (Foreign Key)
- `ToStageId` (Foreign Key)

## 🔌 API Endpoints

### Routes
- `GET /api/routes` - Get all active routes
- `GET /api/routes/{id}` - Get route by ID with stages and fares
- `POST /api/routes` - Create a new route

### Stages
- `GET /api/stages` - Get all stages (optional: filter by routeId)
- `GET /api/stages/{id}` - Get stage by ID
- `POST /api/stages` - Create a new stage

### Fares
- `GET /api/fares` - Get fares (optional: filter by routeId, fromStageId, toStageId)
- `GET /api/fares/{id}` - Get fare by ID
- `POST /api/fares` - Create a new fare

### Search & Geolocation
- `GET /api/search/routes?query={searchTerm}` - Search routes and stages
- `GET /api/stages/nearby?latitude={lat}&longitude={lng}&radiusKm={radius}` - Find nearby stages

## 🗺️ Interactive Map Features

### Map Functionality
- **Route Visualization**: Click on routes in the sidebar to display them on the map
- **Stage Markers**: Different icons for regular stages vs. terminal stations
- **Fare Information**: Click on stages to see fare details
- **User Location**: Automatically detects and shows your current location
- **Nearby Stages**: Finds transport stages within 2km of your location
- **Search**: Real-time search through routes and stages
- **Responsive Design**: Works seamlessly on mobile and desktop

### Map Controls
- **Zoom**: Mouse wheel or +/- buttons
- **Pan**: Click and drag to move around
- **Stage Info**: Click markers for detailed information
- **Route Selection**: Use sidebar to switch between routes

## 📱 Sample Data

The application comes pre-loaded with sample Nairobi matatu routes:

### Route 46: Kawangware - CBD
- **Stages**: Kawangware Market → Kangemi → Westlands → Museum Hill → Kencom
- **Sample Fares**: Kawangware to CBD (KSh 70), Westlands to CBD (KSh 30)

### Route 14: Githurai - CBD  
- **Stages**: Githurai 45 → Kahawa West → Roysambu → Kasarani → Thika Road Mall → Kencom
- **Coverage**: Northern Nairobi corridor

### Additional Routes
- Route 33: Rongai - CBD
- Route 11: Eastleigh - CBD  
- Route 24: Karen - CBD

## 🔧 Configuration

### Database Connection
The application uses SQLite by default. To change the database:

1. Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your connection string here"
  }
}
```

2. Update `Program.cs` to use a different database provider if needed.

### CORS Configuration
CORS is configured to allow all origins for development. For production, update the CORS policy in `Program.cs`.

## 🚀 Deployment

### Local Development
```bash
dotnet run --environment Development
```

### Production Build
```bash
dotnet publish -c Release -o ./publish
```

### Docker (Optional)
Create a `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY ./publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "KenyanTransportAPI.dll"]
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📋 Future Enhancements

- **Real-time Vehicle Tracking**: Integration with GPS tracking systems
- **Payment Integration**: M-Pesa and other mobile payment options
- **Route Optimization**: AI-powered route suggestions
- **Traffic Integration**: Real-time traffic data integration
- **Mobile App**: React Native or Flutter mobile application
- **Admin Dashboard**: Web-based administration interface
- **Analytics**: Usage statistics and route performance metrics

## 🐛 Troubleshooting

### Common Issues

1. **Port Already in Use**
   ```bash
   dotnet run --urls "https://localhost:5002;http://localhost:5003"
   ```

2. **Database Issues**
   - Delete `transport.db` file and restart the application
   - Check Entity Framework logs in the console

3. **Map Not Loading**
   - Ensure internet connection for Leaflet.js CDN
   - Check browser console for JavaScript errors

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- OpenStreetMap for map tiles
- Leaflet.js for the mapping library
- The Nairobi matatu community for inspiration
- ASP.NET Core team for the excellent framework

## 📞 Support

For support, email [your-email@example.com] or create an issue in the repository.

---

**Built with ❤️ for the Kenyan transport community**
