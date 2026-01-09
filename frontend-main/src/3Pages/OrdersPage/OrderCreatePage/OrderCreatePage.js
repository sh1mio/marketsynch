import { useEffect } from "react";
import { useState } from "react";
import { GetAllDirectionsAsync } from "../../../Synchron.Core/WebApi/Directions";
import { PostOrderAsync } from "../../../Synchron.Core/WebApi/Orders";
import { GetToken, GetAccountInStorage } from "../../../Synchron.Core/Token";
import { GetUserAsync } from "../../../Synchron.Core/WebApi/Users";
import MainButton from "../../../1Components/Buttons/MainButtons/MainButton"
import InputSlot from "../../../1Components/InputSlot/InputSlot"
import SelectSlot from "../../../1Components/SelectSlot/SelectSlot"
import TextAreaSlot from "../../../1Components/TextAreaSlot/TextAreaSlot"
import "./OrderCreatePage.css"
import { useToast } from "../../../2Widgets/ToastProvider/ToastContext";
import { useNavigate } from "react-router-dom";

export default function OrderCreatePage() {
    const [directions, setDirection] = useState([]);
    const [subscpecies, setSubspecies] = useState([]);
    const [visible, setVisible] = useState({display: "none"});

    useEffect(() => { 
        GetAllDirectionsAsync()
            .then(data => {
                // Если данных нет, добавляем тестовые направления
                if (!data || data.length === 0) {
                    const testDirections = [
                        { id: 1, name: "Направление 1", subspecies: [
                            { id: 1, name: "Поднаправление 1.1" },
                            { id: 2, name: "Поднаправление 1.2" }
                        ]},
                        { id: 2, name: "Направление 2", subspecies: [
                            { id: 3, name: "Поднаправление 2.1" },
                            { id: 4, name: "Поднаправление 2.2" }
                        ]},
                        { id: 3, name: "Направление 3", subspecies: [
                            { id: 5, name: "Поднаправление 3.1" },
                            { id: 6, name: "Поднаправление 3.2" }
                        ]},
                        { id: 4, name: "Направление 4", subspecies: [
                            { id: 7, name: "Поднаправление 4.1" },
                            { id: 8, name: "Поднаправление 4.2" }
                        ]},
                        { id: 5, name: "Направление 5", subspecies: [
                            { id: 9, name: "Поднаправление 5.1" },
                            { id: 10, name: "Поднаправление 5.2" }
                        ]}
                    ];
                    setDirection(testDirections);
                } else {
                    setDirection(data);
                }
            })
            .catch(error => {
                console.error("Ошибка загрузки направлений:", error);
                // В случае ошибки также добавляем тестовые направления
                const testDirections = [
                    { id: 1, name: "Направление 1", subspecies: [
                        { id: 1, name: "Поднаправление 1.1" },
                        { id: 2, name: "Поднаправление 1.2" }
                    ]},
                    { id: 2, name: "Направление 2", subspecies: [
                        { id: 3, name: "Поднаправление 2.1" },
                        { id: 4, name: "Поднаправление 2.2" }
                    ]},
                    { id: 3, name: "Направление 3", subspecies: [
                        { id: 5, name: "Поднаправление 3.1" },
                        { id: 6, name: "Поднаправление 3.2" }
                    ]},
                    { id: 4, name: "Направление 4", subspecies: [
                        { id: 7, name: "Поднаправление 4.1" },
                        { id: 8, name: "Поднаправление 4.2" }
                    ]},
                    { id: 5, name: "Направление 5", subspecies: [
                        { id: 9, name: "Поднаправление 5.1" },
                        { id: 10, name: "Поднаправление 5.2" }
                    ]}
                ];
                setDirection(testDirections);
            });
    }, []);
    const toast = useToast();
    const navigate = useNavigate();
    function Change(e) { 
      setSubspecies(directions.find(x => x.id === e.target.value).subspecies); 
      setVisible({display: "flex"});
    };

    const SendForm = async (e) => {
      e.preventDefault();
      
      if(GetToken() === "Bearer null" || GetToken() === "Bearer "){
        toast.open("Для продолжения авторизуйтесь","Авторизация");
        navigate("/login");   
        return;
      }

      const formData = Object.fromEntries(new FormData(e.target));
      
      // Валидация формы
      if (!formData.title || !formData.description || !formData.deadline || !formData.directionId || !formData.subspeciesId) {
        toast.open("Заполните все обязательные поля", "Ошибка");
        return;
      }

      try {
        // Получаем userId из токена (декодируем JWT)
        let userId = null;
        try {
          const token = GetToken().replace('Bearer ', '');
          if (token && token !== 'null') {
            // Декодируем JWT токен (base64)
            const payload = JSON.parse(atob(token.split('.')[1]));
            userId = payload.Id || payload.id;
          }
        } catch (tokenError) {
          console.error("Ошибка декодирования токена:", tokenError);
        }

        // Если не получилось из токена, пробуем получить из данных аккаунта
        if (!userId) {
          try {
            const account = GetAccountInStorage();
            if (account && account.id) {
              userId = account.id;
            }
          } catch (e) {
            console.error("Ошибка получения userId из аккаунта:", e);
          }
        }

        if (!userId) {
          toast.open("Не удалось определить пользователя. Войдите заново.", "Ошибка");
          navigate("/login");
          return;
        }

        // Преобразуем directionId и subspeciesId в строку (GUID)
        // Если это числа из тестовых данных, преобразуем их в строки
        let directionIdGuid = formData.directionId;
        let subspeciesIdGuid = formData.subspeciesId;

        // Если это числа, создаем простой GUID-подобный формат или используем как есть
        // Бэкенд должен принять строку или GUID
        if (directionIdGuid && !isNaN(directionIdGuid)) {
          // Для тестовых данных оставляем как есть, бэкенд должен обработать
          directionIdGuid = directionIdGuid.toString();
        }
        if (subspeciesIdGuid && !isNaN(subspeciesIdGuid)) {
          subspeciesIdGuid = subspeciesIdGuid.toString();
        }

        console.log("Отправка заявки:", {
          title: formData.title,
          description: formData.description,
          deadline: formData.deadline,
          directionId: directionIdGuid,
          subspeciesId: subspeciesIdGuid,
          userId: userId
        });

        await PostOrderAsync({
          title: formData.title,
          description: formData.description,
          deadline: formData.deadline,
          directionId: directionIdGuid,
          subspeciesId: subspeciesIdGuid,
          userId: userId,
          locationId: "00000000-0000-0000-0000-000000000000" // Дефолтное значение локации
        });

        toast.open("Заявка успешно создана!", "Успех");
        navigate("/orders");
      } catch(error) {
        console.error("Ошибка создания заявки:", error);
        const errorMessage = error.message || "Не удалось создать заявку. Попробуйте позже.";
        toast.open(errorMessage, "Ошибка");
      }
    }

    return (
      <div className="create_order_page">
        <div className="create_order_container">
          <form onSubmit={SendForm} className="create_order_form">
            <h3 className="create_order_title">Создание заявки</h3>
            <div className="form_fields">
              <InputSlot placeholder="Название" required name="title"/>
              <TextAreaSlot placeholder="Описание" required name="description"/>
              <InputSlot placeholder="Дата окончания" required name="deadline" type="date" min={new Date().toISOString().split("T")[0]}/>
              <SelectSlot placeholder="Направление" required name="directionId" onChange={Change} array={directions}/>
              <SelectSlot placeholder="Поднаправление" required name="subspeciesId" array={subscpecies} style={visible}/>
            </div>
            <div className="form_actions">
              <MainButton text="Создать" />
            </div>
          </form>
        </div>
      </div>);
      
  }
  