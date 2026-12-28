import React, { useState } from 'react';
import { Search, Users, Laptop, MapPin } from 'lucide-react';
import Sidebar from '../Components/Sidebar';
import '../Styles/Resources.css';

// Mock data for the cards (You will replace this with your C# API data later)
const mockResources = [
  {
    id: 1,
    name: 'Meeting Room A',
    type: 'Meeting Rooms',
    capacity: 'Capacity: 20 people',
    image: 'https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&q=80&w=400',
  },
  {
    id: 2,
    name: 'Conference Room B',
    type: 'Conference Rooms',
    capacity: 'Capacity: 12 people',
    image: 'https://images.unsplash.com/photo-1517502884422-41eaead166d4?auto=format&fit=crop&q=80&w=400',
  },
  {
    id: 3,
    name: 'Laptop',
    type: 'Laptops',
    capacity: '5 in stock',
    image: 'https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&q=80&w=400',
  },
];

const categories = ['All', 'Meeting Rooms', 'Conference Rooms', 'Laptops'];

const Resources: React.FC = () => {
  const [activeCategory, setActiveCategory] = useState('All');
  const [searchQuery, setSearchQuery] = useState('');

  // Filter logic (combining category and search)
  const filteredResources = mockResources.filter((res) => {
    const matchesCategory = activeCategory === 'All' || res.type === activeCategory;
    const matchesSearch = res.name.toLowerCase().includes(searchQuery.toLowerCase());
    return matchesCategory && matchesSearch;
  });

  return (
    <div className="dashboard-layout">
      <Sidebar />

      <div className="dashboard-main">
        
        {/* Top Search Bar */}
        <header className="resources-topbar">
          <div className="search-container">
            <Search size={18} className="search-icon" />
            <input 
              type="text" 
              placeholder="Search resources..." 
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
            />
          </div>
        </header>

        {/* Main Content */}
        <main className="resources-content">
          <div className="resources-header">
            <h1>Browse Resources</h1>
            <p>Find available resources across all categories.</p>
          </div>

          {/* Filter Pills */}
          <div className="filter-pills">
            {categories.map((cat) => (
              <button
                key={cat}
                className={`filter-pill ${activeCategory === cat ? 'active' : ''}`}
                onClick={() => setActiveCategory(cat)}
              >
                {cat}
              </button>
            ))}
          </div>

          {/* Cards Grid */}
          <div className="resources-grid">
            {filteredResources.map((res) => (
              <div className="resource-card" key={res.id}>
                <div className="card-image-wrapper">
                  <img src={res.image} alt={res.name} className="card-image" />
                </div>
                <div className="card-body">
                  <h3 className="card-title">{res.name}</h3>
                  <p className="card-capacity">
                    {res.type === 'Laptops' ? <Laptop size={16} /> : <Users size={16} />}
                    {res.capacity}
                  </p>
                  <button className="btn-view-details">
                    View Details →
                  </button>
                </div>
              </div>
            ))}

            {filteredResources.length === 0 && (
              <div className="no-results">
                <p>No resources found matching your search.</p>
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
};

export default Resources;