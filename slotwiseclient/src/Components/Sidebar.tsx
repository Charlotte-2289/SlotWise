import React from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import { 
  LayoutDashboard, 
  Box, 
  CalendarCheck, 
  User, 
  LogOut,
  Calendar
} from 'lucide-react';
import '../Styles/Sidebar.css';

const Sidebar: React.FC = () => {
  const navigate = useNavigate();

  const handleLogout = () => {
    // TODO: Add logout logic here
    navigate('/login');
  };

  return (
    <aside className="sidebar">
      <div className="sidebar-logo" onClick={() => navigate('/')}>
        <Calendar size={24} />
        <span>Slot<span className="brand-highlight">Wise</span></span>
      </div>

      <nav className="sidebar-nav">
        <NavLink to="/dashboard" className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}>
          <LayoutDashboard size={20} />
          <span>Dashboard</span>
        </NavLink>
        <NavLink to="/resources" className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}>
          <Box size={20} />
          <span>Browse Resources</span>
        </NavLink>
        <NavLink to="/my-reservations" className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}>
          <CalendarCheck size={20} />
          <span>My Reservations</span>
        </NavLink>
        <NavLink to="/profile" className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}>
          <User size={20} />
          <span>Profile</span>
        </NavLink>
      </nav>

      <div className="sidebar-footer">
        <button onClick={handleLogout} className="logout-btn">
          <LogOut size={20} />
          <span>Logout</span>
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;