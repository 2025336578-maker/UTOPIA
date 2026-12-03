
using UnityEngine;
namespace Utopia
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class CreatureAI : MonoBehaviour
    {
        public float patrolDistance = 2.4f, speed = 1.4f, noticeRange = 5f;
        public int contactDamage = 12, health = 70;
        Rigidbody2D body; Vector3 start; Transform player; int dir = 1; float hitCooldown;
        void Start() { body = GetComponent<Rigidbody2D>(); start = transform.position; GameObject p = GameObject.FindGameObjectWithTag("Player"); if(p) player=p.transform; }
        void FixedUpdate()
        {
            if (!body) return;
            if (player && Vector2.Distance(transform.position, player.position) < noticeRange)
                dir = player.position.x > transform.position.x ? 1 : -1;
            else if (Mathf.Abs(transform.position.x-start.x)>patrolDistance) dir *= -1;
            body.velocity = new Vector2(dir*speed, body.velocity.y);
            Vector3 s=transform.localScale; s.x=Mathf.Abs(s.x)*dir; transform.localScale=s;
        }
        public void ReceivePulse(int amount) { health -= amount; if(health<=0) Destroy(gameObject); }
        void OnCollisionStay2D(Collision2D c)
        {
            if(c.collider.CompareTag("Player") && Time.time>hitCooldown)
            {
                PlayerStats ps=c.collider.GetComponent<PlayerStats>(); if(ps) ps.Damage(contactDamage);
                hitCooldown=Time.time+1.1f;
            }
        }
    }
}
