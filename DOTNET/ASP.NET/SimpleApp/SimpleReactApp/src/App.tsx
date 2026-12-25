import { useState, useEffect } from "react";



function App() {
  
  const [name, setName] = useState("");
  const [newName, setNewName] = useState("");

  async function getName(){
    
    const response = await fetch("http://localhost:5117/api/name");

    const data = await response.text();

    setName(data);
  }

  async function changeName(){

    if(newName.trim() === ""){
      alert("Please enter a name");
      return;
    }

    const response = await fetch(
      "http://localhost:5117/api/name/" + encodeURIComponent(newName.trim()),
      {
        method:"put"
      }
    );

    if(!response.ok){
      alert("Update failed");
      return;
    }

    const data = await response.text();

    setName(name);
    setNewName("");
  }

  useEffect(() =>{
    getName();
  }, []);

  return (
    <>
    <h1>Hello {name}</h1>
                                                    //Data Binding          //event handling
    <input type="text" placeholder="Enter NewName" value={newName} onChange={(e) => setNewName(e.target.value)}/>

    <button onClick={changeName}>
      Change Name
    </button>
    </>
  );
}

export default App;