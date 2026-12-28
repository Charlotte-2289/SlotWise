import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { Calendar, Mail, Lock, User, Eye, EyeOff } from 'lucide-react';
import Header from '../Components/Header'; 
import '../Styles/Register.css'; // Make sure to create this CSS file

const Register: React.FC = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  
  // Form state
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');

  const handleRegister = (e: React.FormEvent) => {
    e.preventDefault();
    
    if (password !== confirmPassword) {
      alert("Passwords do not match!");
      return;
    }

    // TODO: Connect this to your C# backend API later
    console.log('Registering with:', { fullName, email, password });
    
    // Navigate to login on success
    navigate('/login');
  };

  return (
    <div className="register-page-wrapper">
      <Header />

      <div className="register-split-container">
        
        {/* Left Side - Dark Panel */}
        <div className="register-left">
          <Calendar size={140} strokeWidth={1.5} className="big-calendar" />
        </div>

        {/* Right Side - Form */}
        <div className="register-right">
          <h2 className="register-title">Create Account</h2>
          <p className="register-subtitle">Join SlotWise today.</p>

          <form onSubmit={handleRegister} className="register-form">
            
            {/* Full Name */}
            <div className="input-group">
              <User size={18} className="input-icon" />
              <input 
                type="text" 
                placeholder="Full Name" 
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                required 
              />
            </div>

            {/* Email */}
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

            {/* Password */}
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

            {/* Confirm Password */}
            <div className="input-group">
              <Lock size={18} className="input-icon" />
              <input 
                type={showConfirmPassword ? "text" : "password"} 
                placeholder="Confirm Password" 
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                required 
              />
              <button 
                type="button" 
                className="toggle-password"
                onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              >
                {showConfirmPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </div>

            {/* Submit Button */}
            <button type="submit" className="btn-submit">
              Register
            </button>
          </form>

          <p className="login-prompt">
            Already have an account? <Link to="/login" className="login-link">Sign In</Link>
          </p>
        </div>

      </div>
    </div>
  );
};

export default Register;