import React from 'react';
import { 
  Calendar, Star, Clock, CheckCircle2, Bell 
} from 'lucide-react';
import Sidebar from '../Components/Sidebar'; // Import the sidebar directly
import '../Styles/Dashboard.css';

const Dashboard: React.FC = () => {
  return (
    <div className="dashboard-layout">
      
      {/* Sidebar Component */}
      <Sidebar />

      {/* Main Content Area */}
      <div className="dashboard-main">
        
        {/* Topbar */}
        <header className="dashboard-topbar">
          <div className="topbar-right">
            <button className="notification-btn">
              <Bell size={20} />
            </button>
            <div className="user-profile">
              <div className="avatar">SC</div>
              <span className="user-name">Sharlotte Chauke</span>
            </div>
          </div>
        </header>

        {/* Dashboard Content */}
        <main className="dashboard-content">
          <div className="welcome-section">
            <h1>Welcome back, Sharlotte!</h1>
            <p>Find and book the perfect resource, anytime, anywhere.</p>
          </div>

          {/* Stats Cards */}
          <div className="stats-grid">
            <div className="stat-card">
              <div className="stat-icon blue"><Calendar size={24} /></div>
              <div className="stat-info">
                <span className="stat-label">My Reservations</span>
                <span className="stat-value">3</span>
                <a href="#all" className="stat-link">View All →</a>
              </div>
            </div>

            <div className="stat-card">
              <div className="stat-icon yellow"><Star size={24} /></div>
              <div className="stat-info">
                <span className="stat-label">Upcoming Bookings</span>
                <span className="stat-value">12</span>
                <a href="#browse" className="stat-link">Browse →</a>
              </div>
            </div>

            <div className="stat-card">
              <div className="stat-icon purple"><Clock size={24} /></div>
              <div className="stat-info">
                <span className="stat-label">Upcoming Bookings</span>
                <span className="stat-value">2</span>
                <a href="#schedule" className="stat-link">View Schedule →</a>
              </div>
            </div>

            <div className="stat-card">
              <div className="stat-icon green"><CheckCircle2 size={24} /></div>
              <div className="stat-info">
                <span className="stat-label">Total Bookings</span>
                <span className="stat-value">15</span>
                <a href="#history" className="stat-link">View History →</a>
              </div>
            </div>
          </div>

          {/* Bottom Section */}
          <div className="dashboard-bottom">
            <div className="upcoming-panel">
              <div className="panel-header">
                <h2>Upcoming Reservations</h2>
                <a href="#viewall" className="view-all-link">View All →</a>
              </div>
              <div className="reservation-item">
                <div className="res-icon"><Calendar size={20} /></div>
                <div className="res-details">
                  <h3>Meeting Room A</h3>
                  <p>Tomorrow, 10:00 AM - 11:00 AM</p>
                </div>
                <div className="res-status">
                  <span className="badge confirmed">Confirmed</span>
                  <button className="btn-view">View →</button>
                </div>
              </div>
            </div>

            <div className="quick-actions-panel">
              <div className="panel-header">
                <h2>Quick Actions</h2>
              </div>
              <div className="actions-list">
                <button className="action-btn primary">Book a Resource</button>
                <button className="action-btn secondary">View My Reservations</button>
              </div>
            </div>
          </div>
        </main>
      </div>
    </div>
  );
};

export default Dashboard;