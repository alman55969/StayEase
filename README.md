<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&color=1D9E75&height=200§ion=header&text=StayEase&fontSize=80&fontColor=ffffff&fontAlignY=38&desc=Hotel%20Booking%20%26%20Management%20System&descAlignY=58&descSize=22&descColor=C0EDD9" width="100%"/>

<br/>

[![C#](https://img.shields.io/badge/C%23-.NET%20Framework-1D9E75?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-534AB7?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-BA7517?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![ADO.NET](https://img.shields.io/badge/Data-ADO.NET-D85A30?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)

<br/>

> **An Airbnb-inspired multi-owner hotel booking & management desktop application**
> built with C# Windows Forms, .NET Framework, and SQL Server.

<br/>

[✨ Features](#-features) · [🏗 Architecture](#-architecture) · [🗃 Database](#-database-schema) · [🚀 Getting Started](#-getting-started) · [📸 Screenshots](#-screenshots) · [👥 Team](#-team)

<br/>

</div>

---

## 📖 About StayEase

**StayEase** is a full-featured hotel booking management system that connects hotel owners, customers, and a platform administrator on a single desktop application. Customers can browse available rooms, filter by price, location, rating and amenities, book rooms with a formal payment flow, and manage their bookings with a fair cancellation-and-refund policy. Hotel owners get a complete business dashboard to manage properties, rooms, staff, offers, and earnings. A SuperAdmin oversees the entire platform.

Built as the final project for **Object Oriented Programming 2 (CSC2210)** at **AIUB**.

---

## ✨ Features

<table>
<tr>
<td width="33%" valign="top">

### 👤 Customer
- Register & login with role selection
- Browse available rooms as card grid
- Filter by **location, type, price, guests & rating**
- View hotel reviews before booking
- Full **booking + payment flow**
- Payment methods: Cash, Card, bKash, Nagad
- View & **print booking receipt**
- Cancellation with **policy-based refund**
- Leave star rating & comment after stay
- **Export booking history** to CSV
- Edit profile — name, email, phone, password
- Rejection **notification badge** on home

</td>
<td width="33%" valign="top">

### 🏨 Hotel Owner
- Dashboard with **4 live stat cards**
- Add, edit & delete **multiple hotels**
- Room CRUD with **3-state toggle**
  - `Available` · `Booked` · `Reserved`
- View & manage all bookings
- **Accept / Reject / Complete** bookings
- Full refund on owner rejection
- View customer **special requests**
- Staff management with shift info
- Create **discount offers** with date ranges
- Date-filtered **earnings dashboard**
- Read guest reviews per hotel
- Owner profile settings

</td>
<td width="33%" valign="top">

### 🔐 SuperAdmin
- Platform-wide stat overview
- Create **new owner accounts**
- **Search, suspend & reinstate** owners
- Full cascade owner deletion
- Manage all customer accounts
- View **all bookings** across platform
- Date + status filters with **live revenue total**
- **Analytics:**
  - Top 5 hotels by revenue
  - Top 5 customers by spend
  - Booking status breakdown
- Suspended owners **blocked at login**

</td>
</tr>
</table>

---

## 🏗 Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                  Layer 1 — Presentation (WinForms)               │
│                                                                   │
│  Customer Forms        Owner Forms        SuperAdmin Forms        │
│  frmLogin              frmOwnerDashboard  frmSuperAdmin           │
│  frmRegister           frmOwnerProfile                            │
│  frmCustomerHome                                                  │
│  frmBooking  frmPayment  frmReceipt                               │
│  frmMyBookings  frmProfile  frmReviews                            │
└───────────────────────────┬─────────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────────┐
│                  Layer 2 — Helpers & Session                      │
│                                                                   │
│  SessionManager    DBHelper    PlaceholderHelper    GraphicsExt   │
└───────────────────────────┬─────────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────────┐
│                  Layer 3 — Data Access (ADO.NET)                  │
│                                                                   │
│  SqlConnection  SqlCommand  SqlDataAdapter  SqlTransaction        │
└───────────────────────────┬─────────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────────┐
│                  Layer 4 — SQL Server Database                    │
│                                                                   │
│  Users  Hotel  Room  Booking  Payment  Staff  Review  Offer       │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🗃 Database Schema

```sql
StayEaseDB
├── Users         (UserId PK, UserName, Email UK, Password, Phone, Address, Role, JoinDate)
├── Hotel         (HotelId PK, OwnerId FK→Users, HotelName, Location, Description, Rating)
├── Room          (RoomId PK, HotelId FK→Hotel, RoomType, Price, MaxGuests, Features, RoomStatus)
├── Booking       (BookingId PK, CustomerId FK→Users, RoomId FK→Room, CheckIn, CheckOut, TotalPrice, Status, SpecialRequest)
├── Payment       (PaymentId PK, BookingId FK→Booking, Amount, Method, RefundAmount, RefundNote)
├── Staff         (StaffId PK, HotelId FK→Hotel, StaffName, Role, Phone, Shift, IsAvailable)
├── Review        (ReviewId PK, CustomerId FK→Users, HotelId FK→Hotel, Rating, Comment, ReviewDate)
└── Offer         (OfferId PK, HotelId FK→Hotel, DiscountPercent, StartDate, EndDate, Description)
```

### Entity Relationships

```
USERS  ──< HOTEL    (one owner → many hotels)
HOTEL  ──< ROOM     (one hotel → many rooms)
HOTEL  ──< STAFF    (one hotel → many staff)
HOTEL  ──< OFFER    (one hotel → many offers)
HOTEL  ──< REVIEW   (one hotel → many reviews)
USERS  ──< BOOKING  (one customer → many bookings)
USERS  ──< REVIEW   (one customer → many reviews)
ROOM   ──< BOOKING  (one room → many bookings over time)
BOOKING ─── PAYMENT (one booking ↔ one payment)
```

---

## 💰 Cancellation & Refund Policy

| Days before Check-in | Customer Refund | Owner Keeps |
|:---:|:---:|:---:|
| 7+ days | **50%** | 50% |
| 2 – 6 days | **20%** | 80% |
| 1 day | **10%** | 90% |
| Same day | **0%** | 100% |
| Owner rejects | **100%** | 0% |

> All refunds are recorded in `Payment.RefundAmount` and reflected in both the customer's total spent and the owner's net earnings automatically.

---

## 🚀 Getting Started

### Prerequisites

| Tool | Version |
|---|---|
| Visual Studio | 2019 or later |
| .NET Framework | 4.7.2 |
| SQL Server | LocalDB / Express / Full |
| SQL Server Management Studio | Any recent version |

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/your-username/StayEase.git
cd StayEase
```

**2. Set up the database**

Open **SQL Server Management Studio**, connect to your server, open a New Query window and run the scripts in this order:

```
Database/Scripts/01_CreateTables.sql
Database/Scripts/02_AlterTables.sql
Database/Scripts/03_SeedData.sql
```

**3. Update the connection string**

Open `Helpers/DBHelper.cs` and update the server name to match your SSMS server:

```csharp
private static string connStr =
    @"Server=.\SQLEXPRESS;Database=StayEaseDB;Integrated Security=True;";
```

**4. Build and run**

```
Open StayEase.sln in Visual Studio
Press F5 or click the Start button
```

---

## 🔑 Default Test Accounts

| Role | Email | Password |
|---|---|---|
| 🔐 SuperAdmin | `admin@stayease.com` | `admin123` |
| 🏨 Owner 1 | `rahim@stayease.com` | `owner123` |
| 🏨 Owner 2 | `karim@stayease.com` | `owner456` |
| 👤 Customer 1 | `sara@gmail.com` | `customer123` |
| 👤 Customer 2 | `nabil@gmail.com` | `customer456` |
| 👤 Customer 3 | `abdulkarim@gmail.com` | `abdul1` |

---

## 📁 Project Structure

```
StayEase/
│
├── Forms/
│   ├── frmLogin.cs
│   ├── frmRegister.cs
│   ├── frmCustomerHome.cs
│   ├── frmBooking.cs
│   ├── frmPayment.cs
│   ├── frmReceipt.cs
│   ├── frmMyBookings.cs
│   ├── frmProfile.cs
│   ├── frmReviews.cs
│   ├── frmOwnerDashboard.cs
│   ├── frmOwnerProfile.cs
│   └── frmSuperAdmin.cs
│
├── Helpers/
│   ├── SessionManager.cs
│   ├── DBHelper.cs
│   ├── PlaceholderHelper.cs
│   └── GraphicsExtensions.cs
├── Screenshots/
│
├── .gitignore
├── README.md
├── Program.cs
├── App.config
├── sql.txt
├── StayEase_Project_Report.docx
└── StayEase.sln
```

---

## 📸 Screenshots

> *Screenshots are provided in the git upload.*

---

## 🛠 Key Implementation Highlights

**Transactional Booking Flow**
```csharp
using (SqlTransaction trans = conn.BeginTransaction())
{
    // 1. INSERT Booking
    // 2. INSERT Payment
    // 3. UPDATE Room SET RoomStatus = 'Booked'
    trans.Commit(); // all or nothing
}
```

**Session Management**
```csharp
public static class SessionManager
{
    public static int    UserId   { get; set; }
    public static string UserName { get; set; }
    public static string Role     { get; set; }
    public static void   Clear()  { ... }
}
```

**Refund Calculation**
```csharp
int daysLeft = (checkIn.Date - DateTime.Today).Days;
decimal refundPercent = daysLeft >= 7 ? 50
                      : daysLeft >= 2 ? 20
                      : daysLeft == 1 ? 10 : 0;
decimal refundAmount = Math.Round(totalPaid * refundPercent / 100, 2);
```

**Rounded UI Panels**
```csharp
private void RoundPanel(Panel pnl, int radius)
{
    var gp = new GraphicsPath();
    gp.AddArc(0, 0, radius, radius, 180, 90);
    // ... four arcs
    pnl.Region = new Region(gp);
}
```

---

## 🎓 Course Information

| Field | Details |
|---|---|
| University | American International University-Bangladesh (AIUB) |
| Course | Object Oriented Programming 2 | Dr. Iftekharul Mobin
| Course Code | CSC2210 |
| Semester | Spring 2025 |

---

## 👥 Team

<table align="center">
<tr>
<td align="center" width="200">
<br/>
<b>Md. Alman Khan Rafi</b><br/>
<sub>Student ID: 24-55969-1</sub><br/>
</td>
</tr>
</table>

---

## 🔮 Future Improvements

- [ ] Password hashing (BCrypt / SHA-256)
- [ ] Hotel and room image upload
- [ ] Email notifications for bookings and cancellations
- [ ] SSLCommerz payment gateway integration
- [ ] Charts and graphs on analytics dashboards
- [ ] Bangla language support
- [ ] Mobile companion app (MAUI)
- [ ] Online deployment via Azure SQL + WPF migration

---

## 📄 License

This project is submitted as academic coursework for AIUB CSC2210.
All rights reserved by the team members listed above.

---

<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&color=1D9E75&height=100§ion=footer" width="100%"/>

Made with ❤️ by the StayEase team · AIUB · CSC2210

</div>
