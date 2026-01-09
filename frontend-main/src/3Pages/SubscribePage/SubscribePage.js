import { useNavigate } from "react-router-dom";
import { SubscribeUserAsync } from "../../Synchron.Core/WebApi/Users";
import "./SubscribePage.css";
import { useState } from "react";

const tariffs = [
  {
    id: 1,
    name: "Старт",
    subtitle: "Попробуйте сервис",
    price: "449Р",
    period: "3 деня",
    gradient: "card_top card_top--start",
    btnClass: "card_buy card_buy--start",
    features: [
      "Создание заявки",
      "Оставление комментариев",
      "Просмотр заявок",
      "Оформление"
    ]
  },
  {
    id: 2,
    name: "Комфорт",
    subtitle: "Самый популярный",
    price: "1399Р",
    period: "1 месяц",
    gradient: "card_top card_top--comfort",
    btnClass: "card_buy card_buy--comfort",
    features: [
      "Создание заявки",
      "Оставление комментариев",
      "Просмотр заявок",
      "Оформление"
    ]
  },
  {
    id: 3,
    name: "Бизнес",
    subtitle: "Лучший вариант",
    price: "2599Р",
    period: "1 год",
    gradient: "card_top card_top--business",
    btnClass: "card_buy card_buy--business",
    features: [
      "Создание заявки",
      "Оставление комментариев",
      "Просмотр заявок",
      "Оформление"
    ]
  }
];

// mock-подпись, потом заменить на данные из профиля
const activeSub = { name: "Старт", date: "23.01.2025" };

export default function SubscribePage() {
  const navigate = useNavigate();
  const [selectedId, setSelectedId] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleFinish = async () => {
    if (!selectedId) {
      alert("Пожалуйста, выберите подписку");
      return;
    }
    setLoading(true);
    try {
      await SubscribeUserAsync(selectedId);
      navigate("/account");
    } catch (error) {
      alert(error?.message || "Ошибка оформления подписки");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="subscribe_page">
      <svg className="subscribe_decorative_lines" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 800" preserveAspectRatio="none">
        <path d="M0,200 Q300,100 600,150 T1200,180" stroke="rgba(80, 200, 120, 0.18)" strokeWidth="2" fill="none"/>
        <path d="M0,400 Q400,350 800,380 T1600,400" stroke="rgba(80, 200, 120, 0.13)" strokeWidth="2" fill="none"/>
        <path d="M0,600 Q200,550 500,580 T1000,600" stroke="rgba(80, 200, 120, 0.1)" strokeWidth="2" fill="none"/>
        <circle cx="150" cy="120" r="3" fill="rgba(80, 200, 120, 0.18)"/>
        <circle cx="450" cy="280" r="2.5" fill="rgba(80, 200, 120, 0.16)"/>
        <circle cx="750" cy="450" r="3" fill="rgba(80, 200, 120, 0.2)"/>
        <circle cx="1050" cy="620" r="2.5" fill="rgba(80, 200, 120, 0.15)"/>
      </svg>
      <div style={{
        width: '100%', maxWidth: 1200, margin: '0 auto', display: 'flex', flexDirection: 'column', alignItems: 'flex-start'
      }}>
        <h2>Выбор подписки </h2>
        <h1></h1>
        <div className="subscribe_cards">
          {tariffs.map((tariff) => (
            <div key={tariff.id} className="subscribe_card">
              <div className={tariff.gradient}>
                <div style={{
                  border: '1px solid #bbb', background: '#fff', borderRadius: 10,
                  color: '#2C3950', boxShadow: "0 1px 8px #0001", padding: "7px 20px", fontWeight: 600,
                  fontSize: '1.1em', display: 'inline-block', marginTop: 12, marginBottom: 2
                }}>{tariff.name}</div>
                <div style={{
                  border: '1px solid #eee', background: '#fcfcfc', borderRadius: 8,
                  color: '#999', boxShadow: "0 1px 8px #0001", padding: "4px 16px", fontSize: '0.98em', marginTop: 8, marginBottom: 10,
                  display: 'inline-block'
                }} className="card_descr">{tariff.subtitle}</div>
                <div style={{fontSize:'2em',fontWeight:300,marginTop:'0.4em'}}>{tariff.price}</div>
                <div className="card_period">{tariff.period}</div>
              </div>
              <div className="card_features">
                <ul>{tariff.features.map((feature, j) => (<li key={j}>{feature}</li>))}</ul>
              </div>
              <button
                className={tariff.btnClass + (selectedId === tariff.id ? ' selected_tariff' : '')}
                style={{width: '90%'}}
                type="button"
                onClick={() => setSelectedId(tariff.id)}
              >
                Оформить подписку
              </button>
            </div>
          ))}
        </div>
        <div style={{
          margin: "0.9em 0 0 0.7em",
          fontSize: "0.99em",
          opacity: 0.65
        }}>
          {activeSub &&
            <>
              Подписка <span style={{color: "#50C878", fontWeight: 500}}>Старт</span> доступна до <b>23.01.2025</b>
            </>
          }
        </div>
        <button className="subscribe_back"
                style={{
                  marginTop: 18, marginLeft: 0,
                  border: '1px solid #bbb',
                  background: '#fff',
                  borderRadius: 10,
                  color: '#3b3b3b',
                  boxShadow: "0 1px 8px #0001",
                  padding: "9px 23px",
                  fontSize: "1em",
                  cursor: "pointer"
                }}
                onClick={() => navigate(-1)}>
          Назад
        </button>
      </div>
    </div>
  );
}
