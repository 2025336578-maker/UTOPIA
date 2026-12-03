
using UnityEngine;
namespace Utopia
{
    public class ExitGate : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if(other.CompareTag("Player") && HUDController.Instance)
                HUDController.Instance.ShowMessage("FIM DA DEMONSTRAÇÃO\\nO sinal continua além do bloqueio...",8f);
        }
    }
}
