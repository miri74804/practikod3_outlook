import { useState } from 'react';
import './App.css';
import EmailForm from './components/EmailForm';

function App() {
  return (
    <div className="app">
      <div className="container">
        <header className="header">
          <h1>📧 Outlook Draft Creator</h1>
          <p>Create professional email drafts instantly</p>
        </header>
        
        <EmailForm />
        
        <footer className="footer">
          <p>✨ Drafts will open in your Outlook application</p>
        </footer>
      </div>
    </div>
  );
}

export default App;