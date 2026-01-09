import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

export default function ConfirmEmailPage() {
  const { mailToken } = useParams();
  const [status, setStatus] = useState("pending");
  const [message, setMessage] = useState("");

  useEffect(() => {
    if (!mailToken) {
      setStatus("error");
      setMessage("Некорректный токен подтверждения.");
      return;
    }
    // Запрашиваем подтверждение на backend
    fetch(`/api/Auth/mail/${mailToken}?frontend=true`)
      .then(async res => {
        if (res.ok) {
          const data = await res.json();
          setStatus("success");
          setMessage(data.message || "Почта успешно подтверждена!");
        } else {
          let msg = "Ошибка подтверждения.";
          try {
            const data = await res.json();
            msg = data.message || msg;
          } catch {}
          setStatus("error");
          setMessage(msg);
        }
      })
      .catch(() => {
        setStatus("error");
        setMessage("Ошибка соединения с сервером, попробуйте позже.");
      });
  }, [mailToken]);

  return (
    <div className="confirm-email-page">
      {status === "pending" && <p>Подтверждаем вашу почту...</p>}
      {status === "success" && <h2 style={{color: '#50C878'}}>{message}</h2>}
      {status === "error" && <h2 style={{color: 'crimson'}}>{message}</h2>}
    </div>
  );
}
