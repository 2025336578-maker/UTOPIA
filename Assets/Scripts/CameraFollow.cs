
using UnityEngine;
namespace Utopia
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target; public float smooth=6f; public Vector3 offset=new Vector3(0,1,-10);
        void LateUpdate()
        {
            if(!target) return;
            Vector3 goal=target.position+offset; transform.position=Vector3.Lerp(transform.position,goal,smooth*Time.deltaTime);
        }
    }
}
