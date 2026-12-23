namespace Ryugeki.Controls
{
    /// <summary>
    /// Anything that can control a fighter: a player now, and the AI in Phase 7.
    /// An interface is a contract, the same idea as in TypeScript.
    /// </summary>
    public interface IInputSource
    {
        /// <summary>Called exactly once per combat tick.</summary>
        InputButtons ReadTick();
    }
}
