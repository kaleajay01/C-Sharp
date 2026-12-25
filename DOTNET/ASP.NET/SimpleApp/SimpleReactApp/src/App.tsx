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

useEffect(() =>{
  getAllStudents();
}, []);

return (
  <>
    <h1>Student Management System</h1>

    <input
      placeholder="Enter Name"
      value={name}
      onChange={(e) => setName(e.target.value)}
    />

    <input
      placeholder="Enter City"
      value={city}
      onChange={(e) => setCity(e.target.value)}
    />

    <button onClick={addStudent}>Add Student</button>

    <h2>Student List</h2>

    {students.map((student) => (
      <p key={student.id}>
        {student.id} - {student.name} - {student.city}
      </p>
    ))}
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