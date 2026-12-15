using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17.Lib
{
    public class DataService : ISprint6Task6V17
    {
        public string CollectTextFromFile(string str, string path)
        {
            // Если файл не найден, обрабатывается переданный текст.
            string text = File.Exists(path) ? File.ReadAllText(path) : str;
            List<string> result = new List<string>();

            foreach (string line in text.Split('\n'))
            {
                string[] words = line.Split(new[] { ' ', '\t', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                if (words.Length >= 3)
                {
                    result.Add(words[2]);
                }
            }

            return string.Join(" ", result);
        }
    }
}
