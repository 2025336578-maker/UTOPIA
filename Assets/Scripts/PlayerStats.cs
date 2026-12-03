
using UnityEngine;
using System;
namespace Utopia
{
    public class PlayerStats : MonoBehaviour
    {
        public int maxHealth = 100, maxEnergy = 100;
        public int Health { get; private set; }
        public int Energy { get; private set; }
        public int Memories { get; private set; }
        public event Action Changed;
        void Awake() { Health = maxHealth; Energy = maxEnergy; }
        public void Damage(int amount) { Health = Mathf.Max(0, Health - amount); Changed?.Invoke(); }
        public bool SpendEnergy(int amount)
        {
            if (Energy < amount) return false;
            Energy -= amount; Changed?.Invoke(); return true;
        }
        public void RestoreEnergy(int amount) { Energy = Mathf.Min(maxEnergy, Energy + amount); Changed?.Invoke(); }
        public void CollectMemory() { Memories++; RestoreEnergy(8); Changed?.Invoke(); }
    }
}
