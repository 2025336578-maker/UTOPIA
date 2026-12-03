
using UnityEngine;

namespace Utopia
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float runMultiplier = 1.55f;
        public float jumpForce = 11f;
        public Transform groundCheck;
        public LayerMask groundLayer;
        public float groundRadius = .16f;
        [Header("Combat")]
        public GameObject pulsePrefab;
        public Transform castPoint;
        public float castCooldown = .35f;
        float nextCast;
        Rigidbody2D body;
        PlayerStats stats;
        bool facingRight = true;
        bool grounded;
        void Awake() { body = GetComponent<Rigidbody2D>(); stats = GetComponent<PlayerStats>(); }
        void Update()
        {
            grounded = groundCheck && Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
            float x = Input.GetAxisRaw("Horizontal");
            float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? runMultiplier : 1f);
            body.velocity = new Vector2(x * speed, body.velocity.y);
            if (x > .01f && !facingRight) Flip();
            else if (x < -.01f && facingRight) Flip();
            if (Input.GetKeyDown(KeyCode.Space) && grounded) body.velocity = new Vector2(body.velocity.x, jumpForce);
            if (Input.GetKeyDown(KeyCode.Z) && Time.time >= nextCast && stats && stats.SpendEnergy(12))
            {
                nextCast = Time.time + castCooldown;
                if (pulsePrefab && castPoint)
                {
                    GameObject pulse = Instantiate(pulsePrefab, castPoint.position, Quaternion.identity);
                    pulse.GetComponent<EnergyPulse>().SetDirection(facingRight ? 1 : -1);
                }
            }
            if (Input.GetKeyDown(KeyCode.X) && stats) stats.RestoreEnergy(18);
        }
        void Flip()
        {
            facingRight = !facingRight;
            Vector3 s = transform.localScale; s.x = Mathf.Abs(s.x) * (facingRight ? 1 : -1); transform.localScale = s;
        }
        void OnDrawGizmosSelected()
        {
            if (groundCheck) { Gizmos.color = Color.red; Gizmos.DrawWireSphere(groundCheck.position, groundRadius); }
        }
    }
}
