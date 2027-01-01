using System; // Подключаем основные возможности C#.
using System.Windows.Forms; // Подключаем графический интерфейс.
using System.Drawing; // Подключаем работу с координатами и размерами.

class Program // Главный класс программы.
{
    [STAThread] // Задаём режим работы графического приложения.
    static void Main(string[] args) // Главный метод программы.
    {
        MyForm mainForm = new MyForm(); // Создаём окно нашего класса.
        Application.Run(mainForm); // Запускаем приложение.
    }
}

class MyForm : Form // Создаём собственный класс на основе класса Form.
{
    private Button buttonRock; // Объявляем кнопку выбора камня.
    private Button buttonScissors; // Объявляем кнопку выбора ножниц.
    private Button buttonPaper; // Объявляем кнопку выбора бумаги.

    private Label labelComputer; // Объявляем поле выбора компьютера.
    private Label labelPlayer; // Объявляем поле выбора игрока.
    private Label labelResult; // Объявляем поле результата.

    private Random random = new Random(); // Создаём генератор случайных чисел.
    private int computer; // Объявляем переменную для выбора компьютера.
    private int player; // Объявляем переменную для выбора игрока.

    public MyForm() // Конструктор графического окна.
    {
        Text = "Камень, ножницы, бумага"; // Название окна.
        Width = 900; // Ширина окна.
        Height = 800; // Высота окна.
        FormBorderStyle = FormBorderStyle.Fixed3D; // Фиксируем границы окна.
        BackColor = Color.AliceBlue; // Задаём фон окна.

        // Создание заголовка игры.

        Label labelTitle = new Label(); // Создаём надпись.
        SetInitialParams(labelTitle, 192, 20, 500, 60, "Камень, ножницы, бумага");
        labelTitle.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.

        // Создание надписи над выбором компьютера.

        Label labelComputerTitle = new Label(); // Создаём поясняющую надпись.
        SetInitialParams(labelComputerTitle, 242, 100, 400, 50, "Выбор компьютера");
        labelComputerTitle.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.

        // Создание поля выбора компьютера.

        labelComputer = new Label(); // Создаём поле отображения.
        SetInitialParams(labelComputer, 242, 155, 400, 80, "");
        labelComputer.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.
        labelComputer.BackColor = Color.White; // Устанавливаем белый фон.

        // Создание надписи над выбором игрока.

        Label labelPlayerTitle = new Label(); // Создаём поясняющую надпись.
        SetInitialParams(labelPlayerTitle, 242, 255, 400, 50, "Выбор игрока");
        labelPlayerTitle.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.

        // Создание поля выбора игрока.

        labelPlayer = new Label(); // Создаём поле отображения.
        SetInitialParams(labelPlayer, 242, 310, 400, 80, "");
        labelPlayer.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.
        labelPlayer.BackColor = Color.White; // Устанавливаем белый фон.

        // Создание инструкции для игрока.

        Label labelInstruction = new Label(); // Создаём поясняющую надпись.
        SetInitialParams(labelInstruction, 192, 410, 500, 50, "Нажать на любую кнопку(камень ножницы бумага)");
        labelInstruction.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.

        // Создание кнопки «Камень».

        buttonRock = new Button(); // Создаём кнопку.
        SetInitialParams(buttonRock, 92, 470, 220, 80, "Камень");
        buttonRock.Click += RockClick; // Назначаем обработчик нажатия.

        // Создание кнопки «Ножницы».

        buttonScissors = new Button(); // Создаём кнопку.
        SetInitialParams(buttonScissors, 332, 470, 220, 80, "Ножницы");
        buttonScissors.Click += ScissorsClick; // Назначаем обработчик нажатия.

        // Создание кнопки «Бумага».

        buttonPaper = new Button(); // Создаём кнопку.
        SetInitialParams(buttonPaper, 572, 470, 220, 80, "Бумага");
        buttonPaper.Click += PaperClick; // Назначаем обработчик нажатия.

        // Создание надписи над результатом.

        Label labelResultTitle = new Label(); // Создаём поясняющую надпись.
        SetInitialParams(labelResultTitle, 242, 580, 400, 50, "Результат игры");
        labelResultTitle.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.

        // Создание поля результата.

        labelResult = new Label(); // Создаём поле отображения результата.
        SetInitialParams(labelResult, 242, 635, 400, 80, "");
        labelResult.TextAlign = ContentAlignment.MiddleCenter; // Выравниваем текст по центру.
        labelResult.BackColor = Color.White; // Устанавливаем белый фон.

        labelTitle.Font = new Font("Arial", 24, FontStyle.Bold); // Оформляем заголовок.
        labelComputer.Font = new Font("Arial", 22); // Увеличиваем текст выбора компьютера.
        labelPlayer.Font = new Font("Arial", 22); // Увеличиваем текст выбора игрока.
        labelResult.Font = new Font("Arial", 26, FontStyle.Bold); // Выделяем результат игры.

        buttonRock.BackColor = Color.SteelBlue; // Задаём цвет кнопки камня.
        buttonRock.ForeColor = Color.White; // Задаём белый цвет текста.

        buttonScissors.BackColor = Color.SteelBlue; // Задаём цвет кнопки ножниц.
        buttonScissors.ForeColor = Color.White; // Задаём белый цвет текста.

        buttonPaper.BackColor = Color.SteelBlue; // Задаём цвет кнопки бумаги.
        buttonPaper.ForeColor = Color.White; // Задаём белый цвет текста.


    }

