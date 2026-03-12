import { useEffect, useState } from "react";
import axios from "axios";
import Heading from "./components/Heading";
import BowlerTable from "./components/BowlerTable";

function App() {
  const [bowlers, setBowlers] = useState([]);

  useEffect(() => {
    axios
      .get("http://localhost:5226/Bowlers")
      .then((response) => {
        setBowlers(response.data);
      })
      .catch((error) => {
        console.error("Error fetching bowlers:", error);
      });
  }, []);

  return (
    <div className="App">
      <Heading />
      <BowlerTable bowlers={bowlers} />
    </div>
  );
}

export default App;