import "./OrderCard.css"

export default function OrderCard({ id, title, description, direction, subspecies, deadline, commentsCount, onClick}) {
  const startDate = new Date();
  const endDate = deadline ? new Date(Date.parse(deadline)) : new Date();
  
  return (
  <div className="order_card">
    <div className="order_id">№ {id}</div>
    <h2 className="order_title">{title}</h2>
    <p className="order_description">{description}</p>
    <div className="order_footer">
      <div className="order_actions">
        <button className="action_btn direction_btn" onClick={(e) => { e.stopPropagation(); onClick && onClick(); }}>
          {direction || "Название"}
        </button>
        <button className="action_btn subspecies_btn" onClick={(e) => { e.stopPropagation(); onClick && onClick(); }}>
          {subspecies || "Подача"}
        </button>
      </div>
      <div className="order_comments">
        Количество комментариев: {commentsCount || 0}
      </div>
      <div className="order_dates">
        {formatDate(startDate)} - {formatDate(endDate)}
      </div>
    </div>
  </div>
  );
}

function formatDate(date) {
  var dd = date.getDate();
  if (dd < 10) dd = '0' + dd;

  var mm = date.getMonth() + 1;
  if (mm < 10) mm = '0' + mm;

  var yy = date.getFullYear();
  
  return dd + '.' + mm + '.' + yy;
}