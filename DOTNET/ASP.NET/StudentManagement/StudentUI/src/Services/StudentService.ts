import type { Student } from "../Entities/Student";

export async function getAllStudents(): Promise<Student[]> {

    const response = await fetch("http://localhost:5000/students");

    if (!response.ok) {
        throw new Error("Failed to fetch students");
    }

    const data = await response.json();

    return data;
}