using System.Text.Json;
namespace PollingApp;
public class PollRepository
{
    private string filePath;
    public PollRepository(string filePath) { this.filePath = filePath; }
    public List<Poll> Load()
    {
        if (!File.Exists(filePath)) return new List<Poll>();
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Poll>>(json) ?? throw new IOException("Invalid poll data.");
    }
    public void Save(List<Poll> polls)
    {
        string json = JsonSerializer.Serialize(polls, new JsonSerializerOptions { WriteIndented = true });
        string temporary = filePath + ".tmp";
        File.WriteAllText(temporary, json);
        File.Move(temporary, filePath, true);
    }
}
