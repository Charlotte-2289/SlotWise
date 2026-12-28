import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { Calendar, Mail, Lock, Eye, EyeOff } from 'lucide-react';
import Header from '../Components/Header'; // Adjust path if needed
import '../Styles/Login.css';

const Login: React.FC = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  const handleLogin = (e: React.FormEvent) => {
    e.preventDefault();
    console.log('Logging in with:', { email, password });
    // TODO: Connect to backend here
    navigate('/');
  };

  return (
    <div className="login-page-wrapper">
      
      {/* 1. The Header stretching across the top */}
      <Header />

      {/* 2. The split screen container */}
      <div className="login-split-container">
        
        {/* Left Side - Dark Panel */}
        <div className="login-left">
          <Calendar size={140} strokeWidth={1.5} className="big-calendar" />
        </div>

        {/* Right Side - Form */}
        <div className="login-right">
          <h2 className="login-title">Welcome Back</h2>
          <p className="login-subtitle">Sign in to your account.</p>

          <form onSubmit={handleLogin} className="login-form">
            
            <div className="input-group">
              <Mail size={18} className="input-icon" />
              <input 
                type="email" 
                placeholder="Email Address" 
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required 
              />
            </div>

            <div className="input-group">
              <Lock size={18} className="input-icon" />
              <input 
                type={showPassword ? "text" : "password"} 
                placeholder="Password" 
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required 
              />
              <button 
                type="button" 
                className="toggle-password"
                onClick={() => setShowPassword(!showPassword)}
              >
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </div>

            <div className="form-options">
              <label className="remember-me">
                <input type="checkbox" />
                <span>Remember Me</span>
              </label>
              <a href="#forgot" className="forgot-link">Forgot Password?</a>
            </div>

            <button type="submit" className="btn-submit">
              Sign In
            </button>
          </form>

          <p className="register-prompt">
            Don't have an account? <Link to="/register" className="register-link">Register</Link>
          </p>
        </div>

      </div>
    </div>
  );
};

export default Login;