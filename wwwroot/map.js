// Initialize the map
const map = L.map('map').setView([-1.2921, 36.8219], 11); // Nairobi coordinates

// Add tile layer
L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    attribution: '© OpenStreetMap contributors'
}).addTo(map);

// Global variables
let routes = [];
let currentRoute = null;
let routeMarkers = [];
let routePolylines = [];

// Color palette for different routes
const routeColors = [
    '#e74c3c', '#3498db', '#2ecc71', '#f39c12', '#9b59b6',
    '#1abc9c', '#e67e22', '#34495e', '#f1c40f', '#e91e63'
];

// Custom icons
const stageIcon = L.divIcon({
    className: 'stage-marker',
    html: '<div style="background-color: #667eea; width: 12px; height: 12px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 5px rgba(0,0,0,0.3);"></div>',
    iconSize: [18, 18],
    iconAnchor: [9, 9]
});

const terminalIcon = L.divIcon({
    className: 'terminal-marker',
    html: '<div style="background-color: #e74c3c; width: 16px; height: 16px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 5px rgba(0,0,0,0.3);"></div>',
    iconSize: [22, 22],
    iconAnchor: [11, 11]
});

// API base URL
const API_BASE = window.location.origin;

// Load routes on page load
document.addEventListener('DOMContentLoaded', function() {
    loadRoutes();
    setupSearch();
});

// Load all routes from API
async function loadRoutes() {
    try {
        console.log('API Base URL:', API_BASE);
        
        // First test if API is reachable
        console.log('Testing API connectivity...');
        const testResponse = await fetch(`${API_BASE}/api/test`);
        if (testResponse.ok) {
            const testData = await testResponse.json();
            console.log('API test successful:', testData);
        } else {
            console.warn('API test failed:', testResponse.status);
        }
        
        // Test database connectivity
        console.log('Testing database connectivity...');
        const dbTestResponse = await fetch(`${API_BASE}/api/test/db`);
        if (dbTestResponse.ok) {
            const dbTestData = await dbTestResponse.json();
            console.log('Database test successful:', dbTestData);
        } else {
            console.warn('Database test failed:', dbTestResponse.status);
            const errorText = await dbTestResponse.text();
            console.warn('Database error details:', errorText);
        }
        
        // Test routes specifically
        console.log('Testing routes endpoint specifically...');
        const routesTestResponse = await fetch(`${API_BASE}/api/v1/routes/test`);
        if (routesTestResponse.ok) {
            const routesTestData = await routesTestResponse.json();
            console.log('Routes test successful:', routesTestData);
        } else {
            console.warn('Routes test failed:', routesTestResponse.status);
            const errorText = await routesTestResponse.text();
            console.warn('Routes test error details:', errorText);
        }
        
        console.log('Fetching routes from:', `${API_BASE}/api/v1/routes`);
        const response = await fetch(`${API_BASE}/api/v1/routes?pageSize=50`);
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const apiResponse = await response.json();
        routes = apiResponse.data || apiResponse; // Handle both old and new API structure
        console.log('Routes loaded successfully:', routes);
        console.log('API Response metadata:', apiResponse.meta);
        displayRoutes(routes);
    } catch (error) {
        console.error('Error loading routes:', error);
        document.getElementById('routesList').innerHTML = 
            `<div class="loading"><i class="fas fa-exclamation-triangle"></i><p>Error loading routes<br><small>${error.message}</small></p></div>`;
    }
}

// Display routes in sidebar
function displayRoutes(routesToShow) {
    const routesList = document.getElementById('routesList');
    
    if (routesToShow.length === 0) {
        routesList.innerHTML = '<div class="loading"><p>No routes found</p></div>';
        return;
    }
    
    routesList.innerHTML = routesToShow.map(route => `
        <div class="route-card" onclick="selectRoute(${route.id})">
            <div class="route-number">Route ${route.routeNumber}</div>
            <div class="route-name">${route.name}</div>
            <div class="route-description">${route.description || ''}</div>
        </div>
    `).join('');
}

// Select and display a route on the map
async function selectRoute(routeId) {
    try {
        // Update UI
        document.querySelectorAll('.route-card').forEach(card => card.classList.remove('active'));
        event.target.closest('.route-card').classList.add('active');
        
        // Clear previous route
        clearMap();
        
        // Fetch detailed route data
        const response = await fetch(`${API_BASE}/api/routes/${routeId}`);
        currentRoute = await response.json();
        
        // Display route on map
        displayRouteOnMap(currentRoute);
        
    } catch (error) {
        console.error('Error loading route details:', error);
    }
}

// Display route on map with stages and polyline
function displayRouteOnMap(route) {
    const routeColorIndex = route.id % routeColors.length;
    const routeColor = routeColors[routeColorIndex];
    
    // Create polyline coordinates
    const polylineCoords = route.stages
        .sort((a, b) => a.order - b.order)
        .map(stage => [stage.latitude, stage.longitude]);
    
    // Add polyline
    const polyline = L.polyline(polylineCoords, {
        color: routeColor,
        weight: 4,
        opacity: 0.8
    }).addTo(map);
    
    routePolylines.push(polyline);
    
    // Add stage markers
    route.stages.forEach(stage => {
        const icon = stage.isTerminal ? terminalIcon : stageIcon;
        const marker = L.marker([stage.latitude, stage.longitude], { icon })
            .addTo(map)
            .bindPopup(createStagePopup(stage, route));
        
        // Add click event to show stage info in sidebar
        marker.on('click', () => showStageInfo(stage, route));
        
        routeMarkers.push(marker);
    });
    
    // Fit map to route bounds
    if (polylineCoords.length > 0) {
        map.fitBounds(polyline.getBounds(), { padding: [20, 20] });
    }
}

