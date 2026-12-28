import React from 'react';
import { useNavigate } from 'react-router-dom';
import { Search, Calendar, ShieldCheck, TrendingUp, CheckCircle2 } from 'lucide-react';
import '../Styles/Home.css'
import Header from '../Components/Header';
const Home: React.FC = () => {
  const navigate = useNavigate();

  return (
     <div className="app-wrapper">
      
      <Header /> {/* <--- Add the Header here */}

      <div className="home-container">
         {/* The rest of your Hero and Features code goes here... */}
               {/* Hero Section */}
      <section className="hero-section">
        <div className="hero-content">
          <h1 className="hero-title">
            Book. Manage.<br />Maximize.
          </h1>
          <p className="hero-subtitle">
            Find and book the perfect resource,<br />anytime, anywhere.
          </p>
          <div className="hero-actions">
            <button className="btn btn-primary" onClick={() => navigate('/resources')}>
              Get Started
            </button>
            <button className="btn btn-secondary" onClick={() => navigate('/about')}>
              Learn More
            </button>
          </div>
        </div>
        
        <div className="hero-illustration">
          <div className="calendar-graphic">
            <Calendar size={120} strokeWidth={1.5} className="calendar-icon" />
            <CheckCircle2 size={60} className="check-icon" />
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="features-section">
        <div className="feature-item">
          <div className="feature-icon-wrapper">
            <Calendar size={32} className="feature-icon" />
          </div>
          <h3 className="feature-title">Easy Booking</h3>
          <p className="feature-desc">Book resources in seconds</p>
        </div>

        <div className="feature-divider"></div>

        <div className="feature-item">
          <div className="feature-icon-wrapper">
            <ShieldCheck size={32} className="feature-icon" />
          </div>
          <h3 className="feature-title">Manage Resources</h3>
          <p className="feature-desc">Keep track with ease</p>
        </div>

        <div className="feature-divider"></div>

        <div className="feature-item">
          <div className="feature-icon-wrapper">
            <TrendingUp size={32} className="feature-icon" />
          </div>
          <h3 className="feature-title">Secure & Reliable</h3>
          <p className="feature-desc">Your data is protected</p>
        </div>
      </section>
      </div>

    </div>

  );
};

export default Home;