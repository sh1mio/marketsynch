import { Link } from "react-router-dom";
import Button from "../../1Components/Buttons/MainButtons/MainButton.js";
import MiniAccount from "../MiniAccount/MiniAccount.js";
import { Logo } from "../../1Components/Logo/Logo.js";
import LinkButton from "../../1Components/Buttons/LinkButtons/LinkButton.js"
import "./Header.css"
import { useEffect, useState } from "react";

const LOCATIONS = [
  { label: "г. Москва", value: "Москва" },
  { label: "г. Екатеринбург", value: "Екатеринбург" },
  { label: "г. Санкт-Петербург", value: "Санкт-Петербург" },
  { label: "г. Новосибирск", value: "Новосибирск" },
  { label: "г. Нижний Новгород", value: "Нижний Новгород" },
  { label: "г. Казань", value: "Казань" },
  { label: "г. Челябинск", value: "Челябинск" },
  { label: "г. Самара", value: "Самара" },
  { label: "г. Омск", value: "Омск" },
  { label: "г. Ростов-на-Дону", value: "Ростов-на-Дону" },
];

export default function Header() {
  const [location, setLocation] = useState(() =>
    localStorage.getItem("market_location") || LOCATIONS[1].value
  );
  useEffect(() => {
    localStorage.setItem("market_location", location);
  }, [location]);
  return (
    <header>
      <div className="header-top">
        <div className="header-location">
          <i className="fas fa-map-marker-alt" aria-hidden="true"></i>
          <select
            className="header-location-select"
            value={location}
            onChange={e => setLocation(e.target.value)}
          >
            {LOCATIONS.map(x => (
              <option value={x.value} key={x.value}>{x.label}</option>
            ))}
          </select>
        </div>
        <div className="header-contacts">
          <a href="#"><i className="fab fa-whatsapp" aria-hidden="true"></i></a>
          <a href="#"><i className="fab fa-telegram" aria-hidden="true"></i></a>
          <div>
            8(343)789-123
          </div>
          <div>
            пн-вс 8:00-21:00
          </div>
          <a href="#" className="header-call-link">Заказать звонок</a>
        </div>
      </div>
      <div className="header-bottom">
        <Logo/>
        <menu>
          <LinkButton to="/about" text="О проекте"/>
          <LinkButton to="/" text="Главная"/>
          <LinkButton to="/orders" text="Заявки"/>
          <LinkButton to="/#" text="Техподдержка"/>
        </menu>
        <div className="account_button"> 
        {sessionStorage.getItem("token") ? 
          <Link to="/account">
            <MiniAccount/>
          </Link>
          : 
          <Link to="/login">
            <Button text="Войти"/>
          </Link>}
        </div>
      </div>
    </header>
  );
}



