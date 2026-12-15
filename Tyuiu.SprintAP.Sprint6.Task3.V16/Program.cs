/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #3 | Вариант #16
// Тема: Создание Desktop приложения на базе WinForms. Матрицы
// Выполнил: Alceu Paulo Rodrigues | ИИПБ-23-1
// Тюменский индустриальный университет (ТИУ)
// Высшая школа цифровых технологий
/////////////////////////////////////////////////////////////////////////////

namespace Tyuiu.SprintAP.Sprint6.Task3.V16
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_AP());
        }
    }
}
