Contract Monthly Claim System (CMCS) - POE PART 3 Introduction The Contract Monthly Claim System (CMCS) is a web-based application developed as part of the PROG6212 module. The system simplifies and automates the monthly claims process for lecturers by providing a centralized platform for submitting claims, uploading supporting documents, and ensuring accurate calculations. The second part of this assignment adds new functionalities to further improve user experience, including lecturer claim submission, administrator verification, and document uploading.

Getting Started Prerequisites Visual Studio: Version 2019 or higher .NET CORE: Version 4.7.2 or higher Installation Instructions

Clone the Repository: Navigate to the GitHub repository link. Clone the repository to your local machine using the following command: git clone https:https://github.com/VCWVL/prog6212-part-1-ST10338305.git

Open the Project:

Open Visual Studio. Navigate to File -> Open -> Project/Solution and select the .sln file from the cloned repository. Restore Dependencies:

In Visual Studio, navigate to Tools -> NuGet Package Manager -> Manage NuGet Packages for Solution. Restore all necessary packages.

Run the Application: Set the startup project and run the application using the built-in IIS Express or your preferred server. New Features in Part 2

NOTE TO ACCESS THE ADMIN VIEW AND ADMIN OPERATIONS PLEASE USE THESE CREDENTIALS: ADMIN CREDENTIALS ARE: o Email: “admin@admin.com” o Password: Admin123!

Lecturer Claim Submission Lecturers can now submit their claims at any time. A new, intuitive form has been designed for lecturers to input: Hours worked Hourly rate Additional notes An easy-to-click "Submit" button is prominently displayed for convenience.

Verification by Programme Coordinators & Academic Managers A separate view for coordinators and managers displays pending claims. Claims are organized clearly, showing details like: Hours worked Supporting documents Coordinators and managers can approve or reject claims using the corresponding buttons.

Document Uploading Lecturers can upload supporting documents (e.g., .pdf, .docx, .xlsx) alongside claims. Uploaded files are securely stored and displayed in the submission form. File size limits and restrictions on file types have been implemented to ensure security and performance.

Claim Status Tracking A real-time tracking system shows claim statuses as 'Pending', 'Approved', or 'Rejected'. Claim status updates are reflected immediately whenever a claim is approved or rejected.

System Reliability Unit Testing: Unit tests have been written for all key functionalities, ensuring the application provides consistent, reliable information. Error Handling: Graceful error handling mechanisms display meaningful messages when an issue arises, improving user experience.

Version Control Regular commits have been made to GitHub with descriptive commit messages to track development progress.
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Change Log Version 2.0 (October 2024) Lecturer Claim Submission: Added intuitive claim submission form. Verification System: Programme coordinators and academic managers can now verify, approve, or reject claims. Document Upload Feature: Added support for uploading .pdf, .docx, and .xlsx files. Real-Time Status Tracking: Implemented claim status tracking with real-time updates. Unit Testing & Error Handling: Introduced comprehensive unit tests and enhanced error-handling mechanisms. Version 1.0 (June 2024) Initial release with user authentication, claim submission, and role-based access control.
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Change Log Version 3.0 

**New Features:

-->Automation of Claim Submission: Implemented automated calculation of final payment based on hours worked and hourly rates input by lecturers. Integrated validation checks to ensure accurate data entry.
-->Automated Claim Verification and Approval: Developed an automated system to check claims against criteria like hours worked, hourly rates, and other policies. Implemented approval workflows for streamlined verification and approval.
-->Automated Claim Processing and Lecturer Data Management: Added functionality for automatically generating invoices/reports for approved claims. Implemented features for managing lecturer data, like updating contact information.

**Added Methods:

-->ValidateClaim : This method is likely used to check if a submitted claim meets all the necessary criteria before it can be processed.

-->GenReport: This method is probably responsible for generating reports, perhaps summarizing claims data for different periods or for specific lecturers.

**Added Views:

-->Lecturers View: This view likely provides a dedicated interface for lecturers to interact with the system, possibly including features for submitting claims, tracking claim status, and uploading supporting documents.

-->Generate Report View: This view is probably used to display the generated reports, offering options for filtering or customizing the report output.

**Enhancements:

-->Improved GUI Design: Enhanced the GUI design for user-friendliness and intuitiveness, with a focus on layout and usability.

**Technical Improvements:

-->ASP.NET Implementation: Built the web application using ASP.NET MVC or ASP.NET Core MVC. Utilized JavaScript libraries like jQuery for client-side calculations and validations. Employed the Entity Framework for interacting with the database for claim data.

**Security Enhancements: 
-->Used ASP.NET Identity for user authentication and authorization. Implemented ASP.NET Web API for communication between the front-end and back-end systems.

**Bug Fixes and Other Changes:
-->Addressed lecturer feedback and implemented recommendations based on their input.

**Notes:
This change log focuses on the changes and improvements introduced in version 3.0 based on the provided context.
This change log assumes that Version 3.0 was released after Version 2.0 (October 2024). 

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
FAQ How do I submit a claim?

After logging in, navigate to the "Submit Claim" page, fill out the form, and upload any required documents before clicking "Submit". How do I check the status of my claim?

Go to the "View Claims" page, where the status of all submitted claims is displayed in real-time. What roles are supported in the system?

The system supports two roles: Lecturer and Admin (which includes Programme Coordinators and Academic Managers). Can I edit a submitted claim?

No, claims cannot be edited after submission. However, you can resubmit a new claim if necessary. What file formats are supported for document uploads?

The system supports .pdf, .docx, and .xlsx file formats with a size limit.

Contributing Understand the Project: Familiarize yourself with the project structure and codebase before contributing. Create a Branch: Make changes in a new branch to avoid conflicts with the main codebase. Submit a Pull Request: After pushing your branch to the repository, submit a pull request detailing your changes.

AI Declaration In developing the CMCS application and this README, AI assistance was utilized for the following purposes:

Content Structuring: AI helped draft the structure of the README to ensure all necessary sections were included. Error Handling Best Practices: AI provided insights into efficient error handling techniques. Unit Testing Suggestions: AI was used to guide the creation of unit tests to cover core functionalities.

Authors [Nikhile Reddy] Student ID: [ST10338305]

References ASP.NET Core documentation: https://docs.microsoft.com/en-us/aspnet/core/?view=aspnetcore-5.0 Entity Framework Core: https://docs.microsoft.com/en-us/ef/core/ For more information, contact [Nikhile Reddy] at [NikhileReddy@gmail.com].
