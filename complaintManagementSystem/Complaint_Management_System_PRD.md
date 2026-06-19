# Product Requirements Document
## Complaint Management System

**Organization:** IFFCO (Indian Farmers Fertiliser Cooperative Limited)
**Project Type:** Internship Project
**Document Version:** 1.0
**Date:** June 18, 2026

---

## 1. Overview

The Complaint Management System (CMS) is a web application that allows registered users to log complaints, track their status, and receive resolutions through a structured workflow. The system is built on the technology stack prescribed for this internship and follows a 3-layer architecture for separation of concerns.

## 2. Objective

To design and develop a centralized web-based platform that:
- Allows users to register and track complaints digitally instead of manual/paper-based processes.
- Routes complaints to the relevant department or resolver.
- Provides visibility into complaint status from registration to closure.
- Maintains a historical record of all complaints for reporting and audit purposes.

## 3. Scope

The system covers complaint registration, categorization, assignment, resolution, and closure, along with basic administration and reporting. It does not cover external integrations (e.g., SMS/email gateways, ERP systems) unless added as a future enhancement.

## 4. Technology Stack

| Component | Technology |
|---|---|
| Framework | ASP .NET Core 2.1 with MVC 3.1 |
| Language | C# |
| Markup/View Engine | Razor (.cshtml) |
| Data Access | Entity Framework Core |
| Database | Oracle 19c (V19.22) |
| Architecture Pattern | 3-Layer Architecture (Presentation, Business Logic, Data Access) |

## 5. System Architecture

The application follows the standard 3-layer architecture as prescribed:

- **Presentation Layer:** The user-facing Views (Razor pages) and Controllers that handle requests and render the UI.
- **Business Logic Layer:** Contains validation rules and the operational logic for complaint workflows (e.g., status transitions, assignment rules).
- **Data Access Layer:** Implemented via Entity Framework Core, responsible for all communication with the Oracle 19c database.

### MVC Mapping
- **Model:** Represents database entities (e.g., Complaint, User, Department).
- **View:** Razor pages (`.cshtml`) rendering the UI for each action.
- **Controller:** Handles incoming requests and coordinates between the Model and View.

### Folder Structure

```
ComplaintManagementSystem
 |---- wwwroot
 |---- Controllers
 |       |---- ComplaintController.cs
 |       |---- UserController.cs
 |       |---- AdminController.cs
 |---- Models
 |       |---- Complaint.cs
 |       |---- User.cs
 |       |---- Department.cs
 |       |---- Category.cs
 |---- Views
 |       |---- Complaint
 |       |---- User
 |       |---- Admin
```

## 6. User Roles

| Role | Description |
|---|---|
| Complainant | Registers complaints and tracks their status. |
| Resolver / Department Officer | Reviewed and resolves complaints assigned to their department. |
| Administrator | Manages users, departments, categories, and oversees all complaints. |

## 7. Functional Requirements

1. **User Authentication & Authorization** – Login and role-based access for Complainant, Resolver, and Admin.
2. **Complaint Registration** – Users can raise a complaint with details such as title, description, category, and optional attachment.
3. **Complaint Categorization** – Complaints are tagged under predefined categories/departments at the time of registration.
4. **Complaint Assignment** – Complaints are routed (manually or automatically) to the relevant department/resolver.
5. **Status Tracking** – Each complaint moves through defined statuses: Registered → In Progress → Resolved → Closed (with an optional Reopened state).
6. **Complaint Resolution** – Resolvers can add remarks, update status, and mark complaints as resolved.
7. **Notifications** – Users are notified in-app (and optionally via email) on status changes to their complaints.
8. **Reporting & Dashboard** – Admins can view complaint counts by status, category, and department, with basic filters.
9. **Admin Management** – Admins can manage master data: users, departments, and complaint categories.

## 8. Non-Functional Requirements

- **Performance:** Pages should load within acceptable response times under normal load.
- **Security:** Role-based access control; passwords stored using secure hashing.
- **Usability:** Simple, intuitive UI suitable for non-technical end users.
- **Maintainability:** Clear separation of layers to support future enhancements.
- **Scalability:** Designed to accommodate an increasing number of users and complaints over time.
- **Availability:** System should be accessible during standard working hours with minimal downtime.

## 9. Database Design (High-Level Entities)

| Entity | Key Fields |
|---|---|
| User | UserId, Name, Email, Role, DepartmentId |
| Department | DepartmentId, DepartmentName |
| Category | CategoryId, CategoryName |
| Complaint | ComplaintId, Title, Description, CategoryId, DepartmentId, RaisedBy, Status, CreatedDate, ResolvedDate |
| ComplaintRemark | RemarkId, ComplaintId, RemarkText, AddedBy, AddedDate |

*Relationships:* A User can raise multiple Complaints. A Complaint belongs to one Category and one Department. A Complaint can have multiple Remarks.

## 10. Assumptions

- The system is intended for internal use within IFFCO (employees/dealers as complainants).
- Complaint categories and departments are pre-configured by the Admin.
- Email/SMS notification integration is optional and not part of the initial release.
- Single-language (English) UI for the first version.

## 11. Future Enhancements

- Integration with email/SMS gateways for real-time alerts.
- Mobile-responsive or dedicated mobile app support.
- Advanced analytics and exportable reports (Excel/PDF).
- SLA-based auto-escalation of unresolved complaints.

---
*This document is based on the technology stack and architecture specified in the internship guidelines and may be revised as project requirements evolve.*
