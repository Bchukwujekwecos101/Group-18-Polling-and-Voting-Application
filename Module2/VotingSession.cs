namespace PollingApp;
public class VotingSession
{
    private HashSet<int> votedPolls = new HashSet<int>();
    public bool HasVoted(int pollId) { return votedPolls.Contains(pollId); }
    public void RecordVote(int pollId) { votedPolls.Add(pollId); }
}
