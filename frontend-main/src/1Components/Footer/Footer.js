import React from 'react';
import './Footer.css';

export default function Footer() {
  return (
    <footer className="footer">
      <div className="footer-top">
        <div className="footer-logo">
          <span className="footer-logo-sync">Синхрон.</span><span className="footer-logo-market">Маркет</span>
        </div>
        <nav className="footer-menu">
          <a href="#">О нас</a>
          <a href="#">Вход</a>
          <a href="#">Информация для партнёров</a>
          <a href="#">Контакты</a>
        </nav>
        <div className="footer-contacts">
          <div className="footer-phone">8 (343) 456-45-58</div>
          <button className="footer-callback-btn">Заказать звонок</button>
        </div>
      </div>
      <div className="footer-bottom">
        <div className="footer-copy">© “Синхрон.Маркет” 2023-2024гг.</div>
        <a className="footer-offer" href="/public-offer" target="_blank" rel="noopener noreferrer">Публичная оферта</a>
        <a className="footer-offer" href="/privacy-policy" target="_blank" rel="noopener noreferrer">Политика конфиденциальности</a>
      </div>
    </footer>
  );
}
