namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Decides whether the system should currently be running in failover mode.
    /// </summary>
    public interface IFailoverModePolicy
    {
        bool IsFailoverModeActive();
    }
}
