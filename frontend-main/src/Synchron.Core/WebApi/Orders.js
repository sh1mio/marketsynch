import configData from "../config.json"
import { GetToken } from "../Token";

export async function PostOrderAsync({title, description, deadline, directionId, subspeciesId, userId, locationId}) {
    // ...реализация как была...
}

export async function GetMyOrdersAsync() {
    const response = await fetch(`${configData.SERVER_URL}/api/Orders/my`, {
        headers:  { 
            'Authorization': GetToken()
        }
    });
    
    if (!response.ok) {
        throw new Error(`Ошибка загрузки моих заявок: ${response.status}`);
    }
    
    return await response.json();
}

export async function GetAllOrdersAsync() {
    const response = await fetch(`${configData.SERVER_URL}/api/Orders`, {
        headers:  { 
            'Authorization': GetToken()
        }
    });
    
    if (!response.ok) {
        throw new Error(`Ошибка загрузки заявок: ${response.status}`);
    }
    
    return await response.json();
}
