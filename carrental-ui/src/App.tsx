
import { Routes, Route } from "react-router-dom";
import CreateForm from "./components/CreateForm";
import Search from "./components/search";

function App() {
  return (
    <Routes>
      <Route path="/" element={<Search />} />
      <Route path="/book" element={<CreateForm />} />
    </Routes>
  );
}

export default App;