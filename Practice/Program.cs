char[][] maze = [['+', '+', '+'], ['.', '.', '.'], ['+', '+', '+']];
int[] entrance = [1, 0];

var stepsToExit = NearestExit(maze, entrance);

Console.WriteLine($"The count of steps to exit maze is: {stepsToExit}");
Console.ReadLine();

// Алгоритм обхода в ширину (BFS — Breadth-First Search) — это метод поиска и обхода графа
// или сетки (матрицы), при котором вершины (или клетки) исследуются по слоям,
// начиная от исходной точки, сначала посещая все вершины на расстоянии 1, потом на расстоянии 2,
// и так далее.
static int NearestExit(char[][] maze, int[] entrance)
{
    // Поскольку это матрица, то количество столбцов во всех строках
    // одинаковое
    int rowsCount = maze.Length, columnsCount = maze[0].Length;

    // Все возможные направления движения
    int[,] directions = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1} };

    // Очередь для поиска в ширину
    // Каждый элемент хранит координаты и количество шагов,
    // для достижения этой координаты

    var queue = new Queue<(int row, int col, int step)>();

    // Добавляем в очередь стартовую точку (вход в лабиринт) с 0 шагов
    queue.Enqueue((entrance[0], entrance[1], 0));

    // Помечаем вход как посещённый, чтобы не заходить туда повторно
    // Заменяем '.' на '+' (так как '+' — это 'стена' или 'занято')
    maze[entrance[0]][entrance[1]] = '+';

    // Начало BFS - проходим по всей очереди
    while (queue.Count > 0)
    {
        // Извлекаем первый элемент из очереди
        var (row, col, step) = queue.Dequeue();

        // Пробуем пойти во все 4 напрваления
        for (int i = 0; i < 4; i++)
        {
            // Шаг в новую строку
            int newRow = row + directions[i, 0];
            // Шаг в новый столбец
            int newCol = col + directions[i, 1];

            // Проверка: не вышли ли мы за пределы массива и не уперлись ли в стену
            if(newRow >= 0 && newRow < rowsCount
                && newCol >= 0 && newCol < columnsCount 
                && maze[newRow][newCol] == '.')
            {
                // Проверяем — находится ли клетка на границе лабиринта
                // ?? и не является ли она входом (вход мы уже пометили '+') ??
                if (newRow == 0 || newRow == rowsCount - 1 || newCol == 0 || newCol == columnsCount - 1)
                    return step + 1; // Нашли ближайший выход

                // Помечаем координату как посещенную
                maze[newRow][newCol] = '+';

                // Добавляем в очередь с инкрементированным шагом
                queue.Enqueue((newRow, newCol, step + 1));

            }
        }
    }


    return -1;
}