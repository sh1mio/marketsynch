import { useEffect } from "react";
import { useState } from "react";
import { GetAllOrdersAsync } from "../../../Synchron.Core/WebApi/Orders";
import OrderCard from "../../../2Widgets/OrderCard/OrderCard";
import { useToast } from "../../../2Widgets/ToastProvider/ToastContext";
import "./OrderList.css"


export default function OrdersList() {
    const [orders, setOrders] = useState([]);
    const [currentPage, setCurrentPage] = useState(1);
    const [itemsPerPage] = useState(9);
    const toast = useToast();
    
    useEffect(() => { 
        GetAllOrdersAsync().then(data => {
            if (Array.isArray(data)) setOrders(data);
            else if (data && Array.isArray(data.items)) setOrders(data.items);
            else setOrders([]);
        })
        .catch(error => {
            console.error("Ошибка загрузки заявок:", error);
            toast.open("Не удалось загрузить заявки", "Ошибка");
            setOrders([]);
        });
    }, []);
  
    // Пагинация
    const totalPages = Math.ceil(orders.length / itemsPerPage);
    const startIndex = (currentPage - 1) * itemsPerPage;
    const endIndex = startIndex + itemsPerPage;
    const currentOrders = orders.slice(startIndex, endIndex);
    const startItem = orders.length > 0 ? startIndex + 1 : 0;
    const endItem = Math.min(endIndex, orders.length);

    const handlePrevPage = () => {
        if (currentPage > 1) {
            setCurrentPage(currentPage - 1);
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    };

    const handleNextPage = () => {
        if (currentPage < totalPages) {
            setCurrentPage(currentPage + 1);
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    };
  
    return (
        <div className="orders_list_container">
            <div className="orders">
                {currentOrders.length > 0 ? (
                    currentOrders.map(x => 
                        <OrderCard 
                            key={x.id}
                            id={x.id} 
                            title={x.title} 
                            description={x.description} 
                            direction={x.directionName} 
                            subspecies={x.subspeciesName} 
                            deadline={x.deadLine} 
                            commentsCount={x.commentsCount}
                            onClick={() => toast.open("Еще не реализовано", "Ошибка")}
                        />
                    )
                ) : (
                    <div className="no_orders">Заявки не найдены</div>
                )}
            </div>
            
            {orders.length > 0 && (
                <div className="pagination">
                    <button 
                        className="pagination_btn prev" 
                        onClick={handlePrevPage}
                        disabled={currentPage === 1}
                    >
                        Назад
                    </button>
                    <button className="pagination_btn current" disabled>
                        {startItem}-{endItem}
                    </button>
                    <button 
                        className="pagination_btn next" 
                        onClick={handleNextPage}
                        disabled={currentPage === totalPages}
                    >
                        Вперед
                    </button>
                </div>
            )}
        </div>
    );
  }
  