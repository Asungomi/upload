using UnityEngine;

namespace EventSystem
{
    [CreateAssetMenu(fileName = "EventHealEffect", menuName = "Event Effects/Heal Effect")]
    public class EventHealEffect : EventEffect
    {
        public int healAmount = 10;

        public override void Execute()
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null)
            {
                player.HealHealth(healAmount);
                Debug.Log($"Event: Player healed for {healAmount} HP");
            }
        }
    }
}