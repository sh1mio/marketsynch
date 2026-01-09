import Button from "../../1Components/Buttons/MainButtons/MainButton.js";
import AvatarUploader from "../../1Components/AvatarUploader/AvatarUploader";
import { GetAccountInStorage, RemoveToken, RemoveAccountInStorage } from "../../Synchron.Core/Token.js";
import { InfoBlock } from "../../1Components/InfoBlock/InfoBlock.js";
import "./AccountPage.css"
import { useToast } from "../../2Widgets/ToastProvider/ToastContext.js";
import { useNavigate, Link } from "react-router-dom";
import React from 'react';

export default function AccountPage() {
  const account = GetAccountInStorage();
  const toast = useToast();
  const navigate = useNavigate();

  const handleLogout = () => {
    RemoveToken();
    RemoveAccountInStorage();
    navigate("/");
    toast.open("Вы вышли из аккаунта", "Успех");
  };

  const formatDate = (dateString) => {
    if (!dateString) return "";
    const date = new Date(dateString);
    return date.toLocaleDateString("ru-RU", { day: "2-digit", month: "2-digit", year: "numeric" });
  };

  // Получаем активные подписки (если есть в данных)
  const activeSubscriptions = account.subscriptions || account.activeSubscriptions || [];
  const activeSubscription = activeSubscriptions.length > 0 ? activeSubscriptions[0] : null;
  const isContractor = (account.roleName || "").toLowerCase().includes("подрядчик");
  const isCustomer = (account.roleName || "").toLowerCase().includes("заказчик");

  return (
    <div className="personal_cabinet centered_page grey">
      <div className="profile-left">
        <h1 className="profile-title">Личный кабинет</h1>
        <div className="profile-avatar-wrapper">
          <AvatarUploader
            value={account.imgUrl}
            onChange={async (imgBase64) => {
              try {
                await import('../../Synchron.Core/WebApi/Users').then(api =>
                  api.PutUserAsync({ ...account, imgUrl: imgBase64 })
                );
                toast.open("Аватар успешно обновлен!");
                window.location.reload();
              } catch(e) {
                toast.open("Ошибка загрузки аватара", "Ошибка");
              }
            }}
          />
        </div>
        <div className="profile-avatar-action">
          <span>Загрузить фото</span>
        </div>
      </div>
      <div className="profile-card">
        <div className="profile-row profile-header-row">
          <div className="profile-header">Название компании</div>
          <div className="profile-header">E-mail</div>
          <div className="profile-header status-col">Статус</div>
        </div>
        <div className="profile-row">
          <div className="profile-cell">{account.companyName || <span>&mdash;</span>}</div>
          <div className="profile-cell">{account.email || <span>&mdash;</span>}</div>
          <div className="profile-cell status-col">
            {isContractor && <div className="status-badge contractor">Активный подрядчик</div>}
            {isCustomer && <div className="status-badge customer">Активный заказчик</div>}
          </div>
        </div>
        <div className="profile-row">
          <div className="profile-subcell">ИНН<br/><span>{account.inn || <span>&mdash;</span>}</span></div>
          <div className="profile-subcell">Телефон<br/><span>{account.phone || <span>&mdash;</span>}</span></div>
          <div className="profile-subcell"></div>
        </div>
        <div className="profile-row">
          <div className="profile-subcell">Фамилия<br/><span>{account.firstName || <span>&mdash;</span>}</span></div>
          <div className="profile-subcell">Список активных подписок<br/>
            {activeSubscription ? (
              <>
                <span className="subscription-badge">{activeSubscription.subscriptionName || activeSubscription.name || "Старт"}</span>
                <div className="subscription-date">Активна до {formatDate(activeSubscription.expireDate) || <span>&mdash;</span>}</div>
                <Link to="/subscribe" className="profile-sub-link">Подписки →</Link>
              </>
            ) : (
              <Link to="/subscribe" className="profile-sub-link">Оформить подписку</Link>
            )}
          </div>
          <div className="profile-subcell">Имя<br/><span>{account.name || <span>&mdash;</span>}</span></div>
        </div>
        <div className="profile-row">
          <div className="profile-subcell">Отчество<br/><span>{account.patronymic || <span>&mdash;</span>}</span></div>
        </div>
        <div className="profile-card-footer">
          <Link to="/myorders" className="profile-orders-link">Список моих заявок</Link>
          <div className="profile-footer-actions">
            <Button text="Редактировать профиль" OnClickHandler={() => navigate("/account/edit")} />
            <button className="logout_button" onClick={handleLogout}>
              <span>Выйти</span>
              <span style={{marginLeft: "0.5em"}}>→</span>
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
