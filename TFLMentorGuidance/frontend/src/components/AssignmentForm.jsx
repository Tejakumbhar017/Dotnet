
function AssignmentForm({
  students,
  mentors,
  onAssign,
  loading
}) {

  return (
    <div className="panel">

      <div className="panel-heading">
        <div>
          <h3>Assign Primary Mentor</h3>
          <p>Connect an active student with a mentor.</p>
        </div>
      </div>

      <form onSubmit={onAssign}>

        <label>Select Student</label>

        <select name="studentId" required defaultValue="">
          <option value="">Choose a student</option>

          {students.map((student) => (
            <option key={student.id} value={student.id}>
              {student.name} (ID: {student.id})
            </option>
          ))}

        </select>

        <label>Select Mentor</label>

        <select name="mentorId" required defaultValue="">
          <option value="">Choose a mentor</option>

          {mentors.map((mentor) => (
            <option key={mentor.id} value={mentor.id}>
              {mentor.name}
            </option>
          ))}

        </select>

        <label>Assignment Notes</label>

        <textarea
          name="assignmentNotes"
          placeholder="Enter assignment notes..."
        />

        <button type="submit" disabled={loading}>
          {loading ? "Assigning..." : "Assign Primary Mentor"}
        </button>

      </form>

    </div>
  );
}

export default AssignmentForm;
