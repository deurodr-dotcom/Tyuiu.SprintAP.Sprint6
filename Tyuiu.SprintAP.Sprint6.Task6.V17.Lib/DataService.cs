/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #6 | Вариант #17
// Тема: Создание Desktop приложения на базе WinForms. Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17.Lib
{
    public class DataService : ISprint6Task6V17
    {
        public string CollectTextFromFile(string path)
        {
            List<string> result = new List<string>();

            foreach (string line in File.ReadAllLines(path))
            {
                string[] words = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (words.Length >= 3)
                {
                    result.Add(words[2]);
                }
            }

            return string.Join(" ", result);
        }
    }
}
