import { useState, type FormEvent } from 'react';
import axios from 'axios';
import './EmailForm.css';

// Types - מה המבנה של הנתונים
interface FormData {
  subject: string;
  recipients: string;
  body: string;
  file: File | null;
}

function EmailForm() {
  // State - המידע של הטופס
  const [formData, setFormData] = useState<FormData>({
    subject: '',
    recipients: '',
    body: '',
    file: null
  });

  const [loading, setLoading] = useState(false); // האם שולח עכשיו?
  const [message, setMessage] = useState(''); // הודעת הצלחה/שגיאה

  // פונקציה: קורא קובץ וממיר ל-Base64
  const fileToBase64 = (file: File): Promise<string> => {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = () => {
        const base64 = (reader.result as string).split(',')[1]; // מסיר את הקידומת
        resolve(base64);
      };
      reader.onerror = reject;
    });
  };

  // פונקציה: שליחת הטופס
  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault(); // מונע רענון דף
    
    // ולידציה בסיסית
    if (!formData.subject || !formData.recipients || !formData.body) {
      setMessage('❌ Please fill all fields');
      return;
    }

    setLoading(true);
    setMessage('');

    try {
      // פיצול הנמענים לפי פסיקים
      const recipientsArray = formData.recipients
        .split(',')
        .map(email => email.trim())
        .filter(email => email.length > 0);

      // הכנת הנתונים לשליחה
      const payload: any = {
        subject: formData.subject,
        recipients: recipientsArray,
        body: formData.body,
        attachment: null
      };

      // אם יש קובץ - ממיר ל-Base64
      if (formData.file) {
        const base64Content = await fileToBase64(formData.file);
        payload.attachment = {
          name: formData.file.name,
          content: base64Content
        };
      }

      // שליחה ל-Bridge App
      const response = await axios.post('http://localhost:5000/create-drafts', payload);

     if (response.data.success) {
  setMessage(`✅ ${recipientsArray.length} draft file(s) created! Check your Desktop folder.`);
  
  // Reset form
  setFormData({ subject: '', recipients: '', body: '', file: null });
  
  const fileInput = document.getElementById('file') as HTMLInputElement;
  if (fileInput) fileInput.value = '';
}
    } catch (error: any) {
      console.error('Error:', error);
      setMessage('❌ Error: ' + (error.response?.data?.error || error.message));
    } finally {
      setLoading(false);
    }
  };

  return (
    <form className="email-form" onSubmit={handleSubmit}>
      {/* נושא */}
      <div className="form-group">
        <label htmlFor="subject">Subject</label>
        <input
          id="subject"
          type="text"
          value={formData.subject}
          onChange={(e) => setFormData({ ...formData, subject: e.target.value })}
          placeholder="Job Opportunity"
          disabled={loading}
        />
      </div>

      {/* נמענים */}
      <div className="form-group">
        <label htmlFor="recipients">Recipients (comma separated)</label>
        <input
          id="recipients"
          type="text"
          value={formData.recipients}
          onChange={(e) => setFormData({ ...formData, recipients: e.target.value })}
          placeholder="hr@company1.com, hr@company2.com"
          disabled={loading}
        />
      </div>

      {/* תוכן */}
      <div className="form-group">
        <label htmlFor="body">Message</label>
        <textarea
          id="body"
          value={formData.body}
          onChange={(e) => setFormData({ ...formData, body: e.target.value })}
          placeholder="Hello, please find attached my CV..."
          rows={6}
          disabled={loading}
        />
      </div>

      {/* קובץ */}
      <div className="form-group">
        <label htmlFor="file">Attachment (optional)</label>
        <input
          id="file"
          type="file"
          onChange={(e) => setFormData({ ...formData, file: e.target.files?.[0] || null })}
          disabled={loading}
        />
        {formData.file && (
          <span className="file-name">📎 {formData.file.name}</span>
        )}
      </div>

      {/* כפתור שליחה */}
      <button type="submit" className="submit-btn" disabled={loading}>
        {loading ? '⏳ Creating drafts...' : '📨 Create Drafts'}
      </button>

      {/* הודעות */}
      {message && <div className="message">{message}</div>}
    </form>
  );
}

export default EmailForm;