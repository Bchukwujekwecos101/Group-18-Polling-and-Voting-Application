namespace PollingApp;
public class MainForm : Form
{
    private PollService polls;
    private VotingService voting;
    private ResultService results;
    private TextBox question = new TextBox();
    private TextBox options = new TextBox();
    private ComboBox pollList = new ComboBox();
    private ListBox optionList = new ListBox();
    private TextBox output = new TextBox();

    public MainForm(PollService polls, VotingService voting, ResultService results)
    {
        this.polls = polls;
        this.voting = voting;
        this.results = results;
        Text = "Group 18 - Polling and Voting Application";
        ClientSize = new Size(740, 490);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AddLabel("Create a poll", 20, 20);
        AddLabel("Question", 20, 55);
        question.SetBounds(20, 80, 320, 28);
        AddLabel("Options (one per line)", 20, 120);
        options.Multiline = true;
        options.ScrollBars = ScrollBars.Vertical;
        options.SetBounds(20, 145, 320, 180);
        AddButton("Create Poll", 20, 340, CreatePoll);
        AddLabel("Select a poll", 370, 20);
        pollList.DropDownStyle = ComboBoxStyle.DropDownList;
        pollList.SetBounds(370, 50, 340, 30);
        pollList.SelectedIndexChanged += SelectPoll;
        AddLabel("Voting options", 370, 90);
        optionList.SetBounds(370, 115, 340, 100);
        AddButton("Cast Vote", 370, 225, CastVote);
        AddButton("View Results", 535, 225, ViewResults);
        output.Multiline = true;
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.SetBounds(370, 275, 340, 180);
        AddButton("Exit", 20, 410, ExitApplication);
        Controls.AddRange(new Control[] { question, options, pollList, optionList, output });
        RefreshPolls();
    }
    private void AddLabel(string text, int x, int y)
    {
        Label label = new Label();
        label.Text = text;
        label.AutoSize = true;
        label.Location = new Point(x, y);
        Controls.Add(label);
    }
    private void AddButton(string text, int x, int y, EventHandler action)
    {
        Button button = new Button();
        button.Text = text;
        button.SetBounds(x, y, 150, 35);
        button.Click += action;
        Controls.Add(button);
    }
    private void RefreshPolls()
    {
        pollList.Items.Clear();
        foreach (Poll poll in polls.GetPolls()) pollList.Items.Add(poll);
        if (pollList.Items.Count > 0) pollList.SelectedIndex = 0;
    }
    private void CreatePoll(object sender, EventArgs e)
    {
        string message = polls.CreatePoll(question.Text, options.Lines);
        MessageBox.Show(message);
        if (message == "Poll created successfully.")
        {
            question.Clear();
            options.Clear();
            RefreshPolls();
            pollList.SelectedIndex = pollList.Items.Count - 1;
        }
    }
    private void SelectPoll(object sender, EventArgs e)
    {
        optionList.Items.Clear();
        output.Clear();
        Poll poll = pollList.SelectedItem as Poll;
        if (poll == null) return;
        foreach (VotingOption option in poll.Options) optionList.Items.Add(option);
    }
    private void CastVote(object sender, EventArgs e)
    {
        Poll poll = pollList.SelectedItem as Poll;
        VotingOption option = optionList.SelectedItem as VotingOption;
        if (poll == null || option == null) { MessageBox.Show("Select a poll and option."); return; }
        MessageBox.Show(voting.CastVote(poll.PollId, option.OptionId));
        output.Text = results.GetResults(poll);
    }
    private void ViewResults(object sender, EventArgs e)
    {
        Poll poll = pollList.SelectedItem as Poll;
        if (poll == null) { MessageBox.Show("Select a poll first."); return; }
        output.Text = results.GetResults(poll);
    }
    private void ExitApplication(object sender, EventArgs e) { Close(); }
}
