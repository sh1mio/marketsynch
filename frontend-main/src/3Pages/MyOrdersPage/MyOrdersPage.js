import { useEffect, useState } from "react";
import { GetMyOrdersAsync } from "../../Synchron.Core/WebApi/Orders";
import { useToast } from "../../2Widgets/ToastProvider/ToastContext";
import "./MyOrdersPage.css";
import { useNavigate } from "react-router-dom";

function formatDateRange(deadline) {
  if (!deadline) return "";
  // fix: split two dates if you want the interval else just format one date
  // For the demo, use the same date for both sides
  try {
    const d = new Date(deadline);
    return `${d.toLocaleDateString('ru-RU')}`;
  } catch {
    return deadline;
  }
}

export default function MyOrdersPage() {
  const [orders, setOrders] = useState([]);
  const toast = useToast();
  const navigate = useNavigate();

  useEffect(() => {
    GetMyOrdersAsync().then(data => setOrders(Array.isArray(data) ? data : [])).
      catch(()=>setOrders([]));
  }, []);

  return (
    <div className="myorders_page">
      <div className="myorders_title">Список моих заявок</div>
      <div className="myorders_container">
        {orders.length === 0 && <div>Нет заявок</div>}
        {orders.map(order => (
          <div className="myorder_card" key={order.id}>
            <div className="myorder_top_actions">
              <button className="myorder_edit" onClick={()=>toast.open("Редактирование скоро")}>Редактировать <span role="img">✏️</span></button>
              <button className="myorder_delete" title="Удалить" onClick={()=>toast.open("Удаление скоро")}>Удалить <span role="img">🗑️</span></button>
            </div>
            <div className="myorder_num">№ {order.id}</div>
            <div className="myorder_title">{order.title || <span>&mdash;</span>}</div>
            <div className="myorder_desc">{order.description || <span>&mdash;</span>}</div>
            <div className="myorder_actions">
              <button className="myorder_btn">{order.directionName || "Название"}</button>
              <button className="myorder_btn myorder_green">{order.subspeciesName || "Подвид"}</button>
              <span className="myorder_comments">Количество комментариев: {order.commentsCount || 0}</span>
              <span className="myorder_date">{formatDateRange(order.deadLine)}</span>
            </div>
          </div>
        ))}
      </div>
      <button className="myorders_back_btn" onClick={()=>navigate(-1)}>Назад</button>
    </div>
  );
}