// Create popup content for stage
function createStagePopup(stage, route) {
    const fareInfo = getFareInfoForStage(stage, route);
    
    return `
        <div style="min-width: 200px;">
            <h3 style="margin: 0 0 10px 0; color: #2c3e50;">${stage.name}</h3>
            <p><strong>Route:</strong> ${route.routeNumber} - ${route.name}</p>
            <p><strong>Order:</strong> ${stage.order}</p>
            <p><strong>Type:</strong> ${stage.isTerminal ? 'Terminal' : 'Stage'}</p>
            ${stage.description ? `<p><strong>Description:</strong> ${stage.description}</p>` : ''}
            ${fareInfo}
        </div>
    `;
}

// Get fare information for a stage
function getFareInfoForStage(stage, route) {
    if (!route.fares || route.fares.length === 0) return '';
    
    const faresFromStage = route.fares.filter(fare => fare.fromStageId === stage.id);
    const faresToStage = route.fares.filter(fare => fare.toStageId === stage.id);
    
    let fareHtml = '';
    
    if (faresFromStage.length > 0) {
        fareHtml += '<div style="margin-top: 10px;"><strong>Fares from here:</strong><ul style="margin: 5px 0; padding-left: 20px;">';
        faresFromStage.forEach(fare => {
            fareHtml += `<li>${fare.toStage.name}: KSh ${fare.amount}</li>`;
        });
        fareHtml += '</ul></div>';
    }
    
    return fareHtml;
}

// Show stage information in sidebar
async function showStageInfo(stage, route) {
    const stageInfo = document.getElementById('stageInfo');
    const stageDetails = document.getElementById('stageDetails');
    
    // Get fares for this stage
    const faresResponse = await fetch(`${API_BASE}/api/fares?fromStageId=${stage.id}`);
    const fares = await faresResponse.json();
    
    let faresList = '';
    if (fares.length > 0) {
        faresList = '<h4>Fares from this stage:</h4>';
        fares.forEach(fare => {
            faresList += `
                <div class="fare-info">
                    <strong>To ${fare.toStage.name}:</strong> KSh ${fare.amount}
                </div>
            `;
        });
    }
    
    stageDetails.innerHTML = `
        <h4>${stage.name}</h4>
        <p><strong>Route:</strong> ${route.routeNumber} - ${route.name}</p>
        <p><strong>Position:</strong> ${stage.order} of ${route.stages.length}</p>
        <p><strong>Type:</strong> ${stage.isTerminal ? 'Terminal Station' : 'Regular Stage'}</p>
        <p><strong>Coordinates:</strong> ${stage.latitude.toFixed(6)}, ${stage.longitude.toFixed(6)}</p>
        ${stage.description ? `<p><strong>Description:</strong> ${stage.description}</p>` : ''}
        ${faresList}
    `;
    
    stageInfo.style.display = 'block';
}

// Clear map markers and polylines
function clearMap() {
    routeMarkers.forEach(marker => map.removeLayer(marker));
    routePolylines.forEach(polyline => map.removeLayer(polyline));
    routeMarkers = [];
    routePolylines = [];
    
    document.getElementById('stageInfo').style.display = 'none';
}

// Setup search functionality
function setupSearch() {
    const searchInput = document.getElementById('searchInput');
    let searchTimeout;
    
    searchInput.addEventListener('input', function() {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => {
            const query = this.value.toLowerCase().trim();
            
            if (query === '') {
                displayRoutes(routes);
                return;
            }
            
            const filteredRoutes = routes.filter(route => 
                route.name.toLowerCase().includes(query) ||
                route.routeNumber.toLowerCase().includes(query) ||
                route.description?.toLowerCase().includes(query) ||
                route.stages?.some(stage => stage.name.toLowerCase().includes(query))
            );
            
            displayRoutes(filteredRoutes);
        }, 300);
    });
}

// Add user location functionality
if (navigator.geolocation) {
    navigator.geolocation.getCurrentPosition(function(position) {
        const userLat = position.coords.latitude;
        const userLng = position.coords.longitude;
        
        // Add user location marker
        const userIcon = L.divIcon({
            className: 'user-marker',
            html: '<div style="background-color: #2ecc71; width: 14px; height: 14px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 5px rgba(0,0,0,0.3);"></div>',
            iconSize: [20, 20],
            iconAnchor: [10, 10]
        });
        
        L.marker([userLat, userLng], { icon: userIcon })
            .addTo(map)
            .bindPopup('Your Location')
            .openPopup();
            
        // Find nearby stages
        findNearbyStages(userLat, userLng);
    });
}

// Find nearby stages
async function findNearbyStages(lat, lng) {
    try {
        const response = await fetch(`${API_BASE}/api/stages/nearby?latitude=${lat}&longitude=${lng}&radiusKm=2`);
        const nearbyStages = await response.json();
        
        if (nearbyStages.length > 0) {
            console.log(`Found ${nearbyStages.length} nearby stages`);
            // You could highlight these stages or show them in a special section
        }
    } catch (error) {
        console.error('Error finding nearby stages:', error);
    }
}
