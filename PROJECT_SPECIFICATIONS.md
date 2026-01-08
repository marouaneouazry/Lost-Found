# Lost & Found Railway System - Project Specifications

## 📋 Project Overview

**Project Name:** Lost & Found Railway System  
**Version:** 1.0  
**Development Year:** 2026  
**Target Platform:** Web Application  
**Primary Language:** ASP.NET Core 8.0 with Razor Pages  

## 🎯 Project Purpose

A comprehensive web-based lost and found management system for the Morocco Railway Network (ONCF). The system helps passengers report lost items, found items, and manage claims through an intuitive interface with multilingual support.

## 🛠️ Technology Stack

### **Backend Framework**
- **ASP.NET Core 8.0** - Modern web framework
- **Razor Pages** - Page-based programming model
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Primary database

### **Frontend Technologies**
- **Bootstrap 5** - CSS framework for responsive design
- **HTML5 & CSS3** - Markup and styling
- **JavaScript ES6+** - Client-side functionality
- **Font Awesome** - Icon library

### **Authentication & Authorization**
- **ASP.NET Core Identity** - User management
- **Role-based Authorization** - Admin/User roles
- **External Authentication** - Social login support (configured but disabled)

### **Email Services**
- **MailKit** - Email sending library
- **Gmail SMTP** - Email delivery service
- **HTML Email Templates** - Professional email formatting

### **Development Tools**
- **Visual Studio 2022** - Primary IDE
- **SQL Server Management Studio** - Database administration
- **Git** - Version control
- **PowerShell** - Command-line operations

## 🏗️ System Architecture

### **Database Schema**
```sql
-- Core Tables
- Users (ASP.NET Identity)
- LostItems
- FoundItems
- Bookings (Claims)
- Trains
- Stations
```

### **Key Features**
- **Lost Item Reporting** - Users can report lost items with details
- **Found Item Reporting** - Users can report found items
- **Claim Management** - Users can claim found items
- **Admin Dashboard** - Administrative oversight
- **Email Notifications** - Automated claim status updates
- **Multilingual Support** - English, French, Arabic
- **Dark Mode** - Theme switching capability
- **Responsive Design** - Mobile-friendly interface

## 🌐 Frontend Features

### **Design System**
- **Modern Card-Based UI** - Consistent card layouts
- **Hero Sections** - Gradient backgrounds with images
- **Animated Statistics** - Counter animations on scroll
- **Hover Effects** - Interactive elements with smooth transitions
- **Rounded Buttons** - Modern pill-style buttons
- **Shadow Effects** - Depth and visual hierarchy

### **User Experience**
- **Scroll Animations** - Elements appear on scroll
- **Smooth Transitions** - All interactions animated
- **Color-Coded Status** - Visual status indicators
- **Icon Integration** - Visual cues throughout
- **Progressive Enhancement** - Works without JavaScript

### **Responsive Design**
- **Mobile-First Approach** - Optimized for all devices
- **Flexible Grid System** - Bootstrap 12-column grid
- **Touch-Friendly** - Large tap targets on mobile
- **Adaptive Layouts** - Content reorganizes on smaller screens

## 🌍 Multilingual Support

### **Supported Languages**
1. **English (EN)** - Primary language
2. **Français (FR)** - French language
3. **العربية (AR)** - Arabic language (RTL support)

### **Translation System**
- **JavaScript-Based** - Client-side language switching
- **LocalStorage Persistence** - Remembers user preference
- **Dynamic Content Updates** - No page refresh required
- **Comprehensive Coverage** - All UI elements translated

### **RTL Support**
- **Automatic RTL Layout** - Arabic text flows right-to-left
- **Mirrored Elements** - Proper alignment for RTL languages
- **Consistent Styling** - Maintains design integrity

## 🎨 Design System

### **Color Palette**
- **Primary Blue** - `#007bff` (actions, links)
- **Success Green** - `#28a745` (found items, success states)
- **Danger Red** - `#dc3545` (lost items, warnings)
- **Warning Yellow** - `#ffc107` (pending states)
- **Info Blue** - `#17a2b8` (information)
- **Neutral Grays** - `#6c757d`, `#495057` (text, borders)

### **Typography**
- **Font Family** - System fonts (sans-serif)
- **Font Sizes** - Responsive scale (1rem to 3rem)
- **Font Weights** - 300, 400, 500, 600, 700
- **Line Heights** - 1.5 for readability

### **Spacing System**
- **Base Unit** - 0.25rem (4px)
- **Scale** - 0.25rem, 0.5rem, 1rem, 1.5rem, 2rem, 3rem
- **Components** - Consistent margin/padding classes

## 📊 Database Design

