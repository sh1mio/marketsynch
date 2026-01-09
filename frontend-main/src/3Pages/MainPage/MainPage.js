import { useEffect, useState } from "react";
import { DirectionCard } from "../../2Widgets/DirectionCard/DirectionCard";
import { GetAllDirectionsAsync } from "../../Synchron.Core/WebApi/Directions";
import "./MainPage.css"
import { useRef } from "react";
import OutsideADS from './Photo/OutsideADS.jpg';
import DigitalADS from './Photo/DigitalADS.jpg';
import InsideADS from './Photo/InsideADS.png';
import TransADS from './Photo/TransADS.png';

export default function Main() {
  const [directions, setDirections] = useState([
    { id: 1, 
      name: "Наружная реклама",
      subspecies: [
        { name: "Билборды" },
        { name: "экраны" },
        { name: "сити-форматы" },
        { name: "афиши" },
        { name: "расклейка листовок" },
      ],
      img: OutsideADS
    },
    { id: 2, 
      name: "Реклама в помещениях",
      subspecies: [
        { name: "Бизнес-центры" },
        { name: "многоквартирные дома" },
        { name: "Почта России" },
        { name: "Магазины" },
        { name: "ТРЦ" },
      ],
      img: InsideADS
    },
    { id: 3,
      name: "Реклама в транспорте",
      subspecies: [
        { name: "Трамваи" },
        { name: "автобусы" },
        { name: "троллейбусы" },
        { name: "метрополитен" },
        { name: "такси" },
        { name: "РЖД" },
        { name: "авиа" },
      ],
      img: TransADS
    },
    { id: 5,
      name: "Производство",
      subspecies: [
        { name: "Вывески" },
        { name: "Таблички" },
        { name: "Световые короба" },
        { name: "Полиграфия" },
        { name: "Баннера" },
        { name: "Информационные стенды" },
        { name: "Штендеры" },
      ],
      img: DigitalADS
    },
    { id: 6,
      name: "Event",
      subspecies: [
        { name: "Организация мероприятий" },
        { name: "Спонсорство и партнерсво" },
        { name: "Фото/видеосъемка" },
        { name: "Презентации" },
      ],
      img: DigitalADS
    },
    { id: 7,
      name: "Интернет-маркетинг",
      subspecies: [
        { name: "Создание сайтов и приложений" },
        { name: "SEO" },
        { name: "Контестная реклама" },
        { name: "Реклама на сайтах" },
        { name: "SERM-маркетинг" },
        { name: "Аудио/видео реклама" },
        { name: "Таргетированная реклама" },
        { name: "Смс/аудио/wa рассылки" },
        { name: "Блогинг" },
        { name: "другое" }
      ],
      img: DigitalADS
    },
    { id: 8,
      name: "Дизайн и брендинг",
      subspecies: [
        { name: "Создание брендбука" },
        { name: "Ребрендинг" },
        { name: "Дизайн-сопровождение" },
        { name: "другое" }
      ],
      img: DigitalADS
    },
    { id: 9,
      name: "PR и СМИ",
      subspecies: [
        { name: "Печатные издания" },
        { name: "Информационные сетевые ресурсы" },
        { name: "Радио" },
        { name: "ТВ" },
        { name: "другое" }
      ],
      img: DigitalADS
    },
    { id: 10,
      name: "Маркетинг",
      subspecies: [
        { name: "Разработка стратегии" },
        { name: "SMM стратегии" },
        { name: "Создание книги продаж" },
        { name: "Аналитика и исследования" },
        { name: "Медиапланирование" },
        { name: "другое" }
      ],
      img: DigitalADS
    },
  ]);
  const [current, setCurrent] = useState(0);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const sliderRef = useRef(null);

  const scrollToIndex = (idx) => {
    if (sliderRef.current) {
      const slideNode = sliderRef.current.children[idx];
      if (slideNode) {
        slideNode.scrollIntoView({ behavior: 'smooth', inline: 'center', block: 'nearest' });
      }
    }
  };

  const handlePrev = () => {
    setCurrent(c => {
      const next = Math.max(0, c - 1);
      scrollToIndex(next);
      return next;
    });
  };
  const handleNext = () => {
    setCurrent(c => {
      const next = Math.min(directions.length - 1, c + 1);
      scrollToIndex(next);
      return next;
    });
  };

  useEffect(() => {
    scrollToIndex(current);
  }, [current]);

  useEffect(() => {GetAllDirectionsAsync().then(data => setDirections(data))},[]);

  useEffect(() => {
    if (isModalOpen) {
      document.body.style.overflow = 'hidden';
      document.body.style.paddingRight = '0px';
    } else {
      document.body.style.overflow = '';
      document.body.style.paddingRight = '';
    }
    return () => {
      document.body.style.overflow = '';
      document.body.style.paddingRight = '';
    };
  }, [isModalOpen]);

  return (
    <div className="main">
      <div className="background"></div>
      <div className="image_label">
      <p>Присоединяйтесь к 
        <span className="synchron"> Синхрон.</span>
        <span className="market">Маркет</span> и откройте для себя мир возможностей!</p>
      </div>
      <div className="directions_block">
        <h3>
          Каталог услуг
        </h3>
        <div className="slider-wrapper">
          <button className="slider-btn left" onClick={handlePrev} disabled={current === 0}>{'<'}</button>
          <div className="slider" ref={sliderRef}>
            {directions.map((x, i) => 
              <div className="slide" key={x.id}>
                <DirectionCard 
                  title={x.name} 
                  subspecies={x.subspecies} 
                  img={x.img}
                  large
                />
              </div>)}   
          </div>  
          <button className="slider-btn right" onClick={handleNext} disabled={current === directions.length - 1}>{'>'}</button>
        </div>
      </div>
      {/* Блок "ПЕРВЫЙ ДЕНЬ ПОЛЬЗОВАНИЯ БЕСПЛАТНО!" */}
      <div className="special-offer-section">
        <img src={require("./firstday.jpg")} alt="special offer" className="special-offer-bg" />
        <div className="special-offer-overlay"></div>
        <div className="special-offer-card">
          <h2 className="special-offer-title">ПЕРВЫЙ ДЕНЬ ПОЛЬЗОВАНИЯ БЕСПЛАТНО!</h2>
          <div className="special-offer-desc">
            аааааааааааааааааааааааааааааааааааааааааааааааааааа
          </div>
        </div>
        <div className="special-offer-bottom-text">
          <div>СПЕЦИАЛЬНОЕ ПРЕДЛОЖЕНИЕ</div>
          <div className="special-offer-sub">ДЕЙСТВУЕТ ДО КОНЦА 2024 ГОДА</div>
        </div>
      </div>
      <div className="main-section-card">
        <div className="main-section-left">
          <h1 className="main-section-title">Поможем найти подрядчика</h1>
          <div className="main-section-desc">
            Подберем для вас подрядчика на разовые задачи или долгосрочное сотрудничество с комфортным для вас бюджетом
          </div>
          <button className="main-section-btn" onClick={() => setIsModalOpen(true)}>Оставить заявку</button>
        </div>
        <div className="main-section-right">
          <img src={DigitalADS} alt="девушка за компьютером" className="main-section-img" />
        </div>
      </div>
      {/* ФУТЕР перенесён в общий Layout */}
      
      {/* Модальное окно формы заявки */}
      {isModalOpen && (
        <div className="modal-overlay" onClick={() => setIsModalOpen(false)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <button className="modal-close" onClick={() => setIsModalOpen(false)}>×</button>
            <h2 className="modal-title">Оставить заявку</h2>
            <form className="modal-form" onSubmit={(e) => {
              e.preventDefault();
              const formData = new FormData(e.target);
              console.log('Form submitted:', Object.fromEntries(formData));
              // Здесь можно добавить отправку данных на сервер
              setIsModalOpen(false);
            }}>
              <div className="form-group">
                <label htmlFor="name">Имя *</label>
                <input type="text" id="name" name="name" required />
              </div>
              <div className="form-group">
                <label htmlFor="phone">Телефон *</label>
                <input type="tel" id="phone" name="phone" required />
              </div>
              <div className="form-group">
                <label htmlFor="email">Email</label>
                <input type="email" id="email" name="email" />
              </div>
              <div className="form-group">
                <label htmlFor="message">Сообщение</label>
                <textarea id="message" name="message" rows="4"></textarea>
              </div>
              <div className="modal-buttons">
                <button type="submit" className="modal-submit-btn">Отправить</button>
                <button type="button" className="modal-cancel-btn" onClick={() => setIsModalOpen(false)}>Отмена</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>   
  );
}

