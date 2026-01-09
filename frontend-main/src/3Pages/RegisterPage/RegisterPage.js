import { useState } from "react";
import { RegisterDTO } from "../../DTOs/RegisterDTO";
import { RegisterUser } from "../../Synchron.Core/Application/Users";
import { useToast } from "../../2Widgets/ToastProvider/ToastContext";
import InputSlot from "../../1Components/InputSlot/InputSlot";
import ToggleSwitch from "../../1Components/ToggleSwitch/ToggleSwitch";
import { UserTypeToggle } from "../../1Components/UserTypeToggle/UserTypeToggle";
import { Link, useNavigate } from "react-router-dom";
import "./RegisterPage.css";

export default function RegisterPage() {
    const toast = useToast();
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [userType, setUserType] = useState("customer");
    const [passwordError, setPasswordError] = useState("");
    const [confirmPassword, setConfirmPassword] = useState("");
    const [password, setPassword] = useState("");
    const [personalDataChecked, setPersonalDataChecked] = useState(true);
    const [infoAdChecked, setInfoAdChecked] = useState(false);

    const handlePasswordChange = (e) => {
        const value = e.target.value;
        setPassword(value);
        if (confirmPassword && value !== confirmPassword) {
            setPasswordError("Неверно указано");
        } else {
            setPasswordError("");
        }
    };

    const handleConfirmPasswordChange = (e) => {
        const value = e.target.value;
        setConfirmPassword(value);
        if (password && value !== password) {
            setPasswordError("Неверно указано");
        } else {
            setPasswordError("");
        }
    };

    // Разделяем поля на левую и правую колонки
    const leftColumnFields = RegisterDTO.filter(field => 
        ["companyName", "inn", "firstName", "name", "patronymic"].includes(field.name)
    );
    
    const rightColumnFields = RegisterDTO.filter(field => 
        ["email", "phone", "password", "confirmPassword"].includes(field.name)
    );

    const handleRegister = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setPasswordError("");

        try {
            const formData = Object.fromEntries(new FormData(e.target));
            
            // Проверка совпадения паролей
            if (formData.password !== formData.confirmPassword) {
                setPasswordError("Неверно указано");
                setIsLoading(false);
                return;
            }

            // Проверка согласия на обработку персональных данных
            if (!personalDataChecked) {
                toast.open("Необходимо согласие на обработку персональных данных", "Ошибка");
                setIsLoading(false);
                return;
            }

            // Удаляем confirmPassword из данных перед отправкой
            delete formData.confirmPassword;
            
            console.log("Начало регистрации, данные формы:", formData);
            await RegisterUser(formData);
            toast.open("Регистрация прошла успешно!", "Успех");
            navigate("/subscribe");
        } catch (error) {
            console.error("Ошибка регистрации:", error);
            let errorMessage = error.message || "Ошибка при регистрации";
            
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
        <div className="register_page">
            <svg className="register_decorative_lines" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 800" preserveAspectRatio="none">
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
            
            <form onSubmit={handleRegister} className="register_form_container">
                <h1>Регистрация</h1>
                
                <UserTypeToggle 
                    userType={userType}
                    onChange={setUserType}
                />

                <div className="register_form_grid">
                    <div className="register_form_column_left">
                        {leftColumnFields.map(field => (
                            <InputSlot key={field.name} {...field} />
                        ))}
                    </div>
                    
                    <div className="register_form_column_right">
                        {rightColumnFields.map(field => (
                            <div key={field.name} className={field.name === "confirmPassword" && passwordError ? "input_error_wrapper" : ""}>
                                <InputSlot 
                                    {...field}
                                    onChange={field.name === "password" ? handlePasswordChange : field.name === "confirmPassword" ? handleConfirmPasswordChange : undefined}
                                />
                                {field.name === "confirmPassword" && passwordError && (
                                    <span className="input_error_message">{passwordError}</span>
                                )}
                            </div>
                        ))}
                    </div>
                </div>

                <div className="register_toggles">
                    <ToggleSwitch
                        name="personalData"
                        label="Согласие на обработку персональных данных"
                        linkText="персональных данных"
                        linkUrl="#"
                        checked={personalDataChecked}
                        onChange={setPersonalDataChecked}
                    />
                    <ToggleSwitch
                        name="infoAd"
                        label="Согласие на получение информационно-рекламных материалов"
                        checked={infoAdChecked}
                        onChange={setInfoAdChecked}
                    />
                </div>

                <div className="register_form_actions">
                    <Link to="/login" className="register_back_link">Назад</Link>
                    <button type="submit" className="main_button" disabled={isLoading}>
                        {isLoading ? "Отправка..." : "Перейти к подпискам"}
                    </button>
                </div>

                <p className="register_legal_text">
                    Нажимая «Перейти к подпискам», вы принимаете условия{" "}
                    <a href="#" className="register_legal_link">Публичной оферты</a>
                </p>
            </form>
        </div>
    );
}
