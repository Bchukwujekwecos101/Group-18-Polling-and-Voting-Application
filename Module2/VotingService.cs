namespace PollingApp;
public class VotingService
{
    private PollService polls;
    private VotingSession session;
    public VotingService(PollService polls, VotingSession session)
    {
        this.polls = polls;
        this.session = session;
    }
    public string CastVote(int pollId, int optionId)
    {
        Poll poll = polls.GetPoll(pollId);
        if (poll == null) return "Invalid poll.";
        if (session.HasVoted(pollId)) return "You have already voted in this poll.";
        foreach (VotingOption option in poll.Options)
        {
            if (option.OptionId != optionId) continue;
            option.AddVote();
            try { polls.Save(); }
            catch (IOException) { option.VoteCount--; return "Could not save vote."; }
            catch (UnauthorizedAccessException) { option.VoteCount--; return "Storage access denied."; }
            session.RecordVote(pollId);
            return "Vote recorded successfully.";
        }
        return "Invalid voting option.";
    }
}
