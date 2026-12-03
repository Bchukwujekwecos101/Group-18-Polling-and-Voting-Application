namespace PollingApp;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Group18Polling");
            Directory.CreateDirectory(folder);
            PollRepository repository = new PollRepository(Path.Combine(folder, "polls.json"));
            PollService polls = new PollService(repository);
            VotingService voting = new VotingService(polls, new VotingSession());
            Application.Run(new MainForm(polls, voting, new ResultService()));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Application could not start or continue: " + ex.Message);
        }
    }
}