    // Метод настройки элементов управления.

    private void SetInitialParams(Control element, int x, int y, int width, int height, string text)
    {
        element.Location = new Point(x, y); // Определяем положение элемента.
        element.Size = new Size(width, height); // Определяем размеры элемента.
        element.Text = text; // Задаём отображаемый текст.
        element.Font = new Font("Arial", 18); // Задание Шрифта.
        Controls.Add(element); // Добавляем элемент в окно приложения.
    }

    // Обработчик нажатия кнопки «Камень».

    private void RockClick(object sender, EventArgs e)
    {
        player = 0; // Присваиваем числовое обозначение камня.
        labelPlayer.Text = "Камень"; // Отображаем выбор игрока.
        ComputerChoice(); // Выполняем случайный выбор компьютера.
        GameResult(); // Определяем результат игры.
    }

    // Обработчик нажатия кнопки «Ножницы».

    private void ScissorsClick(object sender, EventArgs e)
    {
        player = 1; // Присваиваем числовое обозначение ножниц.
        labelPlayer.Text = "Ножницы"; // Отображаем выбор игрока.
        ComputerChoice(); // Выполняем случайный выбор компьютера.
        GameResult(); // Определяем результат игры.
    }

    // Обработчик нажатия кнопки «Бумага».

    private void PaperClick(object sender, EventArgs e)
    {
        player = 2; // Присваиваем числовое обозначение бумаги.
        labelPlayer.Text = "Бумага"; // Отображаем выбор игрока.
        ComputerChoice(); // Выполняем случайный выбор компьютера.
        GameResult(); // Определяем результат игры.
    }

    // Метод случайного выбора компьютера.

    private void ComputerChoice()
    {
        computer = random.Next(0, 3); // Получаем случайное число от 0 до 2.

        if (computer == 0) // Если выпало число 0.
        {
            labelComputer.Text = "Камень"; // Компьютер выбирает камень.
        }
        else if (computer == 1) // Если выпало число 1.
        {
            labelComputer.Text = "Ножницы"; // Компьютер выбирает ножницы.
        }
        else // Если выпало число 2.
        {
            labelComputer.Text = "Бумага"; // Компьютер выбирает бумагу.
        }
    }

    // Метод определения результата игры.

    private void GameResult()
    {
        if (player == computer) // Если выбор игрока и компьютера совпадает.
        {
            labelResult.Text = "Ничья"; // Выводим ничью.
            labelResult.ForeColor = Color.Gray; // Задаём серый цвет текста.
        }
        else if ((player == 0 && computer == 1) ||
                 (player == 1 && computer == 2) ||
                 (player == 2 && computer == 0))
        {
            labelResult.Text = "Победа"; // Выводим победу игрока.
            labelResult.ForeColor = Color.Green; // Задаём зелёный цвет текста.
        }
        else // Во всех остальных случаях.
        {
            labelResult.Text = "Поражение"; // Выводим поражение игрока.
            labelResult.ForeColor = Color.Red; // Задаём красный цвет текста.
        }
    }
}