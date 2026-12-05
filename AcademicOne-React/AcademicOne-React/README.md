# AcademicOne — Learning Ledger
React + Vite + Material UI + Axios frontend for Project 2 EF Core Code First.

## Run locally
1. Extract this folder alongside `project2` (not inside wwwroot).
2. Start the ASP.NET Core backend using the HTTPS profile. Verify https://localhost:7115/swagger/index.html opens and trust the local development certificate if necessary.
3. Open a terminal in this folder. Use Node.js 20.19+ or 22.12+.
4. Run `npm install`, then `npm run dev`.
5. Open http://localhost:5173. The backend CORS policy must allow exactly this origin.

The API base URL is in `.env`. Restart Vite after editing it. No teacher key or JWT signing secret is stored in frontend source. The teacher enters the configured registration key during registration. The session token is kept in sessionStorage for this local demo; server-side authorization remains mandatory.

## Verify
Register a student and teacher in the same department, log in as teacher, add/edit/delete a record, then log in as student to see own marks. Test invalid credentials, duplicate records and invalid marks. `npm run build` creates dist/.

API routes and request fields were matched to the original backend controllers and DTOs. Automated Jest/RTL and Selenium suites are not included yet. This frontend has not been run against your local SQL Server/API.
