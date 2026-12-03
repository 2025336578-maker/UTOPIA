
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
namespace Utopia
{
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance;
        public PlayerStats player;
        public Image healthFill, energyFill;
        public Text healthText, energyText, memoryText, messageText;
        Coroutine messageRoutine;
        void Awake() { Instance=this; }
        void Start() { if(player) player.Changed += Refresh; Refresh(); ShowMessage("ZONA CINZENTA // SETOR 07   |   Encontre uma saída."); }
        void OnDestroy() { if(player) player.Changed -= Refresh; }
        void Refresh()
        {
            if(!player) return;
            if(healthFill) healthFill.fillAmount=(float)player.Health/player.maxHealth;
            if(energyFill) energyFill.fillAmount=(float)player.Energy/player.maxEnergy;
            if(healthText) healthText.text=$"VIDA  {player.Health}/{player.maxHealth}";
            if(energyText) energyText.text=$"ENERGIA  {player.Energy}/{player.maxEnergy}";
            if(memoryText) memoryText.text=$"MEMÓRIAS  {player.Memories}/3";
        }
        public void ShowMemory(string title,string body) { ShowMessage(title+"\n"+body,6f); }
        public void ShowMessage(string msg,float duration=4f)
        {
            if(messageRoutine!=null) StopCoroutine(messageRoutine);
            messageRoutine=StartCoroutine(Message(msg,duration));
        }
        IEnumerator Message(string msg,float duration)
        {
            if(messageText) { messageText.text=msg; messageText.enabled=true; }
            yield return new WaitForSeconds(duration);
            if(messageText) messageText.enabled=false;
        }
    }
}
