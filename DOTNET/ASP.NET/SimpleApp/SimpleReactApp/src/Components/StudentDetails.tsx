import type { Student } from "../Models/Student";

type Props = {
    student: Student;
    onClose: () => void;
};

function StudentDetails(props: Props){
    return (
        <>
        <h2>Student Details</h2>

        <p>Id: {props.student.id}</p>

        <p>Name: {props.student.name}</p>

        <p>City: {props.student.city}</p>

        <button onClick={props.onClose}>
            Close
        </button>
        </>
    );
}

export default StudentDetails;