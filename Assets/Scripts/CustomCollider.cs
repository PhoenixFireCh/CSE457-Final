using UnityEngine;

namespace DefaultNamespace {
    public enum ColliderType {
        Plane,
        Sphere,
        Capsule
    }
    
    public class CustomCollider : MonoBehaviour
    {
        public ColliderType colliderType = ColliderType.Plane;
        public float restitution = 0.2f;
        public float friction = 0.95f;
        
        // Plane-specific
        public Vector3 planeNormal = Vector3.up;
        
        // Sphere-specific (uses transform.position as center)
        public float sphereRadius = 1f;
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            
            switch (colliderType)
            {
                case ColliderType.Plane:
                    // Draw plane as a grid
                    Vector3 center = transform.position;
                    Vector3 right = Vector3.Cross(planeNormal, Vector3.forward).normalized;
                    if (right.magnitude < 0.1f) 
                        right = Vector3.Cross(planeNormal, Vector3.up).normalized;
                    Vector3 forward = Vector3.Cross(planeNormal, right).normalized;
                    
                    float size = 10f;
                    for (int i = -5; i <= 5; i++)
                    {
                        Gizmos.DrawLine(
                            center + right * i - forward * size/2, 
                            center + right * i + forward * size/2
                        );
                        Gizmos.DrawLine(
                            center + forward * i - right * size/2, 
                            center + forward * i + right * size/2
                        );
                    }
                    break;
                    
                case ColliderType.Sphere:
                    Gizmos.DrawWireSphere(transform.position, sphereRadius);
                    break;
            }
        }
        
        public bool CheckCollision(Vector3 particlePos, out Vector3 correctedPos, out Vector3 normal)
        {
            correctedPos = particlePos;
            normal = Vector3.up;
            
            switch (colliderType)
            {
                case ColliderType.Plane:
                    return CheckPlaneCollision(particlePos, out correctedPos, out normal);
                    
                case ColliderType.Sphere:
                    return CheckSphereCollision(particlePos, out correctedPos, out normal);
                    
                default:
                    return false;
            }
        }
        
        private bool CheckPlaneCollision(Vector3 particlePos, out Vector3 correctedPos, out Vector3 normal)
        {
            normal = planeNormal.normalized;
            Vector3 planePoint = transform.position;
            
            float distance = Vector3.Dot(particlePos - planePoint, normal);
            
            if (distance < 0)
            {
                // Particle is below plane
                correctedPos = particlePos - normal * distance;
                return true;
            }
            
            correctedPos = particlePos;
            return false;
        }
        
        private bool CheckSphereCollision(Vector3 particlePos, out Vector3 correctedPos, out Vector3 normal)
        {
            Vector3 sphereCenter = transform.position;
            Vector3 toParticle = particlePos - sphereCenter;
            float distance = toParticle.magnitude;
            
            if (distance < sphereRadius)
            {
                // Particle is inside sphere
                normal = toParticle.normalized;
                if (distance < 0.001f) // Particle at exact center
                {
                    normal = Vector3.up;
                }
                correctedPos = sphereCenter + normal * sphereRadius;
                return true;
            }
            
            correctedPos = particlePos;
            normal = Vector3.zero;
            return false;
        }
    }
}