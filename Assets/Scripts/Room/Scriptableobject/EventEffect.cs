using UnityEngine;

namespace EventSystem
{
    public abstract class EventEffect : ScriptableObject
    {
        public abstract void Execute();
    }
}