import React, { useRef, useState } from 'react';
import './AvatarUploader.css';

export default function AvatarUploader({ value, onChange }) {
  const [preview, setPreview] = useState(value);
  const inputRef = useRef();

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = (ev) => {
        setPreview(ev.target.result);
        if (onChange) onChange(ev.target.result, file);
      };
      reader.readAsDataURL(file);
    }
  };

  return (
    <div className="avatar-uploader">
      <div
        className="avatar-preview"
        style={{ backgroundImage: preview ? `url(${preview})` : 'none' }}
        onClick={() => inputRef.current.click()}
        title="Загрузить новое фото"
      >
        {!preview && <span className="avatar-placeholder">Фото</span>}
      </div>
      <input
        type="file"
        accept="image/*"
        ref={inputRef}
        style={{ display: 'none' }}
        onChange={handleFileChange}
      />
      <button
        className="avatar-upload-btn"
        type="button"
        onClick={() => inputRef.current.click()}
      >
        Загрузить фото
      </button>
    </div>
  );
}
