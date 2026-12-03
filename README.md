# OO Development: Student Projects and Exercises

Keep all your course .NET projects in this repository, including examples and Campus Lending. Chapters 2–7 provide **23 exercise solutions with xUnit test projects**; create the console apps yourself.

**Requirements:** .NET 10 SDK, Git, and internet access for the first package restore. Keep `global.json` unchanged.

## Folders

| Folder | Contents |
| :--- | :--- |
| [Examples](Examples/) | Setup apps, syntax labs, and small examples; one subfolder per project. |
| [CampusLending](CampusLending/) | Guided object app, tests, and web projects for Chapters 3–10. |
| [Chapter01](Chapter01/) | Included CSharpBasics starter and standalone typed-calculation apps. |
| `Chapter02/`–`Chapter07/` | Supplied exercise solutions and tests, plus your apps. |
| [Chapter08](Chapter08/) | Libraries and sibling test projects. |
| [Chapter09](Chapter09/) | MVC apps and sibling test projects. |
| [Chapter10](Chapter10/) | Persistence apps, sibling tests, and local EF tool manifest. |
| [ExtraPractice](ExtraPractice/) | Optional extra exercises. |
| [PersonalProject](PersonalProject/) | Optional personal project. |

Chapters 1 and 2 include the CSharpBasics and CSharpMethods guided starters. Create independent exercise projects in the appropriate folder using the course's start steps. For Chapters 2–7, follow the local exercise README: its setup commands start from the repository root. Open the whole exercise folder in VS Code so both the app and tests are visible.

For Campus Lending, use `CampusLending/` as the shared parent. The Chapter 3 equipment starter is already included at `CampusLending/CampusLending/CampusLending.csproj`; implement its TODOs using the course instructions. Its test and web projects go beside the inner app folder when introduced later. If you already created projects elsewhere, move them into the matching repository folder and preserve their relative references.

## Commit and Push

Clone your teacher-provided personal repository. If none is provided, fork the [starter repository](https://github.com/mcloots/itf-oo-development-exercises) on GitHub and clone your fork. Use this same repository for all course projects.

After each lesson or working step, run from the **repository root**:

```bash
git status
git add .
git diff --cached --stat
git commit -m "Complete Campus Lending borrowing actions"
git push
```

Review the staged files and choose a message describing your changes. Include source files, project/solution files, EF migrations, model snapshots, and local tool manifests. Build output and local databases are ignored. Keep secrets out of committed files. Optional projects remain optional; push them if you work on them.

## Test Feedback

- **Build error:** check the project path, namespace, required members, and accessibility. In Chapter 2, put `public static` calculation methods beside `Main` and keep `Chapter02/Directory.Build.props`.
- **Failing test:** compare the expected and actual results, fix your code, and rerun.
- **Passing tests:** also check console output, UML, explanations, and the required approach against the course assignment.

Keep the supplied tests unchanged. Use each exercise README's run and test commands from that exercise folder. These commands work in PowerShell, Bash, and zsh.

## Exercises

| Chapter | Project | Exercise |
| :--- | :--- | :--- |
| 2 | [Ch02ParcelDelivery](Chapter02/Ch02ParcelDelivery/) | Parcel Delivery Quote |
| 2 | [Ch02MuseumAdmission](Chapter02/Ch02MuseumAdmission/) | Museum Admission |
| 2 | [Ch02WaterBill](Chapter02/Ch02WaterBill/) | Water Use Estimate |
| 2 | [Ch02ProgressReport](Chapter02/Ch02ProgressReport/) | Diagnose a Wrong Progress Report |
| 3 | [Ch03WaterBottle](Chapter03/Ch03WaterBottle/) | A Refillable Water Bottle |
| 3 | [Ch03LunchOrder](Chapter03/Ch03LunchOrder/) | A Lunch Order That Owns Its Total |
| 3 | [Ch03ToolLoan](Chapter03/Ch03ToolLoan/) | A Tool Loan with Allowed Actions |
| 3 | [Ch03ScoreCounter](Chapter03/Ch03ScoreCounter/) | A Score Counter and an Unexpected Shared Change |
| 4 | [Ch04RoomTemperatures](Chapter04/Ch04RoomTemperatures/) | Room Temperatures: Properties and a Fixed Array |
| 4 | [Ch04GameShelf](Chapter04/Ch04GameShelf/) | A Board Game Shelf: Add, Find, and Remove |
| 4 | [Ch04RepairDesk](Chapter04/Ch04RepairDesk/) | A Repair Desk: Follow Associations and Calculate Totals |
| 4 | [Ch04WorkshopRegistration](Chapter04/Ch04WorkshopRegistration/) | Workshop Registration: Protect a Collection's Rules |
| 5 | [Ch05LibraryQueries](Chapter05/Ch05LibraryQueries/) | Library Recommendations: Filter, Sort, and Project |
| 5 | [Ch05DeliveryQueries](Chapter05/Ch05DeliveryQueries/) | Delivery Planning: Count, Any, and the Next Match |
| 5 | [Ch05LoanQueries](Chapter05/Ch05LoanQueries/) | Tool Loans: Query Through an Association |
| 5 | [Ch05QueryResults](Chapter05/Ch05QueryResults/) | Equipment Availability: A New List Is Not New Objects |
| 6 | [Ch06Parcels](Chapter06/Ch06Parcels/) | Parcel Prices: One Shared Calculation |
| 6 | [Ch06Equipment](Chapter06/Ch06Equipment/) | Rental Equipment: Different Pricing Rules |
| 6 | [Ch06StudioBookings](Chapter06/Ch06StudioBookings/) | Studio Bookings: Inheritance and Association |
| 6 | [Ch06PrinterPlanning](Chapter06/Ch06PrinterPlanning/) | Printer Planning: Keep Your Functional Programming Skills |
| 7 | [Ch07Account](Chapter07/Ch07Account/) | Bank Account: Refuse a Withdrawal |
| 7 | [Ch07Booking](Chapter07/Ch07Booking/) | Seat Booking: Protect Capacity |
| 7 | [Ch07Stock](Chapter07/Ch07Stock/) | Stock Item: Keep the Last Valid Quantity |
