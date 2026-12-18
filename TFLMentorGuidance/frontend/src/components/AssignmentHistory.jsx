
function AssignmentHistory({ assignments, students, mentors }) {

  function getStudentName(id) {
    return students.find((s) => s.id === id)?.name || `Student ${id}`;
  }

  function getMentorName(id) {
    return mentors.find((m) => m.id === id)?.name || `Mentor ${id}`;
  }

  return (
    <div className="panel history-panel">

      <div className="panel-heading">
        <div>
          <h3>Mentor Assignment History</h3>
          <p>View current and previous assignments.</p>
        </div>

        <span className="count-badge">
          {assignments.length}
        </span>
      </div>

      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Student</th>
              <th>Mentor</th>
              <th>Type</th>
              <th>Start Date</th>
              <th>Status</th>
            </tr>
          </thead>

          <tbody>
            {assignments.map((assignment) => (
              <tr key={assignment.id}>
                <td>{getStudentName(assignment.studentId)}</td>

                <td>{getMentorName(assignment.mentorId)}</td>

                <td>{assignment.assignmentType}</td>

                <td>
                  {new Date(assignment.startsAt).toLocaleDateString()}
                </td>

                <td>
                  <span className={
                    assignment.endedAt == null
                      ? "assigned-status"
                      : "pending-status"
                  }>
                    {assignment.endedAt == null
                      ? "Active"
                      : "Ended"}
                  </span>
                </td>
              </tr>
            ))}

            {assignments.length === 0 && (
              <tr>
                <td colSpan="5">No assignments available.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

    </div>
  );
}

export default AssignmentHistory;
