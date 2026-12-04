using System.Text;
namespace PollingApp;
public class ResultService
{
    public string GetResults(Poll poll)
    {
        int total = poll.GetTotalVotes();
        StringBuilder result = new StringBuilder();
        result.AppendLine(poll.Question);
        result.AppendLine("Total votes: " + total);
        foreach (VotingOption option in poll.Options)
        {
            double percentage = 0;
            if (total > 0) percentage = 100.0 * option.VoteCount / total;
            result.AppendLine(option.OptionText + ": " + option.VoteCount + " vote(s) (" + percentage.ToString("F1") + "%)");
        }
        return result.ToString();
    }
}
