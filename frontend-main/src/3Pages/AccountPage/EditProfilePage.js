import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { GetAccountInStorage } from "../../Synchron.Core/Token";
import { GetUserAsync, PutUserAsync } from "../../Synchron.Core/WebApi/Users";
import InputSlot from "../../1Components/InputSlot/InputSlot";
import MainButton from "../../1Components/Buttons/MainButtons/MainButton";
import { useToast } from "../../2Widgets/ToastProvider/ToastContext";
import "./EditProfilePage.css";

export default function EditProfilePage() {
    const navigate = useNavigate();
    const toast = useToast();
    const account = GetAccountInStorage();
    
    const [formData, setFormData] = useState({
        companyName: account?.companyName || "",
        firstName: account?.firstName || "",
        name: account?.name || "",
        patronymic: account?.patronymic || ""
    });

    const [passwordData, setPasswordData] = useState({
        oldPassword: "",
        newPassword: "",
        confirmPassword: ""
    });

    const [imgUrl, setImgUrl] = useState(account?.imgUrl || "");
    const [isLoading, setIsLoading] = useState(false);
    const [isPasswordLoading, setIsPasswordLoading] = useState(false);

    useEffect(() => {
        // Загружаем актуальные данные пользователя
        const loadUserData = async () => {
            try {
                const userData = await GetUserAsync();
                if (userData) {
                    setFormData({
                        companyName: userData.companyName || "",
                        firstName: userData.firstName || "",
                        name: userData.name || "",
                        patronymic: userData.patronymic || ""
                    });
                    setImgUrl(userData.imgUrl || "");
                }
            } catch (error) {
                console.error("Ошибка загрузки данных пользователя:", error);
            }
        };
        loadUserData();
    }, []);

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handlePasswordChange = (e) => {
        const { name, value } = e.target;
        setPasswordData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handlePhotoUpload = () => {
        toast.open("Загрузка фото пока не реализована", "Информация");
    };

    const handleSaveProfile = async (e) => {
        e.preventDefault();
        setIsLoading(true);

        try {
            await PutUserAsync({
                companyName: formData.companyName,
                firstName: formData.firstName,
                name: formData.name,
                patronymic: formData.patronymic,
                imgUrl: imgUrl
            });
            
            toast.open("Профиль успешно обновлен!", "Успех");
            navigate("/account");
        } catch (error) {
            console.error("Ошибка обновления профиля:", error);
            toast.open(error?.message || "Не удалось обновить профиль", "Ошибка");
        } finally {
            setIsLoading(false);
        }
    };

    const handleChangePassword = async (e) => {
        e.preventDefault();
        
        if (passwordData.newPassword !== passwordData.confirmPassword) {
            toast.open("Новые пароли не совпадают", "Ошибка");
            return;
        }

        if (passwordData.newPassword.length < 8) {
            toast.open("Пароль должен содержать минимум 8 символов", "Ошибка");
            return;
        }

        toast.open("Смена пароля пока не реализована", "Информация");
        // TODO: Реализовать смену пароля через отдельный API эндпоинт
    };

    return (
        <div className="edit_profile_page">
            <h1 className="edit_profile_title">Редактирование профиля</h1>
            
            <div className="edit_profile_container">
                <div className="edit_profile_left">
                    <div 
                        className="edit_profile_avatar"
                        style={{
                            backgroundImage: imgUrl ? `url(${imgUrl})` : "none",
                            backgroundSize: "cover",
                            backgroundColor: imgUrl ? "transparent" : "#e0e0e0"
                        }}
                    >
                        {!imgUrl && <span className="avatar-placeholder">Фото</span>}
                    </div>
                    <button 
                        className="upload_photo_button"
                        onClick={handlePhotoUpload}
                    >
                        <i className="fas fa-camera" aria-hidden="true"></i>
                        Загрузить фото
                    </button>
                </div>

                <div className="edit_profile_right">
                    <form onSubmit={handleSaveProfile} className="profile_form">
                        <InputSlot 
                            placeholder="Название компании" 
                            name="companyName"
                            value={formData.companyName}
                            onChange={handleInputChange}
                        />
                        <InputSlot 
                            placeholder="Фамилия" 
                            name="firstName"
                            value={formData.firstName}
                            onChange={handleInputChange}
                        />
                        <InputSlot 
                            placeholder="Имя" 
                            name="name"
                            value={formData.name}
                            onChange={handleInputChange}
                        />
                        <InputSlot 
                            placeholder="Отчество" 
                            name="patronymic"
                            value={formData.patronymic}
                            onChange={handleInputChange}
                        />
                        <div className="form_actions">
                            <MainButton text={isLoading ? "Сохранение..." : "Сохранить"} />
                        </div>
                    </form>

                    <form onSubmit={handleChangePassword} className="password_form">
                        <h3 className="password_form_title">Сменить пароль</h3>
                        <InputSlot 
                            placeholder="Старый пароль" 
                            name="oldPassword"
                            type="password"
                            value={passwordData.oldPassword}
                            onChange={handlePasswordChange}
                        />
                        <InputSlot 
                            placeholder="Новый пароль" 
                            name="newPassword"
                            type="password"
                            value={passwordData.newPassword}
                            onChange={handlePasswordChange}
                        />
                        <InputSlot 
                            placeholder="Повторите пароль" 
                            name="confirmPassword"
                            type="password"
                            value={passwordData.confirmPassword}
                            onChange={handlePasswordChange}
                        />
                        <div className="form_actions">
                            <MainButton text={isPasswordLoading ? "Сохранение..." : "Сохранить"} />
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
}

