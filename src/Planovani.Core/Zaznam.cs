// Log do CSV (Ondřej Kučera, C4c)
using System.Text;

namespace Planovani.Core;

public class Zaznam
{
    private object _zamek = new object();
    private StreamWriter _soubor;

    public Zaznam()
    {
        Directory.CreateDirectory("logs");
        string cesta = $"logs/{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{Environment.ProcessId}.csv";
        FileStream fileStream = new FileStream(cesta, FileMode.Create, FileAccess.Write, FileShare.Read, 4096,
            FileOptions.WriteThrough);
        _soubor = new StreamWriter(fileStream, Encoding.UTF8);
        _soubor.AutoFlush = true;
        _soubor.WriteLine("cas;vlakno;udalost;uloha;rozpisu");
    }

    public void Zapis(string udalost, int uloha, long rozpisu)
    {
        lock (_zamek)
        {
            _soubor.WriteLine($"{DateTime.Now:HH:mm:ss.fff};{Thread.CurrentThread.Name};{udalost};{uloha};{rozpisu}");
        }
    }
}