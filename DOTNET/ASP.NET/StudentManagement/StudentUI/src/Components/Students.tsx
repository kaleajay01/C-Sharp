import { useState } from "react";
import type { Student } from "../Entities/Student";
import { getAllStudents } from "../Services/StudentService";

function Students() {
    const [students, setStudents] = useState<Student[]>([]);
    const [id, setId] = useState("");
    const [message, setMessage] = useState("");
    async function loadStudents() {
        try {
            const data = await getAllStudents();
            setStudents(data);
            setMessage("");
        }
        catch {
            setStudents([]);
            setMessage("Unable to load students");
        }
    }

    return (
        <div>
            <h2>Student Management System</h2>
            <button onClick={loadStudents}>
                Get All Students
            </button>
            <br /><br />
            <input type="number" placeholder="Enter Student ID" value={id} onChange={(e) => setId(e.target.value)}/>
            <p>{message}</p>
            <table border={1} cellPadding={10}>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Name</th>
                        <th>City</th>
                    </tr>
                </thead>
                <tbody>
                    {students.map((student) => (
                        <tr key={student.id}>
                            <td>{student.id}</td>
                            <td>{student.name}</td>
                            <td>{student.city}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}
export default Students;