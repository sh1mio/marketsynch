import { SetAccountInStorage, GetToken } from "../Token";
import { GetUserAsync, LoginUserAsync, RegisterUserAsync } from "../WebApi/Users";

export async function LoginUser(formData)
{
    try {
        // Выполняем вход и сохраняем токен
        await LoginUserAsync(formData);
        
        // Проверяем, что токен действительно сохранен
        const token = GetToken();
        console.log("Токен после логина:", token ? "сохранен" : "не найден");
        
        if (!token || token === 'Bearer null' || token === 'Bearer ') {
            throw new Error("Токен не был сохранен после входа. Попробуйте войти снова.");
        }
        
        // Получаем данные пользователя
        const account = await GetUserAsync(); 
        SetAccountInStorage(account);
        
        // Всегда переходим на страницу аккаунта при успешной авторизации
        window.location.href = "/account";
    } catch (error) {
        console.error("Ошибка входа:", error);
        throw error; // Пробрасываем ошибку для обработки в компоненте
    }
}

export async function RegisterUser(formData)
{
    try {
        await RegisterUserAsync(formData);
        window.location.href = "/login";
    } catch (error) {
        console.error("Ошибка регистрации:", error);
        throw error;
    }
}
