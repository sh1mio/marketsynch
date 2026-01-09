import { Link, Outlet } from "react-router-dom";
import { GetToken } from "../../Synchron.Core/Token";
import LinkButton from "../../1Components/Buttons/LinkButtons/LinkButton"
import "./OrdersPage.css"
import { useToast } from "../../2Widgets/ToastProvider/ToastContext";

export default function LoginPage() {
 
  const toast = useToast();
  function isNotAuth()
  {
    if(GetToken() === "Bearer null")
    {
        toast.open("Для продолжения авторизуйтесь","Авторизация")
        return true;  
    }
    return false;
  }
  
  return (
    <div className="order_page">
      <div className="operations">
        <Link to={isNotAuth() ? "/login" : "/orders/create"}>
          <button className="create_button" >
            Создание заявки <i class="fa fa-plus" aria-hidden="true"></i>
          </button>
        </Link>
        <Link to={"/orders"}>
          <button className="list_button" >
            Список заявок <i class="fa fa-list" aria-hidden="true"></i>
          </button>
        </Link>
        <Link to={"#"}>
          <button className="filter_button" >
            Фильтр <i class="fa fa-filter" aria-hidden="true"></i>
          </button>
        </Link>
      </div>
      <Outlet />
    </div>
  );
}


