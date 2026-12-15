/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #4 | Вариант #7
// Тема: Создание Desktop приложения на базе WinForms. Запись данных в файл
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

namespace Tyuiu.SprintAP.Sprint6.Task4.V7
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
