/* This assignment was originally created by Jack Lowry with the help of Jason Kim
 * for Summer 2025. It was recently updated by Jason Kim with the
 * help of Julia Lundblad and Bowei Chen for Autumn 2025. The bug model asset
 * used in this project was created and designed by Julia Lundblad.
 *
 * Project is built to work on Unity 6 (v. 6000.0.42f1).
 */

/* Cloth Simulator - CSE 457 Final Artifact
 * 
 * You will be working in this file to implement the main cloth simulation logic.
 * 
 * Key Concepts:
 * - Mass-Spring System: Cloth is modeled as particles connected by springs
 * - Three types of springs: structural (resist stretching), shear (resist shearing), 
 *   flexion (resist bending)
 * - Verlet Integration: A stable integration method that doesn't explicitly store velocity
 * - Overextension Constraint: Prevents springs from stretching too far
 * 
 * TODO Overview (5 tasks):
 *  1. Implement spring force using Hooke's Law (GetForce)
 *  2. Implement overextension constraint (CalculateDynamicInverseConstraint)
 *  3. Define shear and flexion spring connections (generateParticles)
 *  4. Implement fixed point detection (checkFixedPoint)
 *  5. Implement the physics loop with Verlet integration (ComputeMovement)
 * 
 * Suggestions:
 * - Start with Scene_FourCornersFixed to test basic behavior
 * - Then test Scene_ThreeCornersFixed and Scene_TwoCornersFixed
 * - Adjust spring constants if cloth is too stiff or too stretchy
 * 
 * Useful Unity Functions:
 * - Vector3.Distance(a, b): Returns distance between two points
 * - Vector3.Normalize(v): Returns unit vector in direction of v
 * - Time.deltaTime: Time elapsed since last frame
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using DefaultNamespace;
using UnityEngine.InputSystem.Interactions;
using Unity.IntegerTime;

public class Particle
{
    public List<SpringForce> springForces;
    public Vector3 forceAccumulator = Vector3.zero;
    public Vector3 inverseConstraintAccumulator = Vector3.zero;
    public Vector3 lastPosition;

    public float Mass;
    public float Scale;
    public Vector3 Position;
    public Vector3 Velocity;
    public GameObject SphereGameObject;

    public Particle(float mass, float scale, Vector3 position, Vector3 velocity, GameObject sphere)
    {
        lastPosition = position;
        Mass = mass;
        Scale = scale;
        Position = position;
        Velocity = velocity;
    }
    
    public void SetForces(List<SpringForce> newSpringForces)
    {
        springForces = newSpringForces;
    }

    public Vector3 GetForces()
    {
        Vector3 totalSpringForce = new Vector3(0.0f, 0.0f, 0.0f);
        foreach (SpringForce force in springForces)
        {
            totalSpringForce += force.GetForce();
        }
        return totalSpringForce;
    }

    public void CalculateDynamicInverseConstraint()
    {
        foreach (SpringForce force in springForces)
        {
            force.CalculateDynamicInverseConstraint();
        }
    }

    public void ApplyDynamicInverseConstraint()
    {
        Position += inverseConstraintAccumulator;
        inverseConstraintAccumulator = Vector3.zero;
    }

    public Vector3 GetVelocity()
    {
        return Velocity;
    }

    public void SetVelocity(Vector3 v)
    {
        Velocity = v;
    }
}

public class SpringForce
{
    private float _k;
    private float _restDist;
    private Particle _p1;
    private Particle _p2;
    private bool _p1Fixed;
    private bool _p2Fixed;
    private bool _dynamicInverseConstraint;
    private float _criticalDisplacementRatio;

    public SpringForce(float k, Particle p1, Particle p2, bool p1Fixed, bool p2Fixed, bool dynamicInverseConstraint, float criticalDisplacementRatio)
    {
        _k = k;
        _p1 = p1;
        _p2 = p2;
        _p1Fixed = p1Fixed;
        _p2Fixed = p2Fixed;
        _dynamicInverseConstraint = dynamicInverseConstraint;
        _criticalDisplacementRatio = criticalDisplacementRatio;
        
        // Rest length is the initial distance between particles
        _restDist = Vector3.Distance(p2.Position, p1.Position);
    }

    // ==================== TODO 1: Implement Hooke's Law ====================
    // 
    // Hooke's Law describes how springs behave:
    //   F = k * (currentDistance - restDistance)
    // 
    // The force should pull p1 toward p2 when stretched, push away when compressed.
    //
    // Steps:
    //   1. Calculate the current distance between _p2 and _p1
    //   2. Get the unit direction vector from _p1 toward _p2
    //   3. Calculate the spring force magnitude using Hooke's Law
    //   4. Return the force vector (magnitude * direction)
    //
    // Hint: Use Vector3.Distance() and Vector3.Normalize()
    // ===========================================================================
    public Vector3 GetForce()
    {
        float distance = Vector3.Distance(_p1.Position, _p2.Position);
        Vector3 unitVec = (_p2.Position - _p1.Position).normalized;
        float force = _k * (distance - _restDist);
        return force * unitVec;
    }

    // ==================== TODO 2: Implement Overextension Constraint ====================
    //
    // This prevents springs from stretching too far (cloth isn't infinitely elastic).
    // When a spring stretches beyond _criticalDisplacementRatio of its rest length,
    // we need to pull particles back toward each other.
    //
    // Your implementation should:
    //   1. Check if the spring is overextended (stretched too far)
    //   2. If so, calculate how much to move _p1 to fix it:
    //      - If _p2 is fixed: _p1 must move the full correction
    //      - If neither is fixed: _p1 moves half (the other half comes from _p2's spring)
    //   3. Accumulate the correction into _p1.inverseConstraintAccumulator
    //
    // Note: We only move _p1 here. The symmetric spring from _p2 handles _p2's movement.
    // ====================================================================================
    // ====================================================================================
    public void CalculateDynamicInverseConstraint()
    {
        if (_dynamicInverseConstraint)
        {
            Vector3 amountToMove = Vector3.zero;
            float distance = Vector3.Distance(_p1.Position, _p2.Position);
            Vector3 normal = (_p2.Position - _p1.Position).normalized;
            float ratio = (distance - _restDist)/_restDist;
            
            if (ratio > _criticalDisplacementRatio && !_p1Fixed)
            {
                float diff = _restDist * (1 + _criticalDisplacementRatio);
                Vector3 compensation = (distance - diff) * normal;
                if (!_p2Fixed) // Both un-fixed
                {
                    amountToMove = compensation/2;
                } else // one fixed
                {
                    amountToMove = compensation;
                }
                amountToMove *= 0.5f;
            }
            _p1.inverseConstraintAccumulator += amountToMove;
        }
    }
}


public class ClothObject : MonoBehaviour
{
    public float structuralConstant;
    public float shearConstant;
    public float flexionConstant;

    public float criticalDisplacementRatio;
    public int xParticles = 10;
    public int yParticles = 10;
    public float xDimension = 10;
    public float yDimension = 10;
    public Vector3 constantF = new Vector3(0f, -9.8f, 0f);
    public float dragF = 0f;
    public float mass = 0.1f;

    public bool fourCornersFixed = true;
    public bool threeCornersFixed = false;
    public bool twoCornersFixed = false;

    // Collision system
    public bool enableCollisions = true;
    private CustomCollider[] colliders;
    
    // Wind system
    public bool enableWind = false;
    public Vector3 windDirection = Vector3.right;
    public float windStrength = 5f;
    public float windTurbulence = 0.5f;
    public float windGustFrequency = 1f;

    public Mesh mesh;
    public List<Particle> particles;

    private Vector3[] vertices;
    private Transform _transform;

    private List<IForce> _globalForces;
    private ConstantForce _constantForce;
    private ViscousDragForce _viscousDragForce;

    private void Awake()
    {
        _constantForce = new ConstantForce(constantF);
        _viscousDragForce = new ViscousDragForce(dragF);
        _globalForces = new List<IForce>() {
            _constantForce,
            _viscousDragForce
        };
        _transform = GetComponent<Transform>();
        generateParticles();
    }

    private void Start()
    {
        colliders = FindObjectsByType<CustomCollider>(FindObjectsSortMode.None);
    }

    private void OnDrawGizmos()
    {
        if (particles == null)
        {
            return;
        }
        Gizmos.color = Color.black;
        for (int i = 0; i < particles.Count; i++)
        {
            Gizmos.DrawSphere(particles[i].Position, 0.1f);
        }
    }

    // ==================== TODO 3: Implement Fixed Point Detection ====================
    //
    // Determine if the particle at grid position (x, y) should be "pinned" in place.
    // Fixed particles don't move during simulation (like cloth pinned to a wall).
    //
    // The cloth grid looks like this (for a 10x10 grid):
    //
    //   (0,0) -------- (0,9)        <- top edge (x=0)
    //     |              |
    //     |              |
    //     |              |
    //   (9,0) -------- (9,9)        <- bottom edge (x=xParticles-1)
    //
    // Handle three cases based on boolean flags (only one is true at a time):
    //
    //   fourCornersFixed: Fix all 4 corners
    //   threeCornersFixed: Fix top-left, top-right, bottom-left (not bottom-right)
    //   twoCornersFixed: Fix only top-left and top-right
    //
    // Return true if (x,y) should be fixed, false otherwise.
    // ====================================================================================
    private bool checkFixedPoint(int x, int y)
    {
        bool tL = x == 0 && y == 0;
        bool tR = x == 0  && y == yParticles - 1;
        bool bL = x == xParticles - 1 && y == 0;
        bool bR = x == xParticles - 1 && y == yParticles - 1;

        if (fourCornersFixed)
        {
            return tL || tR || bL || bR;
        }
        if (threeCornersFixed)
        {
            return tL || tR || bL;
        }
        if (twoCornersFixed)
        {
            return tL || tR;
        }
        
        return false; // Placeholder - replace this
    }

    private void generateParticles()
    {
        GetComponent<MeshFilter>().mesh = mesh = new Mesh();
        GetComponent<MeshCollider>().sharedMesh = mesh;
        mesh.name = "Procedural Grid";

        // ==================== TODO 4: Define Spring Connection Offsets ====================
        //
        // Each spring type connects particles in different patterns.
        // Offsets are {i_offset, j_offset} from the current particle at (i, j).
        //
        // Structural springs: Connect to immediate horizontal & vertical neighbors (4 connections)
        // Shear springs: Connect to diagonal neighbors (4 connections)
        // Flexion springs: Connect to particles 2 steps away in each cardinal direction (4 connections)
        //
        // Example: An offset of {-1, 0} connects to the particle one step "left" in the i direction
        // ====================================================================================
        
        int[,] structuralConnections = {
            {-1, 0},
            {1, 0},
            {0, 1},
            {0, -1}
         };
        int[,] shearConnections = {
            {-1, -1},
            {1, 1},
            {1, -1},
            {-1, 1}
        };
        int[,] flexionConnections =
        {
            {-2, 0},
            {2, 0},
            {0, 2},
            {0, -2}
        };

        vertices = new Vector3[xParticles * yParticles * 2];
        Vector2[] uv = new Vector2[vertices.Length];

        particles = new List<Particle>();

        int offset = xParticles * yParticles;

        // Create all particles
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                Vector3 startPosition = new Vector3((float)i / (xParticles - 1) * xDimension - xDimension / 2f, 0.0f, (float)j / (yParticles - 1) * yDimension - yDimension / 2f);
                startPosition = startPosition + _transform.position;
                particles.Add(new Particle(
                    mass,
                    1.0f,
                    startPosition,
                    new Vector3(0.0f, 0.0f, 0.0f),
                    null));
                vertices[i * xParticles + j] = startPosition;
                vertices[offset + i * xParticles + j] = startPosition;
                uv[i] = new Vector2((float)i / (xParticles - 1), (float)j / (yParticles - 1));
                uv[offset + i] = new Vector2((float)i / (xParticles - 1), (float)j / (yParticles - 1));
            }
        }
        mesh.vertices = vertices;

        // Create mesh triangles (double-sided)
        int[] triangles = new int[xParticles * yParticles * 6 * 2];
        int tOffset = xParticles * yParticles * 6;
        for (int ti = 0, vi = 0, x = 0; x < xParticles - 1; x++, vi++)
        {
            for (int y = 0; y < yParticles - 1; y++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 4] = triangles[ti + 1] = vi + 1;
                triangles[ti + 3] = triangles[ti + 2] = vi + xParticles;
                triangles[ti + 5] = vi + xParticles + 1;

                ti += tOffset;
                triangles[ti] = offset + vi;
                triangles[ti + 3] = triangles[ti + 2] = offset + vi + 1;
                triangles[ti + 4] = triangles[ti + 1] = offset + vi + xParticles;
                triangles[ti + 5] = offset + vi + xParticles + 1;
                ti -= tOffset;
            }
        }
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        // Create and assign spring forces for each particle
        // This code creates springs based on the connection arrays defined above
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                List<SpringForce> forces = new List<SpringForce>();
                Particle p1 = particles[i * xParticles + j];
                bool p1Fixed = checkFixedPoint(i, j);

                // Create structural springs
                for (int k = 0; k < structuralConnections.GetLength(0); k++)
                {
                    int offset_i = i + structuralConnections[k, 0];
                    int offset_j = j + structuralConnections[k, 1];

                    // Skip if neighbor is out of bounds
                    if (offset_i < 0 || offset_i >= xParticles || offset_j < 0 || offset_j >= yParticles)
                    {
                        continue;
                    }

                    bool p2Fixed = checkFixedPoint(offset_i, offset_j);
                    Particle p2 = particles[offset_i * xParticles + offset_j];
                    
                    // Structural springs use dynamic constraint
                    forces.Add(new SpringForce(structuralConstant, p1, p2, p1Fixed, p2Fixed, true, criticalDisplacementRatio));
                }
                
                // Create shear springs
                for (int k = 0; k < shearConnections.GetLength(0); k++)
                {
                    int offset_i = i + shearConnections[k, 0];
                    int offset_j = j + shearConnections[k, 1];

                    if (offset_i < 0 || offset_i >= xParticles || offset_j < 0 || offset_j >= yParticles)
                    {
                        continue;
                    }

                    bool p2Fixed = checkFixedPoint(offset_i, offset_j);
                    Particle p2 = particles[offset_i * xParticles + offset_j];
                    
                    // Shear springs do NOT use dynamic constraint
                    forces.Add(new SpringForce(shearConstant, p1, p2, p1Fixed, p2Fixed, false, criticalDisplacementRatio));
                }
                
                // Create flexion springs
                for (int k = 0; k < flexionConnections.GetLength(0); k++)
                {
                    int offset_i = i + flexionConnections[k, 0];
                    int offset_j = j + flexionConnections[k, 1];

                    if (offset_i < 0 || offset_i >= xParticles || offset_j < 0 || offset_j >= yParticles)
                    {
                        continue;
                    }

                    bool p2Fixed = checkFixedPoint(offset_i, offset_j);
                    Particle p2 = particles[offset_i * xParticles + offset_j];
                    
                    // Flexion springs do NOT use dynamic constraint
                    forces.Add(new SpringForce(flexionConstant, p1, p2, p1Fixed, p2Fixed, false, criticalDisplacementRatio));
                }
                
                p1.SetForces(forces);
            }
        }
    }

    // Handles collision response between a particle and all scene colliders
    //
    // When a particle penetrates a collider:
    //  1. The particle is pushed out to the surface using the correctedPos
    //  2. The velocity is decomposed into its normal and tangential components
    //  3. The normal component is reflected and scaled by its restitution (its bounciness)
    //  4. The tangential component is scaled by its friction
    //  5. The lastPosition is updated to account for the new velocity for Verlet integration
    //
    // This function willb ecalled after integration, but before constraints are applied.
    private void HandleCollisions(Particle p)
    {
        if (!enableCollisions || colliders == null) return;
        
        foreach (var collider in colliders)
        {
            Vector3 correctedPos;
            Vector3 normal;
            
            if (collider.CheckCollision(p.Position, out correctedPos, out normal))
            {
                // Push the particle out of the collider
                p.Position = correctedPos;

                // Derive velocity from Verlet position
                Vector3 velocity = (p.Position - p.lastPosition) / Time.deltaTime;

                // Decompose velocity into normal and tangential components
                float normalVelocity = Vector3.Dot(velocity, normal);
                Vector3 tangentialVelocity = velocity - normal * normalVelocity;

                // Apply restitution (bounce) to nomral component, friction to tangential component
                normalVelocity = -normalVelocity * collider.restitution;
                tangentialVelocity *= collider.friction;

                // Reconstruct velocity and update lastPosition for Verlet
                velocity = normal * normalVelocity + tangentialVelocity;
                p.lastPosition = p.Position - velocity * Time.deltaTime;
            }
        }
    }
    
    // Calculates an approximate surface normal at a particle position.
    // 
    // The normal is computed by averaging cross products of edges from adjacent triangles.
    // This is used for our wind calculations - wind only affects surfaces facing into the wind.
    // 
    // For a particle at (i,j), we look at up to two adjacent triangles:
    // - Upper-left triangle: formed with particles at (i-1,j) and (i,j-1)
    // - Lower-right triangle: formed with particles at (i+1,j) and (i,j+1)
    // 
    // The cross product of two edge vectors gives a vector perpendicular to the surface.
    private Vector3 CalculateParticleNormal(int i, int j)
    {
        Vector3 normal = Vector3.zero;
        int count = 0;
        
        if (i > 0 && j > 0)
        {
            Vector3 p1 = particles[i * xParticles + j].Position;
            Vector3 p2 = particles[(i-1) * xParticles + j].Position;
            Vector3 p3 = particles[i * xParticles + (j-1)].Position;
            normal += Vector3.Cross(p2 - p1, p3 - p1);
            count++;
        }
        
        if (i < xParticles - 1 && j < yParticles - 1)
        {
            Vector3 p1 = particles[i * xParticles + j].Position;
            Vector3 p2 = particles[(i+1) * xParticles + j].Position;
            Vector3 p3 = particles[i * xParticles + (j+1)].Position;
            normal += Vector3.Cross(p2 - p1, p3 - p1);
            count++;
        }
        
        if (count > 0)
            normal /= count;
            
        return normal.normalized;
    }
    
    // Calculates the wind force acting on a particle based on its position and surface normal.
    //
    // The wind model has two components:
    // 1. Turbulence: Perlin noise creates natural-looking gusts that vary over space and time.
    //    The noise is sampled using position and time, so nearby particles experience similar gusts.
    // 2. Normal effect: Wind only pushes on surfaces facing into it (like a sail).
    //    The dot product between the surface normal and wind direction determines this.
    //    A surface perpendicular to wind gets full force; parallel surfaces get none.
    // 
    // Returns the wind force vector to be applied to the particle.
    private Vector3 GetWindAtPoint(Vector3 position, Vector3 normal)
    {
        if (!enableWind) return Vector3.zero;
        
        float gustNoise = Mathf.PerlinNoise(
            Time.time * windGustFrequency + position.x * 0.1f, 
            position.z * 0.1f
        );
        float gustFactor = 1f + gustNoise * windTurbulence;
        
        Vector3 wind = windDirection.normalized * windStrength * gustFactor;
        float normalEffect = Mathf.Max(0, Vector3.Dot(normal, wind.normalized));
        
        return wind * normalEffect;
    }
    
    // Processes keyboard input to control wind direction and strength in real-time.
    // 
    // NOTE: You may need to increase wind strength significantly to see its effects.
    //
    // Controls:
    // - WASD / Arrow keys: Change wind direction (accumulates for diagonal wind)
    // - Q: Decrease wind strength
    // - E: Increase wind strength  
    // - Space: Toggle wind on/off
    // 
    // Called every frame in Update() to allow for control during simulation.
    private void HandleWindControls()
    {
        if (!enableWind) return;
        
        Vector3 inputDirection = Vector3.zero;
        
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            inputDirection += Vector3.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            inputDirection += Vector3.back;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            inputDirection += Vector3.left;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            inputDirection += Vector3.right;
            
        if (inputDirection.magnitude > 0.1f)
        {
            windDirection = inputDirection.normalized;
        }
        
        if (Input.GetKey(KeyCode.Q))
            windStrength = Mathf.Max(0, windStrength - 2f * Time.deltaTime);
        if (Input.GetKey(KeyCode.E))
            windStrength += 2f * Time.deltaTime;
            
        if (Input.GetKeyDown(KeyCode.Space))
            enableWind = !enableWind;
    }

    private void Update()
    {
        HandleWindControls();
    }
    
    private void OnGUI()
    {
        if (!enableWind) return;
        
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        
        int yOffset = 10;
        
        GUI.Label(new Rect(10, yOffset, 500, 30), "WASD/Arrows: Change wind direction", style);
        yOffset += 20;
        GUI.Label(new Rect(10, yOffset, 500, 30), "Q/E: Decrease/Increase wind strength", style);
        yOffset += 20;
        GUI.Label(new Rect(10, yOffset, 500, 30), "Space: Toggle wind", style);
        yOffset += 20;
        GUI.Label(new Rect(10, yOffset, 500, 30), $"Wind: {(enableWind ? "ON" : "OFF")} | Strength: {windStrength:F1}", style);
    }

    public void FixedUpdate()
    {
        ComputeMovement();
    }

    // ==================== TODO 5: Implement Physics Loop ====================
    //
    // This is the heart of your cloth simulation. The physics update happens
    // in three phases, each requiring a nested loop over all particles.
    //
    // Each phase follows the same loop pattern:
    //   for i in [0, xParticles), for j in [0, yParticles):
    //     - Skip fixed particles using checkFixedPoint(i, j)
    //     - Access particle at: particles[i * xParticles + j]
    //
    // =========================================================================
    public void ComputeMovement()
    {
        // =====================================================================
        // PHASE 1: FORCE ACCUMULATION
        // =====================================================================
        // For each non-fixed particle, sum up all forces acting on it:
        //   - Spring forces (use p.GetForces())
        //   - Global forces like gravity and drag (loop through _globalForces)
        //   - Wind forces if enabled (use CalculateParticleNormal and GetWindAtPoint)
        // Add the total to p.forceAccumulator
        
        // YOUR CODE HERE - Phase 1
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                if (!checkFixedPoint(i, j))
                {
                    Particle p = particles[i * xParticles + j];
                    Vector3 forces = p.GetForces();
                    foreach (IForce f in _globalForces)
                    {
                        forces += f.GetForce(p);
                    }
                    if (enableWind)
                    {
                        forces += GetWindAtPoint(p.Position, CalculateParticleNormal(i, j));
                    }
                    p.forceAccumulator = forces;
                }   
            }
        }
        
        // =====================================================================
        // PHASE 2: VERLET INTEGRATION + COLLISIONS + CONSTRAINTS
        // =====================================================================
        // For each non-fixed particle:
        //   1. Compute acceleration from accumulated forces (F = ma)
        //   2. Clear the force accumulator for next frame
        //   3. Apply Verlet integration to compute new position:
        //        newPos = 2*current - last + accel*dt²
        //      IMPORTANT: Save lastPosition BEFORE updating Position!
        //   4. Update velocity for next frame's drag calculation
        //   5. Handle collisions with HandleCollisions(p)
        //   6. Calculate constraints with p.CalculateDynamicInverseConstraint()
        
        // YOUR CODE HERE - Phase 2
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                if (!checkFixedPoint(i, j))
                {
                    Particle p = particles[i * xParticles + j];
                    Vector3 acceleration = p.forceAccumulator / p.Mass;
                    p.forceAccumulator = Vector3.zero;
                    Vector3 temp = p.lastPosition;
                    p.lastPosition = p.Position;
                    p.Position = 2 * p.Position - temp + acceleration * Mathf.Pow(Time.deltaTime, 2);
                    p.Velocity = (p.Position - p.lastPosition) / Time.deltaTime;
                    HandleCollisions(p);
                    p.CalculateDynamicInverseConstraint();
                }   
            }
        }
        
        // =====================================================================
        // PHASE 3: APPLY CONSTRAINTS + UPDATE MESH
        // =====================================================================
        // For each non-fixed particle:
        //   1. Apply constraint corrections with p.ApplyDynamicInverseConstraint()
        //   2. Copy particle position to mesh vertices array
        //      (Remember: mesh is double-sided, so update both front and back)
        //
        // After the particle loop, transform all vertices to local space
        // using _transform.InverseTransformPoint()
        
        // YOUR CODE HERE - Phase 3
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                if (!checkFixedPoint(i, j))
                {
                    Particle p = particles[i * xParticles + j];
                    p.ApplyDynamicInverseConstraint();
                    vertices[i * xParticles + j] = p.Position;
                    vertices[i * xParticles + j + particles.Count] = p.Position;
                }   
            }
        }
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = _transform.InverseTransformPoint(vertices[i]);
        }
        
        // Update mesh (provided)
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
}