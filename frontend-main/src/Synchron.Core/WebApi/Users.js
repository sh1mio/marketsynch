import configData from "../config.json"
import { GetToken, RemoveToken, SetToken, UpdateToken } from "../Token";

export async function GetAllUsersAsync() {
    return await fetch(`${configData.SERVER_URL}/users`, {
        headers:  { 
            'Authorization': GetToken()
        }
    })
    .then(response => response.json());
}

export async function GetUserAsync() {
    const token = GetToken();
    console.log("GetUserAsync: проверка токена", token ? "есть" : "нет");
    
    if (!token || token === 'Bearer null' || token === 'Bearer ') {
        console.error("GetUserAsync: токен отсутствует или пустой");
        throw new Error("Токен авторизации отсутствует. Пожалуйста, войдите заново.");
    }

    console.log("GetUserAsync: отправка запроса на", `${configData.SERVER_URL}/api/PersonalAccount`);
    const response = await fetch(`${configData.SERVER_URL}/api/PersonalAccount`, {
        headers:  { 
            'Authorization': token,
            'Content-Type': 'application/json'
        }
    });
    
    console.log("GetUserAsync: статус ответа", response.status, response.statusText);

    if (!response.ok) {
        let msg = "Ошибка авторизации.";
        try {
            const contentType = response.headers.get("content-type");
            if (contentType && contentType.includes("application/json")) {
                const errorDetails = await response.json();
                msg = errorDetails.message || errorDetails.error || msg;
            } else {
                msg = await response.text() || msg;
            }
        } catch (e) {
            console.error("Ошибка при чтении ответа:", e);
        }
        
        if (response.status === 401) {
            throw new Error("Сессия истекла. Пожалуйста, войдите заново.");
        }
        
        throw new Error(msg || "Ошибка авторизации. Проверьте логин и пароль.");
    }

    const text = await response.text();
    if (!text || text.trim() === '') {
        throw new Error("Пустой ответ от сервера. Попробуйте позже.");
    }
    
    try {
        return JSON.parse(text);
    } catch (parseError) {
        console.error("Ошибка парсинга JSON:", parseError);
        console.error("Полученный текст:", text);
        throw new Error("Некорректный ответ от сервера. Попробуйте позже или обратитесь к администратору.");
    }
}

export async function RegisterUserAsync(formData) {
    // Обработка чекбоксов: если чекбокс не отмечен, он не попадает в FormData
    const requestData = {
        companyName: formData.companyName || '',
        inn: formData.inn || '',
        firstName: formData.firstName || '',
        name: formData.name || '',
        patronymic: formData.patronymic || '',
        email: formData.email || '',
        phone: formData.phone || '',
        password: formData.password || '',
        personalDataConsent: formData.personalData === "on" || formData.personalData === true || false,
        infoAdConsent: formData.infoAd === "on" || formData.infoAd === true || false
    };

    console.log("=== РЕГИСТРАЦИЯ ===");
    console.log("Исходные данные формы:", formData);
    console.log("Подготовленные данные для отправки:", requestData);
    console.log("URL бэкенда:", `${configData.SERVER_URL}/api/Auth/register`);

    try {
        const response = await fetch(`${configData.SERVER_URL}/api/Auth/register`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(requestData),
            redirect: 'follow'
        });

        console.log("Статус ответа:", response.status, response.statusText);
        console.log("Заголовки ответа:", Object.fromEntries(response.headers.entries()));

        if (!response.ok) {
            let errorMessage = `Ошибка регистрации: ${response.status} ${response.statusText}`;
            let errorDetails = null;
            
            try {
                const contentType = response.headers.get("content-type");
                if (contentType && contentType.includes("application/json")) {
                    errorDetails = await response.json();
                    errorMessage = errorDetails.message || 
                                  errorDetails.error || 
                                  errorDetails.title || 
                                  JSON.stringify(errorDetails) || 
                                  errorMessage;
                    console.error("Детали ошибки (JSON):", errorDetails);
                } else {
                    const errorText = await response.text();
                    console.error("Детали ошибки (текст):", errorText);
                    errorMessage = errorText || errorMessage;
                }
            } catch (e) {
                console.error("Ошибка при парсинге ответа:", e);
            }
            
            throw new Error(errorMessage);
        }

        const result = await response.json().catch(() => ({}));
        console.log("Успешный ответ:", result);
        return result;
    } catch (error) {
        console.error("=== ОШИБКА РЕГИСТРАЦИИ ===");
        console.error("Тип ошибки:", error.constructor.name);
        console.error("Сообщение:", error.message);
        console.error("Полная ошибка:", error);
        
        // Обработка сетевых ошибок (Failed to fetch)
        if (error instanceof TypeError && (error.message === 'Failed to fetch' || error.message.includes('fetch'))) {
            console.error("Сетевая ошибка. Возможные причины:");
            console.error("1. Бэкенд не запущен на", configData.SERVER_URL);
            console.error("2. Неправильный URL в config.json");
            console.error("3. Проблема с CORS (проверьте настройки бэкенда)");
            console.error("4. Блокировка файрволом или антивирусом");
            throw new Error(`Не удалось подключиться к серверу. Убедитесь, что бэкенд запущен на ${configData.SERVER_URL} и CORS настроен правильно.`);
        }
        
        // Пробрасываем другие ошибки дальше
        throw error;
    }
}

