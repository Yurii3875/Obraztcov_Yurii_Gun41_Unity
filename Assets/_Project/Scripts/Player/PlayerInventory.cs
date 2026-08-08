using System;
using UnityEngine;

namespace NeonBreach
{
    public sealed class PlayerInventory : MonoBehaviour
    {
        public event Action<int> KeycardsChanged;
        public event Action<int> AmmoChanged;
        public int Keycards { get; private set; }
        public int BonusAmmo { get; private set; }
        public void AddKeycard() { Keycards++; KeycardsChanged?.Invoke(Keycards); }
        public void AddAmmo(int amount) { BonusAmmo += amount; AmmoChanged?.Invoke(BonusAmmo); }
        public bool HasCards(int count) => Keycards >= count;
    }
}
