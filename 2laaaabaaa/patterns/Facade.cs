using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _2laaaabaaa.patterns
{
    public class UserDatabase
    {
        // Теперь БД принимает реальное имя
        public async Task<string> GetUserAsync(string userName)
        {
            await Task.Delay(1000);
            return $"Пользователь: {userName}";
        }
    }

    public class OrderDatabase
    {
        // Теперь БД принимает коробку с заказом и считает реальные товары
        public async Task<string> GetOrdersAsync(string userName, Box orderBox)
        {
            await Task.Delay(1500);
            int count = orderBox.Children.Count;
            if (count == 0) return $"У пользователя {userName} пока нет заказов.";
            return $"Заказы пользователя {userName}: {count} шт. На сумму {orderBox.GetPrice()} руб.";
        }
    }

    public class DataFacade
    {
        private readonly UserDatabase _userDb = new UserDatabase();
        private readonly OrderDatabase _orderDb = new OrderDatabase();

        // Фасад принимает имя и объект заказа из Form1
        public async Task<string> GetDashboardDataAsync(string userName, Box orderBox)
        {
            string user = await _userDb.GetUserAsync(userName);
            string orders = await _orderDb.GetOrdersAsync(userName, orderBox);
            return $"--- Данные профиля ---\n{user}\n{orders}";
        }
    }
}