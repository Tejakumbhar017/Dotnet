
import { useEffect, useState } from "react";

import Header from "./components/Header";
import StatCard from "./components/StatCard";
import StudentList from "./components/StudentList";
import AssignmentForm from "./components/AssignmentForm";
import AssignmentHistory from "./components/AssignmentHistory";

import "./App.css";

function App() {

  const [students, setStudents] = useState([]);
  const [mentors, setMentors] = useState([]);
  const [assignments, setAssignments] = useState([]);

  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  // 1. GET: Fetch active students
  async function getStudents() {
    try {
      const response = await fetch(
        "http://localhost:5062/api/students/active"
      );

      if (!response.ok) {
        throw new Error("Failed to fetch students");
      }

      const data = await response.json();

      setStudents(data);

    } catch (error) {
      setMessage(error.message);
    }
  }

  // 2. GET: Fetch active mentors
  async function getMentors() {
    try {
      const response = await fetch(
        "http://localhost:5062/api/mentors/active"
      );

      if (!response.ok) {
        throw new Error("Failed to fetch mentors");
      }

      const data = await response.json();

      setMentors(data);

    } catch (error) {
      setMessage(error.message);
    }
  }

  // 3. GET: Fetch assignment history
  async function getAssignments() {
    try {
      const response = await fetch(
        "http://localhost:5062/api/mentor-assignments"
      );

      if (!response.ok) {
        throw new Error("Failed to fetch assignments");
      }

      const data = await response.json();

      setAssignments(data);

    } catch (error) {
      setMessage(error.message);
    }
  }

  // Load all data
  async function loadDashboard() {
    await Promise.all([
      getStudents(),
      getMentors(),
      getAssignments()
    ]);
  }

  // Call APIs when component loads
  useEffect(() => {
    loadDashboard();
  }, []);

  // Calculate dashboard summary
  const activeAssignments = assignments.filter(
    (a) => a.endedAt == null
  );

  const assignedStudentIds = activeAssignments.map(
    (a) => a.studentId
  );

  const unassignedStudents = students.filter(
    (s) => !assignedStudentIds.includes(s.id)
  );

  // 4. POST: Assign primary mentor
  async function handleAssign(event) {

    event.preventDefault();

    const form = event.currentTarget;
    const formData = new FormData(form);

    const requestData = {
      studentId: Number(formData.get("studentId")),
      mentorId: Number(formData.get("mentorId")),
      assignmentNotes: formData.get("assignmentNotes")
    };

    setLoading(true);
    setMessage("");

    try {

      const response = await fetch(
        "http://localhost:5062/api/mentor-assignments/primary",
        {
          method: "POST",

          headers: {
            "Content-Type": "application/json"
          },

          body: JSON.stringify(requestData)
        }
      );

      const result = await response.json();

      if (!response.ok) {
        throw new Error(result.message || "Assignment failed");
      }

      setMessage(result.message);

      form.reset();

      // Refresh data after successful assignment
      await loadDashboard();

    } catch (error) {

      setMessage(error.message);

    } finally {

      setLoading(false);

    }
  }

  return (
    <>
      <Header />

      <main className="dashboard">

        <div className="page-heading">
          <div>
            <p className="eyebrow">MENTOR MANAGEMENT</p>

            <h1>Mentor Assignment Dashboard</h1>

            <p>
              Manage primary mentor assignments for active students.
            </p>
          </div>
        </div>

        {/* Dashboard summary */}

        <section className="stats-grid">

          <StatCard
            title="Active Students"
            value={students.length}
            description="Students in your directory"
          />

          <StatCard
            title="Active Mentors"
            value={mentors.length}
            description="Available active mentors"
          />

          <StatCard
            title="Unassigned Students"
            value={unassignedStudents.length}
            description="Students needing a mentor"
          />

          <StatCard
            title="Current Assignments"
            value={activeAssignments.length}
            description="Active assignments"
          />

        </section>

        {/* Student list and assignment form */}

        <section className="content-grid">

          <StudentList
            students={students}
            assignments={assignments}
            mentors={mentors}
          />

          <AssignmentForm
            students={students}
            mentors={mentors}
            onAssign={handleAssign}
            loading={loading}
          />

        </section>

        {/* API response message */}

        {message && (
          <div className="message">
            {message}
          </div>
        )}

        {/* Assignment history */}

        <AssignmentHistory
          assignments={assignments}
          students={students}
          mentors={mentors}
        />

      </main>
    </>
  );
}

export default App;
