import React from 'react';
import { Routes, Route } from 'react-router-dom';
import Home from '../src/pages/Home'; // Adjust path if needed
import Login from '../src/pages/Login'; // Adjust path if needed
import Register from './pages/Register';
import Dashboard from './pages/Dashboard';
import Resources from './pages/Resources';
import CreateResource from './pages/CreateResource';
function App() {
  return (
    <Routes>
      {/* When the URL is exactly "/", show the Home page */}
      <Route path="/" element={<Home />} />
      
      {/* When the URL is "/login", show the Login page */}
      <Route path="/login" element={<Login />} />
      
      <Route path="/register" element ={<Register/>}/>

      <Route path="/dashboard" element ={<Dashboard/>}/>
      <Route path="/resources" element ={<Resources/>}/>
      <Route path="/createresource" element ={<CreateResource/>}/>
      {/* Add other pages here later, like Register or My Reservations */}
      {/* <Route path="/register" element={<Register />} /> */}
    </Routes>
  );
}

export default App;