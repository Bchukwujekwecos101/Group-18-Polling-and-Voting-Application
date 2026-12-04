namespace PollingApp;
public class VotingOption
{
    public int OptionId { get; set; }
    public string OptionText { get; set; } = "";
    public int VoteCount { get; set; }
    public void AddVote() { VoteCount++; }
    public override string ToString() { return OptionText; }
}
