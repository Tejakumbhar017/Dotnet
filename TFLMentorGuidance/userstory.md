# Epic: Manage Student–Mentor Assignments

**Epic ID:** MG-001  
**Epic Name:** Manage Student–Mentor Assignments  
**Priority:** High

**Epic Description:**

As a **Mentor Coordinator**, I want to assign active mentors to active students and track assignment changes, so that every active student has a clearly identified primary mentor and the complete assignment history is preserved.

---

## User Story 1: View Mentor Assignment Dashboard

**Story ID:** MG-001-FE  
**Story Name:** View Mentor Assignment Dashboard  
**User Role:** Mentor Coordinator

**User Story:**

As a **Mentor Coordinator**, I want to view a dashboard showing active students, active mentors, unassigned students, and current assignments, so that I can identify assignment requirements and manage mentor allocation efficiently.

### Acceptance Criteria

1. The dashboard must load active students, active mentors, and mentor assignment history from the backend API.
2. The dashboard must display:
   - Total active students.
   - Total active mentors.
   - Total unassigned students.
   - Total current primary assignments.
3. Each active student must display their name, student ID, and current primary mentor or an unassigned status.
4. The coordinator must be able to select an active student from a dropdown.
5. The coordinator must be able to select an active mentor from a dropdown.
6. The coordinator can enter optional assignment notes.
7. The coordinator must be able to submit the mentor assignment.
8. The dashboard must display a success message after a successful assignment.
9. The dashboard must display an appropriate error message if an assignment fails.
10. After successful assignment, the dashboard must refresh the student list, summary counts, and assignment history.
11. The assignment history must display:
    - Student name.
    - Mentor name.
    - Assignment type.
    - Assignment start date.
    - Assignment end date, if applicable.
    - Assignment status (Active or Ended).

---

## User Story 2: Assign a Primary Mentor to a Student

**Story ID:** MG-001-BE  
**Story Name:** Assign Primary Mentor  
**User Role:** Mentor Coordinator

**User Story:**

As a **Mentor Coordinator**, I want the system to validate and record primary mentor assignments through an API, so that only valid mentors are assigned to active students and assignment history is maintained.

### Acceptance Criteria

1. The API must provide a list of active students.
2. The API must provide a list of active mentors.
3. The API must provide the complete mentor assignment history.
4. The API must accept a student ID, mentor ID, and optional assignment notes.
5. The system must verify that the selected student exists and is active.
6. The system must verify that the selected mentor exists and is active.
7. A student must have only one active primary mentor assignment at a time.
8. If the same mentor is already assigned to the student, the system must reject the duplicate assignment.
9. If a different mentor is assigned to a student who already has an active primary mentor, the system must:
   - End the previous assignment.
   - Record its end date and time.
   - Create a new primary assignment.
   - Preserve the previous assignment history.
10. Each assignment record must contain:
    - Assignment ID.
    - Student ID.
    - Mentor ID.
    - Assignment type.
    - Start date and time.
    - Optional assignment notes.
    - End date and time (nullable).
11. Assignment data must be saved permanently in the JSON data file.
12. Invalid student or mentor requests must return HTTP 400 Bad Request.
13. Duplicate assignments must return HTTP 409 Conflict.
14. Successful assignments must return HTTP 200 OK with a success message.

---

## Business Rules

| Rule ID | Business Rule |
|---|---|
| BR-01 | Only active students can receive a primary mentor. |
| BR-02 | Only active mentors can be assigned. |
| BR-03 | A student can have only one active primary mentor at a time. |
| BR-04 | A student cannot be assigned the same active mentor again. |
| BR-05 | Reassignment must end the previous assignment before creating a new one. |
| BR-06 | Previous assignment records must never be deleted during reassignment. |
| BR-07 | The assignment end date must remain NULL while the assignment is active. |
| BR-08 | Assignment notes are optional. |

---

## API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/students/active` | Get active students |
| GET | `/api/mentors/active` | Get active mentors |
| GET | `/api/mentor-assignments` | Get assignment history |
| POST | `/api/mentor-assignments/primary` | Assign or reassign primary mentor |

---

## Definition of Done

- Frontend dashboard is implemented in React.
- Backend APIs are implemented in ASP.NET Core.
- React communicates with the backend using the Fetch API.
- Active student and mentor data loads correctly.
- Primary mentor assignment and reassignment work correctly.
- Assignment history is preserved in the JSON file.
- Success and error responses are displayed correctly.
- All acceptance criteria are tested successfully.

**Expected Outcome:** Every active student can be associated with one active primary mentor, and the coordinator can view and track all assignment changes.