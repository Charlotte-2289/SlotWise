import React from 'react';
import { render, screen } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom'; // 1. Import BrowserRouter
import App from './App';

test('renders the home page hero title', () => {
  // 2. Wrap App in BrowserRouter
  render(
    <BrowserRouter>
      <App />
    </BrowserRouter>
  );
  
  // This looks for the text from your new design
  const heroTitle = screen.getByText(/Book. Manage./i);
  expect(heroTitle).toBeInTheDocument();
});