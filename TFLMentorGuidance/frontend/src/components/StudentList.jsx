
function StudentList({ students, assignments, mentors }) {

  return (
    <div className="panel">

      <div className="panel-heading">
        <div>
          <h3>Active Students</h3>
          <p>{students.length} students in your directory</p>
        </div>

        <span className="count-badge">{students.length}</span>
      </div>

      <div className="student-list">

        {students.map((student) => {

          const assignment = assignments.find(
            (a) =>
              a.studentId === student.id &&
              a.endedAt == null
          );

          const mentor = mentors.find(
            (m) => m.id === assignment?.mentorId
          );

          return (
            <div className="student-item" key={student.id}>

              <div className="avatar">
                {student.name.charAt(0)}
              </div>

              <div className="student-info">
                <strong>{student.name}</strong>

                <small>
                  Student ID: {student.id}
                </small>

                <small>
                  {mentor
                    ? `Primary Mentor: ${mentor.name}`
                    : "Primary mentor not assigned"}
                </small>
              </div>

              <span className={
                mentor ? "assigned-status" : "pending-status"
              }>
                {mentor ? "Assigned" : "Pending"}
              </span>

            </div>
          );
        })}

      </div>

    </div>
  );
}

export default StudentList;
