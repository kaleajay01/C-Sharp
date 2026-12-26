import { useState, useEffect } from "react";

//define structure of student object in typescript
type Student = {
  id: number,
  name: string,
  city: string
};

function App(){

  //Array state 
  const [students, setStudents] = useState<Student[]>([]);

  //state variable(store the values entered in the textboxes)
  const [name, setName] = useState("");
  const [city, setCity] = useState("");
  const [editId, setEditId] = useState(0);
  const [search, setSearch] = useState("");
  const [selectedStudent, setSelectedStudent] = useState<Student | null>(null);

  //get all students
  async function getAllStudents() {
    const response = await fetch("http://localhost:5117/api/students");

    //Converts the JSON response received from the backend into JavaScript data.
    const data = await response.json();

    setStudents(data);
}

//post add student
async function addStudent(){

  if(name.trim() === "" || city.trim() === ""){
    alert("Enter name and city");
    return;
  }

  //Create a student Object
  const student ={
    name: name,
    city: city
  };

  const response = await fetch("http://localhost:5117/api/students",
    {
      method: "POST",
      headers:{
        "content-Type":"application/json"
      },
      body: JSON.stringify(student)
    }
  );

  if(response.ok){
    alert("Student added successfully");

    //clear textboxes for input fields
    setName("");
    setCity("");

    //refresh the existing student list and add the new student
    await getAllStudents();
  }
  else{
    alert("Failed to add student");
  }
}

//This function accepts a student ID of type number(Function Parameter)
async function deleteStudent(id: number){
  const response = await fetch("http://localhost:5117/api/students/" + id,{
    method: "DELETE"
  }
);

if(response.ok){
  alert("Studetn deleted seccessfully");

  await getAllStudents();
}
else{
  alert("Student could not be deleted");
}
}

//create editStudent() function
function editStudent(student: Student) {
  setEditId(student.id);
  setName(student.name);
  setCity(student.city);
}

//update student
async function updateStudent(){
  if(name.trim() === "" || city.trim() === ""){
    alert("Enter name and city");
    return;
  }

  const student = {
    name: name,
    city: city
  };

  const response = await fetch(
    "http://localhost:5117/api/students/" + editId,{
      method: "PUT",

      headers:{
        "Content-Type": "application/json"
      },
      body: JSON.stringify(student)
    }
  );

  if(response.ok){
    alert("Student updated successfully");

    setName("");
    setCity("");
    setEditId(0);

    await getAllStudents();
  }
  else{
    alert("Failed to update student");
  }
}

//get Student by id
async function getStudentById(id: number)
{
  const response = await fetch("http://localhost:5117/api/students/" +id);

  if(response.ok){
    const data = await response.json();

    setSelectedStudent(data);
  }
  else{
    setSelectedStudent(null);
    alert("Unable to retrieve student");
  }
}

//search the student
const filterStudent = students.filter((student)=>{
  return student.name.toLowerCase().includes(search.toLowerCase()) || student.city.toLowerCase().includes(search.toLowerCase());
});

useEffect(() =>{
  getAllStudents();
}, []);

return (
  <>
    <input placeholder="Enter Name"
      value={name} onChange={(e) => setName(e.target.value)}
    />

    <input placeholder="Enter City"
      value={city} onChange={(e) => setCity(e.target.value)}
    />

    <br />

    <button onClick={addStudent} disabled={editId !== 0}>
      Add Student
    </button>

    <button onClick={updateStudent} disabled={editId === 0}>
      Update Student
    </button>
    <br/>    
      <h2>Student List</h2>

      <input placeholder="Search by name or city"
        value={search} onChange={(e) => setSearch(e.target.value)}
      />

      {filterStudent.map((student) => (
        <p key={student.id}>

          {student.id} - {student.name} - {student.city}

          <button onClick={() => getStudentById(student.id)}>
            View Details
          </button>

          <button onClick={() => editStudent(student)}>
            Edit
          </button>

          <button onClick={() => deleteStudent(student.id)}>
            Delete
          </button>
        </p>
      ))}

      {/* selected student info */}
      {/* Conditional Rendering using the Logical AND operator */}
      {selectedStudent !== null && (
      <div>
        <h2>Student Details</h2>
        <p>Id: {selectedStudent.id}</p>
        <p>Name: {selectedStudent.name}</p>
        <p>City: {selectedStudent.city}</p>
        <button onClick={() => setSelectedStudent(null)}>
          Close
        </button>
      </div>
)}
  </>
);
}
// function App() {
  
//   const [name, setName] = useState("");
//   const [newName, setNewName] = useState("");

//   async function getName(){
    
//     const response = await fetch("http://localhost:5117/api/name");

//     const data = await response.text();

//     setName(data);
//   }

//   async function changeName(){

//     if(newName.trim() === ""){
//       alert("Please enter a name");
//       return;
//     }

//     const response = await fetch(
//       "http://localhost:5117/api/name/" + encodeURIComponent(newName.trim()),
//       {
//         method:"put"
//       }
//     );

//     if(!response.ok){
//       alert("Update failed");
//       return;
//     }

//     const data = await response.text();

//     setName(name);
//     setNewName("");
//   }

//   useEffect(() =>{
//     getName();
//   }, []);

//   return (
//     <>
//     <h1>Hello {name}</h1>
//                                                     //Data Binding          //event handling
//     <input type="text" placeholder="Enter NewName" value={newName} onChange={(e) => setNewName(e.target.value)}/>

//     <button onClick={changeName}>
//       Change Name
//     </button>
//     </>
//   );
// }

export default App;