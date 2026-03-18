@echo off
echo Проверка невалидного POST
curl -X POST http://localhost:5172/api/items -H "Content-Type: application/json" -d "{\"title\":\"\",\"author\":\"A\",\"year\":1800,\"price\":-50}"
echo.

echo Создание валидного элемента
curl -X POST http://localhost:5172/api/items -H "Content-Type: application/json" -d "{\"title\":\"Domain Driven Design\",\"author\":\"Eric Evans\",\"year\":2003,\"price\":60}"
echo.

echo Получение элемента по ID
curl http://localhost:5172/api/items/3
echo.

echo Получение всех элементов с фильтром и сортировкой
curl "http://localhost:5172/api/items?author=Evans&sort=price_desc"
echo.

echo Запрос по несуществующему ID
curl http://localhost:5172/api/items/999
echo.

echo Проверка заголовков RequestId и X-Elapsed-Ms
curl -i http://localhost:5172/api/items/3
echo.