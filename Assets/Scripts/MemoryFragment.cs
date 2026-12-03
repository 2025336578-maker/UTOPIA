
using UnityEngine;
namespace Utopia
{
    public class MemoryFragment : MonoBehaviour
    {
        public string memoryTitle = "REGISTRO 01 // PROTOCOLO DE SILÊNCIO";
        [TextArea] public string memoryText = "A cidade prometeu segurança. Depois, apagou os nomes de quem fez perguntas.";
        bool collected;
        void Update() { transform.position += Vector3.up * Mathf.Sin(Time.time*2f)*.0008f; }
        void OnTriggerEnter2D(Collider2D other)
        {
            if(collected || !other.CompareTag("Player")) return;
            collected=true;
            PlayerStats stats=other.GetComponent<PlayerStats>(); if(stats) stats.CollectMemory();
            if(HUDController.Instance) HUDController.Instance.ShowMemory(memoryTitle,memoryText);
            Destroy(gameObject);
        }
    }
}
