namespace PollingApp;
public class Poll
{
    public int PollId { get; set; }
    public string Question { get; set; } = "";
    public List<VotingOption> Options { get; set; } = new List<VotingOption>();
    public int GetTotalVotes()
    {
        int total = 0;
        foreach (VotingOption option in Options) total += option.VoteCount;
        return total;
    }
    public override string ToString() { return Question; }
}
