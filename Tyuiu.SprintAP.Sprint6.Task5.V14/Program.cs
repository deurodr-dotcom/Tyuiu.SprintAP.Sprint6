/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #5 | Вариант #14
// Тема: Создание Desktop приложения на базе WinForms. Чтение данных из файла
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

namespace Tyuiu.SprintAP.Sprint6.Task5.V14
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
