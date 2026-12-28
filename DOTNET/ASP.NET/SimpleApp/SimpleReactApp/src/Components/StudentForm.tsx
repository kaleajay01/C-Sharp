type Props = {
  name: string;
  city: string;
  editId: number;

  setName: (value: string) => void;
  setCity: (value: string) => void;

  onAdd: () => void;
  onUpdate: () => void;
  onCancel: () => void;
};

function StudentForm(props: Props) {

  return (
    <>
      <h2>
        {props.editId === 0 ? "Add Student" : "Edit Student"}
      </h2>

      <input type="text" placeholder="Enter Name" value={props.name}
        onChange={(e) => props.setName(e.target.value)}
      />

      <br />
      <br />

      <input type="text" placeholder="Enter City" value={props.city}
        onChange={(e) => props.setCity(e.target.value)}
      />

      <br />
      <br />

      {props.editId === 0 ? (

        <button onClick={props.onAdd}>
          Add Student
        </button>

      ) : (

        <>
          <button onClick={props.onUpdate}>
            Update Student
          </button>

          <button onClick={props.onCancel}>
            Cancel
          </button>
        </>

      )}

    </>
  );
}

export default StudentForm;