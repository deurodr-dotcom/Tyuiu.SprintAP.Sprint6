/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #1 | Вариант #8
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

namespace Tyuiu.SprintAP.Sprint6.Task1.V8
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
