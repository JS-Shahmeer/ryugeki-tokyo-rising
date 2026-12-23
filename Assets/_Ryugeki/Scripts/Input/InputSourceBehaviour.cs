using UnityEngine;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Base for input sources that are attached to objects in a scene. Unity's Inspector can't
    /// show an interface field, so scripts refer to this class instead of IInputSource.
    /// </summary>
    public abstract class InputSourceBehaviour : MonoBehaviour, IInputSource
    {
        public abstract InputButtons ReadTick();
    }
}
