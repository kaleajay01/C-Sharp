import type { Student, StudentInput } from "../Models/Student"; 

const apiUrl = "http://localhost:5117/api/students";


//get All Student
export async function getAllStudent(): Promise<Student[]>{
    const response = await fetch(apiUrl);

    if(!response.ok){
        throw new Error("Failed to load student");
    }
    return await response.json();
}


//get Student By ID
export async function getStudentById(id: number): Promise<Student>{
    const response = await fetch(apiUrl + "/" + id);

    if(!response.ok){
        throw new Error("Unable to retrieve student");
    }

    return await response.json();
}

//post Add Student
export async function addStudent(student: StudentInput){
    const response = await fetch(apiUrl,{
        method: "POST",
        headers:{
            "Content-Type":"application/json"
        },
        body: JSON.stringify(student)
    });

    return response.ok;
}

//put Update Student
export async function updateStudent(
    id: number,
    student: StudentInput
){
    const response = await fetch(apiUrl + "/" + id, {
        method: "PUT",
        headers:{
            "Content-Type":"application/josn"
        },
        body: JSON.stringify(student)
    });
    return response.ok;
}

//delete Student
export async function deleteStudent(id: number){
    const response = await fetch(apiUrl + "/" + id, {
        method: "DELETE"
    });
    return response.ok;
}