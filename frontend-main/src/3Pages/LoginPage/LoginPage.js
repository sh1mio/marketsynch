import { useState } from "react";
import Form from "../../1Components/Form/Form";
import { LoginDTO } from "../../DTOs/LoginDTO";
import { LoginUser } from "../../Synchron.Core/Application/Users";
import { useToast } from "../../2Widgets/ToastProvider/ToastContext";
import "./LoginPage.css"


export default function LoginPage() {
  const toast = useToast();
  const [isLoading, setIsLoading] = useState(false);

  const handleLogin = async (formData) => {
    setIsLoading(true);
    try {
      await LoginUser(formData);
      toast.open("Вход выполнен успешно!", "Успех");
    } catch (error) {
      console.error("Ошибка входа:", error);
      let errorMessage = error.message || "Ошибка при входе. Проверьте логин и пароль.";
      
      // Более понятные сообщения для пользователя
      if (errorMessage.includes("Не удалось подключиться к серверу") || 
          errorMessage.includes("Failed to fetch")) {
        errorMessage = "Не удалось подключиться к серверу. Убедитесь, что бэкенд запущен на http://localhost:5190";
      }
      
      toast.open(errorMessage, "Ошибка");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="login_page">
      <svg className="login_decorative_lines" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 800" preserveAspectRatio="none">
        <path d="M0,200 Q300,100 600,150 T1200,180" stroke="rgba(80, 200, 120, 0.3)" strokeWidth="2" fill="none"/>
        <path d="M0,400 Q400,350 800,380 T1600,400" stroke="rgba(80, 200, 120, 0.25)" strokeWidth="2" fill="none"/>
        <path d="M0,600 Q200,550 500,580 T1000,600" stroke="rgba(80, 200, 120, 0.2)" strokeWidth="2" fill="none"/>
        <circle cx="150" cy="120" r="3" fill="rgba(80, 200, 120, 0.4)"/>
        <circle cx="450" cy="280" r="2.5" fill="rgba(80, 200, 120, 0.35)"/>
        <circle cx="750" cy="450" r="3" fill="rgba(80, 200, 120, 0.4)"/>
        <circle cx="1050" cy="620" r="2.5" fill="rgba(80, 200, 120, 0.35)"/>
        <circle cx="300" cy="520" r="2" fill="rgba(80, 200, 120, 0.3)"/>
        <circle cx="900" cy="180" r="2.5" fill="rgba(80, 200, 120, 0.35)"/>
      </svg>
      <Form 
      title="Вход" 
      data={LoginDTO} 
      buttonText={isLoading ? "Вход..." : "Войти"} 
      handler={handleLogin}
      pTitle="Еще нет аккаунта? "
      link="/registration"
      linkTitle="Пройдите регистрацию"/>       
    </div>
  );
}

