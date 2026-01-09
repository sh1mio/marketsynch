import React from 'react';
import './UserTypeToggle.css';

export function UserTypeToggle({ userType, onChange }) {
  return (
    <div className="user_type_toggle">
      <button
        className={`user_type_button${userType === 'customer' ? ' active' : ''}`}
        onClick={() => onChange('customer')}
        type="button"
      >
        Заказчик
      </button>
      <button
        className={`user_type_button${userType === 'contractor' ? ' active' : ''}`}
        onClick={() => onChange('contractor')}
        type="button"
      >
        Подрядчик
      </button>
    </div>
  );
}
