using System;
using UnityEngine;

namespace NeonBreach
{
    public enum Faction { Player, Enemy, Neutral }

    public sealed class Health : MonoBehaviour
    {
        public event Action<int, int> Changed;
        public event Action<Health> Died;
        public int Current { get; private set; }
        public int Maximum { get; private set; }
        public Faction Faction { get; private set; }
        public bool IsDead => Current <= 0;

        public void Configure(int maximum, Faction faction)
        {
            Maximum = maximum; Current = maximum; Faction = faction;
        }

        public void Damage(int amount, Faction source)
        {
            if (IsDead || source == Faction) return;
            Current = Mathf.Max(0, Current - amount); Changed?.Invoke(Current, Maximum);
            if (Current == 0) Died?.Invoke(this);
        }

        public void Heal(int amount)
        {
            if (IsDead || Current >= Maximum) return;
            Current = Mathf.Min(Maximum, Current + amount); Changed?.Invoke(Current, Maximum);
        }
    }
}
