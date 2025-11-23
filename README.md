\# Sistem Paket Lesson Pelajar



A comprehensive learning package management system built with VB.NET and MySQL, designed to facilitate course package purchases and management for students and administrators.



\## Description



Sistem Paket Lesson Pelajar is a desktop application that provides a complete platform for managing educational course packages. The system features two main roles: users (students) who can browse, purchase, and manage their course packages, and administrators who can manage users and course packages through an intuitive dashboard.



\### Key Features



\*\*For Users:\*\*

\- User registration and authentication

\- Browse available course packages

\- View detailed package information including price, modules, and certification status

\- Purchase packages using credit card payment (demo mode)

\- Manage user profile (update username and password)

\- View purchased packages and transaction history



\*\*For Administrators:\*\*

\- Secure admin authentication

\- Modern dashboard interface with card-based menu system

\- Complete CRUD operations for user management

\- Complete CRUD operations for course package management

\- Monitor system data and transactions



\### Technology Stack



\- \*\*Frontend:\*\* Windows Forms (VB.NET)

\- \*\*Backend:\*\* VB.NET (.NET 8.0)

\- \*\*Database:\*\* MySQL 5.7+

\- \*\*IDE:\*\* Visual Studio 2022



\## Prerequisites



Before running this application, ensure you have the following installed:



1\. Visual Studio 2022 or later with .NET Desktop Development workload

2\. .NET 8.0 SDK

3\. MySQL Server 5.7 or later

4\. MySQL Connector/NET (NuGet package will be restored automatically)



\## Database Setup



1\. Install and start MySQL Server on your local machine



2\. Update the database connection string in `DatabaseHelper.vb` if needed:

```vb

Private Shared connectionString As String = "server=localhost;database=sistem\_paket\_lesson;user=root;password=your\_password"

```



3\. Create the database by running the SQL script:

&nbsp;- Open MySQL Command Line or MySQL Workbench

&nbsp;  - Execute the `CreateDatabase.sql` file located in the `Database` folder

&nbsp;  - This will create the database schema and insert sample data



\## Installation and Running



1\. Clone this repository:

```bash

git clone https://github.com/Glenferdinza/sistempaketlessonbelajar.git

```



2\. Open the solution file `Sistem\_Paket\_Lesson\_Pelajar.sln` in Visual Studio 2022



3\. Restore NuGet packages:

&nbsp;  - Right-click on the solution in Solution Explorer

&nbsp;  - Select "Restore NuGet Packages"



4\. Build the solution:

&nbsp;  - Press `Ctrl + Shift + B` or

&nbsp;  - Go to Build > Build Solution



5\. Run the application:

&nbsp;  - Press `F5` or

&nbsp;  - Click the Start button in Visual Studio



\## Default Login Credentials



\*\*Admin Login:\*\*

\- Code: ADMIN001

\- Password: admin123



OR



\- Code: ADMIN002

\- Password: admin456



\*\*User Login:\*\*

\- Username: Admin

\- Password: Admin123



OR



\- Username: User1

\- Password: user123



\## Usage



\### For Users



1\. Launch the application and select "Login sebagai User"

2\. Login with existing credentials or register a new account

3\. Browse available course packages

4\. Click "View Offers" to see package details

5\. Click "Beli Paket" to purchase a package

6\. Fill in payment information or use "USE DUMMY CARD" for testing

7\. Confirm payment to complete the purchase



\### For Administrators



1\. Launch the application and select "Login sebagai Admin"

2\. Login with admin credentials

3\. From the dashboard, choose:

&nbsp;  - "KELOLA USER" to manage users (add, edit, delete)

&nbsp;  - "KELOLA PAKET" to manage course packages (add, edit, delete)

4\. Use the data grid to view and select records

5\. Use the form panel to input or modify data



\## Project Structure



```

Sistem\_Paket\_Lesson\_Pelajar/

|-- Database/

|   |-- CreateDatabase.sql   # Database creation script

|   |-- DatabaseHelper.vb    # Database connection helper

|

|-- Forms/

|   |-- Form1.vb      # Main entry form

|   |-- FormLoginUser.vb     # User login form

|   |-- FormLoginAdmin.vb    # Admin login form

|   |-- FormRegistrasi.vb    # User registration form

|   |-- FormPaketBundling.vb # Package catalog form

|   |-- FormDetailPaket.vb   # Package details form

| |-- FormPembayaran.vb    # Payment processing form

|   |-- FormProfilUser.vb    # User profile form

|   |-- FormDashboardAdmin.vb # Admin dashboard

| |-- FormKelolaUser.vb  # User management form

|   |-- FormKelolaPaket.vb   # Package management form

|

|-- UserSession.vb    # Session management class

|-- README.md     # This file

```



\## Database Schema



The system uses 6 main tables:



\- `admin` - Administrator credentials

\- `users` - User/student accounts

\- `paket` - Course packages

\- `transaksi` - Purchase transactions

\- `user\_paket` - User-owned packages

\- `user\_aktivitas` - User activity logs



\## Security Notes



This is a demonstration/educational project. For production use, please implement:



\- Password hashing (BCrypt or Argon2)

\- SSL/TLS for database connections

\- Input sanitization and validation

\- Real payment gateway integration

\- Session encryption

\- Error logging and monitoring



\## Known Limitations



\- Payment system uses dummy data for demonstration

\- No email verification for registration

\- No password recovery mechanism

\- Limited to local database deployment

\- Single-language support (Indonesian)



\## Future Enhancements



Potential improvements for future versions:



\- Integration with real payment gateways

\- Email notification system

\- Multi-language support

\- Mobile responsive design

\- Advanced reporting and analytics

\- Course progress tracking

\- Certificate generation

\- Dark mode theme



\## License



This project is created for educational purposes.



\## Created By



\*\*Glenferdinza\*\*



GitHub: https://github.com/Glenferdinza



---



For issues, questions, or contributions, please open an issue on the GitHub repository.

