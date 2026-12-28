import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Search, Calendar } from 'lucide-react';
import '../Styles/Header.css';

const Header: React.FC = () => {
  const navigate = useNavigate();

  return (
    <header className="site-header">
      <div className="header-container">
        {/* Logo */}
        <Link to="/" className="logo">
          <Calendar size={24} className="logo-icon" />
          <span className="logo-text">
            Slot<span className="logo-highlight">Wise</span>
          </span>
        </Link>

        {/* Navigation Links */}
        <nav className="nav-links">
          <Link to="/" className="nav-link active">Home</Link>
          <Link to="/resources" className="nav-link">Resources</Link>
          <Link to="/about" className="nav-link">About</Link>
          <Link to="/contact" className="nav-link">Contact</Link>
        </nav>

        {/* Right Side: Search & Auth Buttons */}
        <div className="nav-actions">
          <button className="icon-btn">
            <Search size={20} />
          </button>
          <button className="btn-outline" onClick={() => navigate('/login')}>Login</button>
          <button className="btn-solid" onClick={() => navigate('/register')}>Register</button>
        </div>
      </div>
    </header>
  );
};

export default Header;