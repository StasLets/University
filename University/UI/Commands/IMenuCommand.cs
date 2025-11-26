namespace AdmissionConsole.UI.Commands
{
    public interface IMenuCommand
    {
        string Description { get; }
        void Execute();
    }
}
