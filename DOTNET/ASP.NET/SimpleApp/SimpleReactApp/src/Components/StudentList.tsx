import type { Student } from "../Models/Student";

type Props = {
  students: Student[];
  onView: (id: number) => void;
  onEdit: (student: Student) => void;
  onDelete: (id: number) => void;
};

function StudentList(props: Props) {
  return (
    <>
      <h2>Student List</h2>

      <table>
        <thead>
          <tr>
            <th>Id</th>
            <th>Name</th>
            <th>City</th>
            <th>Action</th>
          </tr>
        </thead>

        <tbody>

          {props.students.map((student) => (

            <tr key={student.id}>

              <td>{student.id}</td>
              <td>{student.name}</td>
              <td>{student.city}</td>

              <td>

                <button onClick={() => props.onView(student.id)}>
                  View Details
                </button>

                <button onClick={() => props.onEdit(student)}>
                  Edit
                </button>

                <button onClick={() => props.onDelete(student.id)}>
                  Delete
                </button>

              </td>

            </tr>

          ))}

        </tbody>
      </table>
    </>
  );
}

export default StudentList;