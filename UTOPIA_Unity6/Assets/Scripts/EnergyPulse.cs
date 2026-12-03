
using UnityEngine;
namespace Utopia
{
    public class EnergyPulse : MonoBehaviour
    {
        public float speed = 9f, lifetime = 2f;
        public int damage = 35;
        int direction = 1;
        public void SetDirection(int d) { direction = d; transform.localScale = new Vector3(d,1,1); }
        void Start() { Destroy(gameObject, lifetime); }
        void Update() { transform.Translate(Vector3.right * direction * speed * Time.deltaTime, Space.World); }
        void OnTriggerEnter2D(Collider2D other)
        {
            CreatureAI creature = other.GetComponent<CreatureAI>();
            if (creature) creature.ReceivePulse(damage);
            if (!other.isTrigger) Destroy(gameObject);
        }
    }
}
