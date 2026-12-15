/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #0 | Вариант #26
// Тема: Создание Desktop приложения на базе WinForms. Расчет выражения
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

namespace Tyuiu.SprintAP.Sprint6.Task0.V26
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