### **Entity Relationships**
```
Users (1:N) LostItems
Users (1:N) FoundItems
Users (1:N) Bookings
FoundItems (1:N) Bookings
Trains (1:N) LostItems
Trains (1:N) FoundItems
Stations (1:N) Trains
```

### **Key Fields**
- **LostItems**: Title, Description, Location, Date, Status, TrainID, UserID
- **FoundItems**: Title, Description, Location, Date, Status, TrainID, UserID
- **Bookings**: Status, BookingDate, FoundItemID, UserID
- **Trains**: TrainNumber, DepartureCity, ArrivalCity

## 🔐 Security Features

### **Authentication**
- **User Registration** - Email-based account creation
- **Password Policies** - Secure password requirements
- **Login/Logout** - Session management
- **Remember Me** - Persistent sessions

### **Authorization**
- **Role-Based Access** - Admin vs User permissions
- **Page-Level Security** - Authorized access only
- **API Protection** - Secure endpoints

### **Data Protection**
- **Input Validation** - Server-side validation
- **SQL Injection Prevention** - Parameterized queries
- **XSS Protection** - Output encoding
- **CSRF Protection** - Form tokens

## 📧 Email System

### **Configuration**
- **SMTP Server**: Gmail SMTP
- **Port**: 587 with TLS
- **Authentication**: App-specific password
- **From Address**: marouane.ouazry@gmail.com

### **Email Templates**
- **Claim Approval** - Success notification with collection instructions
- **Claim Rejection** - Rejection notification with contact info
- **HTML Formatting** - Professional email design
- **Multilingual Content** - Language-appropriate emails

## 🚀 Performance Optimizations

### **Frontend**
- **Lazy Loading** - Images load on scroll
- **Minified Assets** - Optimized CSS/JS
- **Caching Strategy** - Browser caching headers
- **Image Optimization** - Compressed images

### **Backend**
- **Database Indexing** - Optimized queries
- **Async Operations** - Non-blocking I/O
- **Connection Pooling** - Database connection management
- **Output Caching** - Frequently accessed data

## 🔧 Development Workflow

### **Version Control**
- **Git Repository** - Source code management
- **Branch Strategy** - Feature branches
- **Commit Messages** - Descriptive commit history
- **Code Reviews** - Quality assurance

### **Testing Strategy**
- **Unit Tests** - Business logic validation
- **Integration Tests** - Component interaction
- **User Acceptance** - End-to-end testing
- **Browser Testing** - Cross-browser compatibility

## 📱 Browser Compatibility

### **Supported Browsers**
- **Chrome 90+** - Primary development browser
- **Firefox 88+** - Alternative browser
- **Safari 14+** - macOS and iOS
- **Edge 90+** - Windows default browser
- **Mobile Browsers** - Chrome Mobile, Safari Mobile

### **Progressive Enhancement**
- **Core Functionality** - Works without JavaScript
- **Enhanced Features** - Modern browser capabilities
- **Graceful Degradation** - Fallbacks for older browsers

## 🌟 Future Enhancements

### **Planned Features**
- **Mobile Application** - Native iOS/Android apps
- **Real-Time Notifications** - WebSocket updates
- **Advanced Search** - Full-text search capabilities
- **Analytics Dashboard** - Usage statistics and insights
- **API Integration** - Third-party service connections

### **Scalability Considerations**
- **Load Balancing** - Multiple server instances
- **Database Sharding** - Horizontal scaling
- **CDN Integration** - Global content delivery
- **Microservices** - Service-oriented architecture

## 📞 Contact & Support

### **Development Team**
- **Lead Developer**: Marouane Ouazry
- **Email**: marouane.ouazry@gmail.com
- **Project Repository**: Available upon request

### **Technical Support**
- **Documentation**: Comprehensive inline documentation
- **Code Comments**: Clear and maintainable code
- **Error Handling** - User-friendly error messages
- **Logging System** - Application monitoring

---

## 📄 File Structure

```
projet-dotnet/
├── Pages/                    # Razor Pages
│   ├── Index.cshtml          # Home page
│   ├── Help.cshtml           # Help page
│   ├── MyReports/            # User reports
│   ├── LostItems/            # Lost item management
│   └── FoundItems/           # Found item management
├── Areas/
│   └── Identity/            # Authentication
│       └── Pages/Account/    # Account management
├── Models/                   # Data models
├── Services/                 # Business logic
├── wwwroot/                  # Static assets
│   ├── css/                # Stylesheets
│   ├── js/                 # JavaScript files
│   ├── lib/                # Third-party libraries
│   └── pic/                # Images
└── projet dotnet.csproj      # Project file
```

---

*Last Updated: January 2026*  
*Version: 1.0*
