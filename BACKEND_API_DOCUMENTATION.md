# EventHandler Backend API Documentation

## System Overview

EventHandler is an event management platform with three user roles:
- **CLIENT** - Search, view, interact with events
- **COMPANY** - Create and manage events (requires admin validation)
- **ADMIN** - Full system control, validate events, manage users/companies

**Base URL:** `http://localhost:5138`
**Authentication:** Via `X-User-Id` and `X-User-Role` headers (set by Keycloak middleware)

---

## Table of Contents

1. [Client Endpoints](#client-endpoints)
2. [Company Endpoints](#company-endpoints)
3. [Admin Endpoints](#admin-endpoints)
4. [Common Response Format](#common-response-format)
5. [Database Schema Summary](#database-schema-summary)

---

## Client Endpoints

### Events

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/event` | Search events with filters |
| `GET` | `/api/eventhandler/event/{id}` | Get event details |
| `GET` | `/api/eventhandler/event/map` | Get events for map view |
| `GET` | `/api/eventhandler/event/{id}/share` | Get shareable link |

#### Search Events
```http
GET /api/eventhandler/event?city=Paris&category=Music&page=1&pageSize=20
```

**Query Parameters:**
| Parameter | Type | Description |
|-----------|------|-------------|
| `city` | string | Filter by city |
| `category` | string | Filter by category |
| `startDate` | date | From date |
| `endDate` | date | To date |
| `minPrice` | decimal | Minimum price |
| `maxPrice` | decimal | Maximum price |
| `page` | int | Page number (default: 1) |
| `pageSize` | int | Items per page (default: 20) |

**Response:**
```json
{
  "success": true,
  "message": "Événements récupérés",
  "data": {
    "items": [
      {
        "id": 1,
        "title": "Concert Jazz",
        "description": "...",
        "eventDate": "2026-06-15T20:00:00Z",
        "location": "Paris",
        "category": "Music",
        "price": 25.00,
        "imageUrl": "...",
        "companyName": "ABC Events",
        "isFavorite": false,
        "favoritesCount": 42
      }
    ],
    "totalCount": 150,
    "page": 1,
    "pageSize": 20
  }
}
```

---

### Favorites

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/eventhandler/client/favorites/toggle` | Add/remove favorite |
| `GET` | `/api/eventhandler/client/favorites/status` | Check if favorited |
| `GET` | `/api/eventhandler/client/favorites/user/{userId}` | Get user's favorites |

#### Toggle Favorite
```http
POST /api/eventhandler/client/favorites/toggle?eventId=1&userId=user123
```

**Response:**
```json
{
  "success": true,
  "message": "Added to favorites",
  "data": {
    "eventId": 1,
    "isFavorite": true,
    "favoritesCount": 43,
    "message": "Ajouté aux favoris"
  }
}
```

---

### Comments

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/eventhandler/client/comments/event/{eventId}` | Add comment |
| `GET` | `/api/eventhandler/client/comments/event/{eventId}` | Get event comments |
| `DELETE` | `/api/eventhandler/client/comments/{commentId}` | Delete comment |

#### Add Comment
```http
POST /api/eventhandler/client/comments/event/1?userId=user123
```

**Request Body:**
```json
{
  "content": "Great event! Looking forward to it.",
  "rating": 5
}
```

---

### Notifications

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/client/notifications/user/{userId}` | Get notifications |
| `GET` | `/api/eventhandler/client/notifications/user/{userId}/unread-count` | Count unread |
| `PUT` | `/api/eventhandler/client/notifications/{notificationId}/read` | Mark as read |
| `PUT` | `/api/eventhandler/client/notifications/user/{userId}/read-all` | Mark all read |

**Notification Types:** `INFO`, `EVENT`, `ALERT`, `PROMO`

---

### User Profile

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/client/profile/exists` | Check if profile exists |
| `GET` | `/api/eventhandler/client/profile` | Get my profile |
| `POST` | `/api/eventhandler/client/profile/complete` | Complete profile |
| `PUT` | `/api/eventhandler/client/profile` | Update profile |
| `GET` | `/api/eventhandler/client/profile/ping` | Health check |

#### Complete Profile
```http
POST /api/eventhandler/client/profile/complete
```

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+33612345678",
  "address": "123 Main St",
  "city": "Paris",
  "country": "France",
  "birthDate": "1990-01-01"
}
```

---

### User Preferences

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/client/preferences` | Get preferences |
| `GET` | `/api/eventhandler/client/preferences/exists` | Check if exists |
| `POST` | `/api/eventhandler/client/preferences/init` | Initialize defaults |
| `PUT` | `/api/eventhandler/client/preferences` | Update preferences |

#### Update Preferences
```http
PUT /api/eventhandler/client/preferences
```

**Request Body:**
```json
{
  "emailNotifications": true,
  "pushNotifications": true,
  "eventReminders": true,
  "newEventAlerts": true,
  "favoriteEventUpdates": true,
  "preferredCategories": ["Music", "Sports"],
  "preferredCities": ["Paris", "Lyon"],
  "maxPriceRange": 100,
  "language": "fr",
  "theme": "light"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Préférences mises à jour",
  "data": {
    "id": 1,
    "userId": "user123",
    "emailNotifications": true,
    "pushNotifications": true,
    "eventReminders": true,
    "newEventAlerts": true,
    "favoriteEventUpdates": true,
    "preferredCategories": ["Music", "Sports"],
    "preferredCities": ["Paris", "Lyon"],
    "maxPriceRange": 100,
    "minPriceRange": null,
    "language": "fr",
    "theme": "light",
    "profileVisible": true,
    "allowComments": true
  }
}
```

---

## Company Endpoints

### Company Events

**Base Route:** `/api/eventhandler/company/events`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/` | Create event (goes to validation) |
| `GET` | `/` | Get my events with status |
| `PUT` | `/{eventId}` | Update event (only PENDING) |

#### Create Event
```http
POST /api/eventhandler/company/events
```

**Request Body:**
```json
{
  "title": "Summer Festival",
  "description": "Annual music festival",
  "eventDate": "2026-07-20T18:00:00Z",
  "endDate": "2026-07-22T23:00:00Z",
  "location": "Paris",
  "exactAddress": "Champ de Mars",
  "latitude": 48.8566,
  "longitude": 2.3522,
  "maxParticipants": 5000,
  "price": 50.00,
  "category": "Music",
  "imageUrl": "https://..."
}
```

**Response:**
```json
{
  "success": true,
  "message": "Événement soumis avec succès. En attente de validation par l'administrateur.",
  "data": {
    "id": 15,
    "title": "Summer Festival",
    "status": "PENDING",
    "isVisible": false,
    "createdAt": "2026-05-02T10:30:00Z"
  }
}
```

**Note:** Events are created with `status: PENDING` and `isVisible: false`. Admin must approve.

---

### Company Profile

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/company/profile/exists` | Check profile |
| `GET` | `/api/eventhandler/company/profile` | Get profile |
| `POST` | `/api/eventhandler/company/profile/complete` | Complete profile |
| `PUT` | `/api/eventhandler/company/profile` | Update profile |

#### Complete Company Profile
```http
POST /api/eventhandler/company/profile/complete
```

**Request Body:**
```json
{
  "name": "ABC Events",
  "siret": "12345678901234",
  "vatNumber": "FR12345678901",
  "email": "contact@abcevents.com",
  "phone": "+33123456789",
  "address": "123 Business St",
  "city": "Paris",
  "postalCode": "75001",
  "country": "France",
  "website": "https://abcevents.com",
  "description": "Professional event organizer"
}
```

---

## Admin Endpoints

### Event Management

**Base Route:** `/api/eventhandler/admin/events`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/pending` | List pending events |
| `GET` | `/` | List all events (filter by status) |
| `GET` | `/{id}` | Get event details |
| `POST` | `/{id}/validate` | Approve or reject event |
| `DELETE` | `/{id}` | Delete event |

#### Validate Event
```http
POST /api/eventhandler/admin/events/15/validate
```

**Request Body (Approve):**
```json
{
  "status": "APPROVED"
}
```

**Request Body (Reject):**
```json
{
  "status": "REJECTED",
  "rejectionReason": "Incomplete venue information"
}
```

**What happens on validation:**
- If `APPROVED`: Event becomes visible to clients (`isVisible: true`)
- If `REJECTED`: Event stays hidden, rejection reason stored
- Validation history entry created in `EventValidations` table

---

### Notification Broadcasting

**Base Route:** `/api/eventhandler/admin/notifications`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/send-to-user/{userId}` | Send to specific user |
| `POST` | `/broadcast` | Broadcast to all clients |
| `POST` | `/broadcast-to-users` | Broadcast to specific users |
| `POST` | `/notify-new-event/{eventId}` | Notify about new event |
| `POST` | `/notify-event-update/{eventId}` | Notify favorited users |

#### Send to Specific User
```http
POST /api/eventhandler/admin/notifications/send-to-user/user123
```

**Request Body:**
```json
{
  "title": "Special Offer",
  "message": "Get 20% off on summer events!",
  "type": "PROMO",
  "referenceId": null,
  "referenceType": null
}
```

#### Broadcast to All Clients
```http
POST /api/eventhandler/admin/notifications/broadcast
```

**Request Body:**
```json
{
  "title": "New Feature Available",
  "message": "Check out our new map view!",
  "type": "INFO",
  "targetUserIds": null
}
```

#### Notify About New Event
```http
POST /api/eventhandler/admin/notifications/notify-new-event/15?eventTitle=Summer Festival&category=Music
```

**Behavior:**
- Sends notification to users who enabled `newEventAlerts`
- Filters by category if users have preferred categories set
- ReferenceId set to event ID for deep linking

---

### Company Management

**Base Route:** `/api/eventhandler/admin/companies`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/` | List all companies |
| `GET` | `/{id}` | Get company details |
| `PUT` | `/{id}/status` | Activate/deactivate |
| `DELETE` | `/{id}` | Delete company |

#### Update Company Status
```http
PUT /api/eventhandler/admin/companies/company123/status
```

**Request Body:**
```json
{
  "isActive": false
}
```

---

### User Management

**Base Route:** `/api/eventhandler/admin/users`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/` | List all users |
| `GET` | `/{id}` | Get user details |
| `PUT` | `/{id}/role` | Update user role |
| `DELETE` | `/{id}` | Delete user |

#### Update User Role
```http
PUT /api/eventhandler/admin/users/user123/role
```

**Request Body:**
```json
{
  "role": "COMPANY"
}
```

**Roles:** `CLIENT`, `COMPANY`, `ADMIN`

---

### Dashboard

**Base Route:** `/api/eventhandler/admin/dashboard`

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/stats` | Get dashboard statistics |
| `GET` | `/monthly/{year}` | Get monthly statistics |

#### Dashboard Stats Response
```json
{
  "success": true,
  "message": "Dashboard statistics retrieved",
  "data": {
    "totalUsers": 1250,
    "totalCompanies": 45,
    "totalEvents": 320,
    "pendingEvents": 12,
    "approvedEvents": 280,
    "rejectedEvents": 28,
    "totalFavorites": 1500,
    "totalComments": 890
  }
}
```

---

## Common Response Format

All API responses follow this structure:

```json
{
  "success": true|false,
  "message": "Description of result",
  "data": { ... },
  "errors": [ ... ] // Only present when success is false
}
```

**Status Codes:**
| Code | Meaning |
|------|---------|
| `200` | Success |
| `400` | Bad Request (validation error) |
| `401` | Unauthorized (missing/invalid auth) |
| `404` | Not Found |
| `500` | Internal Server Error |

---

## Database Schema Summary

### Core Tables

| Table | Description |
|-------|-------------|
| `Companies` | Enterprise profiles |
| `Events` | Event listings with status (PENDING/APPROVED/REJECTED) |
| `Comments` | User comments on events |
| `Favorites` | User favorite events |
| `Notifications` | User notifications |
| `EventValidations` | History of event validation actions |
| `UserProfiles` | Client user profiles |
| `UserPreferences` | Client notification/content preferences |

### Event Workflow State Machine

```
[COMPANY] --create--> [PENDING] --admin:approve--> [APPROVED] --visible to clients
                              --admin:reject--> [REJECTED] --hidden + reason
```

---

## Authentication Headers

All requests (except public event search) require these headers:

```http
X-User-Id: user123
X-User-Role: CLIENT|COMPANY|ADMIN
```

These are set by the `UserContextMiddleware` after Keycloak authentication.

---

## Debug Endpoint

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/eventhandler/debug/headers` | View request headers (for debugging) |