export async function LoginUserAsync(formData) {
    try {
        const response = await fetch(`${configData.SERVER_URL}/api/Auth/login`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify({ ...formData })
        });

        if (!response.ok) {
            let errorMessage = `Ошибка входа: ${response.status} ${response.statusText}`;
            try {
                const contentType = response.headers.get("content-type");
                if (contentType && contentType.includes("application/json")) {
                    const errorDetails = await response.json();
                    errorMessage = errorDetails.message || 
                                  errorDetails.error || 
                                  errorDetails.title || 
                                  errorMessage;
                } else {
                    const errorText = await response.text();
                    errorMessage = errorText || errorMessage;
                }
            } catch (e) {
                console.error("Ошибка при парсинге ответа:", e);
            }
            throw new Error(errorMessage);
        }

        const tokenData = await response.json();
        console.log("Полученные данные токена:", tokenData);
        
        // Токены приходят в формате { accessToken, refreshToken }
        // Используем accessToken для авторизации
        let accessToken = null;
        if (typeof tokenData === 'string') {
            accessToken = tokenData;
        } else if (tokenData && tokenData.accessToken) {
            accessToken = tokenData.accessToken;
        } else if (tokenData && tokenData.access_token) {
            accessToken = tokenData.access_token;
        } else {
            console.error("Не удалось извлечь токен из ответа:", tokenData);
            throw new Error("Неверный формат ответа от сервера. Токен не найден.");
        }
        
        if (!accessToken || typeof accessToken !== 'string') {
            throw new Error("Токен авторизации не получен или имеет неверный формат.");
        }
        
        SetToken(accessToken);
        console.log("Токен успешно сохранен");
        return tokenData;
    } catch (error) {
        console.error("=== ОШИБКА ВХОДА ===");
        console.error("Тип ошибки:", error.constructor.name);
        console.error("Сообщение:", error.message);
        console.error("Полная ошибка:", error);
        
        if (error instanceof TypeError && (error.message === 'Failed to fetch' || error.message.includes('fetch'))) {
            throw new Error(`Не удалось подключиться к серверу. Убедитесь, что бэкенд запущен на ${configData.SERVER_URL} и CORS настроен правильно.`);
        }
        
        throw error;
    }
}

export async function SubscribeUserAsync(subscriptionId) {
    
    let token = await fetch(`${configData.SERVER_URL}/users/subscribe/${subscriptionId}`, {
      method: "POST",
      headers: {'Authorization': GetToken()}
    }).then(response => response.json());
    alert(GetToken());
    UpdateToken(token);
    alert(GetToken());
}

export async function UnSubscribeUserAsync(subscriptionId) {
    UpdateToken(
    await fetch(`${configData.SERVER_URL}/users/subscribe/${subscriptionId}`, {
      method: "POST",
      headers: {'Authorization': GetToken()}
    }).then(response => response.json()));
}

export async function PutUserAsync({companyName, firstName = "", name = "", patronymic = "", imgUrl = "", infoAdConsent = null}) {
    try {
        const token = GetToken();
        
        // Формируем DTO согласно UpdateUserDTO (только допустимые поля)
        const dto = {};
        if (companyName !== undefined && companyName !== null) dto.companyName = companyName;
        if (firstName !== undefined && firstName !== null) dto.firstName = firstName;
        if (name !== undefined && name !== null) dto.name = name;
        if (patronymic !== undefined && patronymic !== null) dto.patronymic = patronymic;
        if (imgUrl !== undefined && imgUrl !== null) dto.imgUrl = imgUrl;
        if (infoAdConsent !== undefined && infoAdConsent !== null) dto.infoAdConsent = infoAdConsent;

        const response = await fetch(`${configData.SERVER_URL}/api/PersonalAccount`, { 
            method: "PUT",
            headers: { 
                'Authorization': token,
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(dto)
        });

        if (!response.ok) {
            let errorMessage = `Ошибка обновления профиля: ${response.status} ${response.statusText}`;
            try {
                const contentType = response.headers.get("content-type");
                if (contentType && contentType.includes("application/json")) {
                    const errorDetails = await response.json();
                    errorMessage = errorDetails.message || errorDetails.error || errorMessage;
                } else {
                    const errorText = await response.text();
                    errorMessage = errorText || errorMessage;
                }
            } catch (e) {
                console.error("Ошибка при чтении ответа:", e);
            }
            throw new Error(errorMessage);
        }

        // Обновляем токен, если сервер вернул новый
        const responseText = await response.text();
        if (responseText) {
            try {
                const newToken = JSON.parse(responseText);
                if (newToken && typeof newToken === 'string') {
                    RemoveToken();
                    SetToken(newToken);
                }
            } catch (e) {
                // Если ответ не токен, игнорируем
            }
        }

        return {};
    } catch (error) {
        console.error("Ошибка обновления профиля:", error);
        throw error;
    }
}

export async function DeleteUserAsync() {
    await fetch(`${configData.SERVER_URL}/users`, { 
        method: "DELETE",
        headers: { 
            'Authorization': GetToken()
        }
    });
}