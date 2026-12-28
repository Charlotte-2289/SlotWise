import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Sidebar from '../Components/Sidebar';
import '../Styles/CreateResource.css';

const CreateResource: React.FC = () => {
  const navigate = useNavigate();

  // Form state
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [category, setCategory] = useState('');
  const [capacity, setCapacity] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    
    // TODO: Connect to your C# backend API here
    console.log('Creating resource:', { name, description, category, capacity });
    
    // Redirect back to resources list after creation
    navigate('/resources');
  };

  return (
    <div className="dashboard-layout">
      <Sidebar />

      <div className="dashboard-main">
        <main className="create-resource-content">
          
          <div className="form-container">
            <div className="form-header">
              <h1>Create Resource</h1>
              <p>Add a new resource to the system.</p>
            </div>

            <form onSubmit={handleSubmit} className="resource-form">
              
              {/* Resource Name */}
              <div className="form-group">
                <label htmlFor="name">
                  Resource Name <span className="required">*</span>
                </label>
                <input
                  type="text"
                  id="name"
                  placeholder="Enter resource name"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  required
                />
              </div>

              {/* Description */}
              <div className="form-group">
                <label htmlFor="description">
                  Description <span className="required">*</span>
                </label>
                <textarea
                  id="description"
                  placeholder="Enter description..."
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  rows={3}
                  required
                />
              </div>

              {/* Category */}
              <div className="form-group">
                <label htmlFor="category">
                  Category <span className="required">*</span>
                </label>
                <select
                  id="category"
                  value={category}
                  onChange={(e) => setCategory(e.target.value)}
                  required
                >
                  <option value="" disabled>Select category</option>
                  <option value="meeting-room">Meeting Room</option>
                  <option value="conference-room">Conference Room</option>
                  <option value="laptop">Laptop</option>
                  <option value="vehicle">Vehicle</option>
                </select>
              </div>

              {/* Capacity */}
              <div className="form-group">
                <label htmlFor="capacity">
                  Capacity <span className="required">*</span>
                </label>
                <input
                  type="number"
                  id="capacity"
                  placeholder="Enter capacity"
                  value={capacity}
                  onChange={(e) => setCapacity(e.target.value)}
                  required
                />
              </div>

              {/* Actions */}
              <div className="form-actions">
                <button 
                  type="button" 
                  className="btn-cancel" 
                  onClick={() => navigate('/resources')}
                >
                  Cancel
                </button>
                <button type="submit" className="btn-submit">
                  Create Resource
                </button>
              </div>

            </form>
          </div>

        </main>
      </div>
    </div>
  );
};

export default CreateResource;