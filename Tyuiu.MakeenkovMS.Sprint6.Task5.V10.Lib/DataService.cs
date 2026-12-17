using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MakeenkovMS.Sprint6.Task5.V10.Lib
{
    public class DataService : ISprint6Task5V10
    {
        public double[] LoadFromDataFile(string path)
        {
            CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");
            string[] lines = File.ReadAllLines(path);
            List<double> values = new List<double>();

            foreach (string rawLine in lines)
            {
                string[] tokens = rawLine.Split(
                    new char[] { ' ', '\t', ';' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (string rawToken in tokens)
                {
                    string token = rawToken.Trim();
                    if (string.IsNullOrEmpty(token))
                    {
                        continue;
                    }

                    bool parsed =
                        double.TryParse(token, NumberStyles.Float, ruCulture, out double number) ||
                        double.TryParse(token.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out number);

                    if (parsed)
                    {
                        double rounded = Math.Round(number, 3);
                        if (Math.Abs(rounded) > 1e-12)
                        {
                            values.Add(rounded);
                        }
                    }
                }
            }

            return values.ToArray();
        }
    }
}