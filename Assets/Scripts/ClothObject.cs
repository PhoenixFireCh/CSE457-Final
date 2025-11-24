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
 * - Overextension Constraint: Prevents springs from stretching too far (cloth isn't rubber!)
 * 
 * TODO Overview:
 *  - Define spring connection offsets
 *  - Set up spring forces for each particle
 *  - Implement fixed point detection
 *  - Calculate rest length for springs
 *  - Implement spring force (Hooke's Law)
 *  - Implement overextension constraint
 *  - Structure the main physics loop
 *  - Implement Verlet integration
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
        
        // TODO: Calculate and store the rest length of the spring in _restDest
        // This should be the initial distance between p1 and p2
        _restDist = 0; // YOUR CODE HERE
    }

    public Vector3 GetForce()
    {
        // TODO: Implement Hooke's Law for spring force
        // Formula: F = k * (currentDistance - restDistance)
        // Note: The force should be applied in the direction from p1 to p2.
        //
        // Steps:
        // 1. Calculate the current distance between _p2 and _p1
        // 2. Get the unit direction vector from _p1 to _p2
        // 3. Calculate the spring force magnitude using Hooke's Law
        // 4. Return the force vector (magnitude * direction)
        //
        // Hint: Use Vector3.Distance() and Vector3.Normalize()
        
        // YOUR CODE HERE
        
        return Vector3.zero; // Placeholder - replace this
    }

    public void CalculateDynamicInverseConstraint()
    {
        if (_dynamicInverseConstraint)
        {
            // TODO: Implement the overextension constraint
            // This prevents springs from stretching beyond a given critical ratio
            //
            // Steps:
            // 1. Calculate current distance between particles
            // 2. Check if (distance - _restDist) / _restDist > _criticalDisplacementRatio
            // 3. If overextended, calculate how much to move particles:
            //    - If _p2 is fixed: move _p1 the full distance toward _p2
            //    - If neither fixed: split the correction equally between both
            //    - If _p1 is fixed: don't move anything (not a case we handle)
            // 4. Add and accumulate the correction to _p1.inverseConstraintAccumulator accordingly
            //
            // Important: The target distance should be _restDist * (1 + _criticalDisplacementRatio)
            // Important: Only _p1 should be moved (or both equally), never _p2 alone
            //
            // Hint: If _p2 is fixed, you should calculate newPos for _p1
            // Hint: If neither fixed, each moves half the excess distance toward the other
            
            Vector3 amountToMove = Vector3.zero;
            
            // YOUR CODE HERE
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

    private bool checkFixedPoint(int x, int y)
    {
        // TODO: Implement logic to determine if particle at (x,y) should be fixed
        // A fixed particle doesn't move during simulation (like pinning cloth to a wall)
        //
        // You need to handle three cases based on the boolean flags:
        // 
        // Case 1 - fourCornersFixed (when true):
        //   Fix all 4 corners of the cloth:
        //   - Top-left: (0, 0)
        //   - Top-right: (0, yParticles-1)
        //   - Bottom-left: (xParticles-1, 0)
        //   - Bottom-right: (xParticles-1, yParticles-1)
        //
        // Case 2 - threeCornersFixed (when true):
        //   Fix 3 corners, leaving bottom-right free:
        //   - Top-left: (0, 0)
        //   - Top-right: (0, yParticles-1)
        //   - Bottom-left: (xParticles-1, 0)
        //
        // Case 3 - twoCornersFixed (when true):
        //   Fix only the left edge corners:
        //   - Top-left: (0, 0)
        //   - Top-right: (0, yParticles-1)
        //
        // Hint: Only one of these flags will be true at a time for a given scene
        // Hint: Use if statements to check x and y coordinates
        
        // YOUR CODE HERE
        
        return false;
    }

    private void generateParticles()
    {
        GetComponent<MeshFilter>().mesh = mesh = new Mesh();
        GetComponent<MeshCollider>().sharedMesh = mesh;

        mesh.name = "Procedural Grid";

        // TODO: Define the offset arrays for the three types of spring connections
        // Each offset is represented as {i_offset, j_offset} from the current particle at (i,j)
        //
        // Structural springs: Connect to horizontal & vertical neighbors (4 connections)
        //   - Should connect to: left, right, up, down
        //   - Example: {-1, 0} means one particle to the left
        //
        // Shear springs: Connect to diagonal neighbors (4 connections)  
        //   - Should connect to: upper-left, upper-right, lower-left, lower-right
        //
        // Flexion springs: Connect to next-nearest neighbors (4 connections)
        //   - Should connect to: 2 left, 2 right, 2 up, 2 down
        //   - These help prevent excessive bending
        //
        // Hint: The format is int[,] arrayName = { {i_offset1, j_offset1}, {i_offset2, j_offset2}, ... };
        
        int[,] structuralConnections = { /* YOUR CODE HERE */ };
        int[,] shearConnections = { /* YOUR CODE HERE */ };
        int[,] flexionConnections = { /* YOUR CODE HERE */ };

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

        // TODO: Create and assign spring forces for each particle
        // For each particle at position (i, j):
        //   1. Create an empty list to hold SpringForce objects
        //   2. Get reference to the current particle: particles[i * xParticles + j]
        //   3. Check if the current particle is fixed using checkFixedPoint(i, j)
        //   4. For each of the three spring types (structural, shear, flexion):
        //      a. Loop through the connection offsets you've defined
        //      b. Calculate neighbor position: offset_i = i + offset, offset_j = j + offset
        //      c. Check if neighbor is within bounds (0 <= offset_i < xParticles, etc.)
        //      d. If out of bounds, skip this connection (use continue)
        //      e. Check if the neighbor particle is fixed
        //      f. Get reference to neighbor particle: particles[offset_i * xParticles + offset_j]
        //      g. Create a new SpringForce with appropriate parameters (see below)
        //      h. Add the SpringForce to your list
        //   5. Assign the completed list to the particle using SetForces()
        //
        // SpringForce constructor parameters:
        //   new SpringForce(springConstant, p1, p2, p1Fixed, p2Fixed, useDynamicConstraint, criticalDisplacementRatio)
        //   
        //   - springConstant: use structuralConstant, shearConstant, or flexionConstant
        //   - p1: current particle
        //   - p2: neighbor particle
        //   - p1Fixed: whether current particle is fixed
        //   - p2Fixed: whether neighbor particle is fixed
        //   - useDynamicConstraint: true for STRUCTURAL springs ONLY, false for others
        //   - criticalDisplacementRatio: pass the member variable criticalDisplacementRatio
        //
        // Hint: You'll need three separate loops (or one loop with three sections) for the three spring types
        // Hint: The particle at (i,j) is stored at index [i * xParticles + j] in the particles list
        // Hint: Make sure to check array bounds before accessing particles
        
        for (int i = 0; i < xParticles; i++)
        {
            for (int j = 0; j < yParticles; j++)
            {
                // YOUR CODE HERE
            }
        }
    }

    private void HandleCollisions(Particle p)
    {
        if (!enableCollisions || colliders == null) return;
        
        foreach (var collider in colliders)
        {
            Vector3 correctedPos;
            Vector3 normal;
            
            if (collider.CheckCollision(p.Position, out correctedPos, out normal))
            {
                p.Position = correctedPos;
                Vector3 velocity = (p.Position - p.lastPosition) / Time.deltaTime;
                float normalVelocity = Vector3.Dot(velocity, normal);
                Vector3 tangentialVelocity = velocity - normal * normalVelocity;
                normalVelocity = -normalVelocity * collider.restitution;
                tangentialVelocity *= collider.friction;
                velocity = normal * normalVelocity + tangentialVelocity;
                p.lastPosition = p.Position - velocity * Time.deltaTime;
            }
        }
    }
    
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

    public void ComputeMovement()
    {
        // TODO: Implement the complete physics update loop
        // This is the heart of your cloth simulation. It should happen in three phases:
        //
        // ============================================================================
        // PART 1: FORCE ACCUMULATION
        // ============================================================================
        // For each particle in the grid (nested loop over i: 0 to xParticles, j: 0 to yParticles):
        //   - Skip if particle is fixed (use checkFixedPoint(i, j))
        //   - Get reference to particle: particles[i * xParticles + j]
        //   - Calculate spring forces: call p.GetForces()
        //   - Add global forces (gravity, drag):
        //       * Set p.Velocity (needed for drag calculation)
        //       * For each force in _globalForces list, call force.GetForce(p)
        //   - (Optional) Add wind forces if enabled:
        //       * Calculate particle normal: CalculateParticleNormal(i, j)
        //       * Get wind at particle: GetWindAtPoint(p.Position, normal)
        //       * Multiply by mass: windForce * p.Mass
        //   - Accumulate all forces: p.forceAccumulator += totalForces
        //
        // ============================================================================
        // PART 2: INTEGRATION, COLLISION, AND CONSTRAINT CALCULATION
        // ============================================================================
        // For each non-fixed particle:
        //   - Perform Verlet integration (see TODO below)
        //   - Handle collisions: HandleCollisions(p)
        //   - Calculate dynamic inverse constraints: p.CalculateDynamicInverseConstraint()
        //
        // ============================================================================
        // PART 3: CONSTRAINT APPLICATION AND MESH UPDATE
        // ============================================================================
        // For each non-fixed particle:
        //   - Apply accumulated constraint corrections: p.ApplyDynamicInverseConstraint()
        //   - Update mesh vertices from particle position (see below)
        //
        // After all particles are updated:
        //   - Transform vertices from world space to local space
        //   - Update mesh and recalculate normals
        //
        // ============================================================================
        // MESH UPDATE DETAILS:
        // ============================================================================
        // The mesh has double-sided rendering (front and back faces), so there are 2x vertices.
        // For particle at (i,j):
        //   - Front vertex index: i * xParticles + j
        //   - Back vertex index: (xParticles * yParticles) + i * xParticles + j
        // Set both to p.Position
        //
        // After updating all vertices, transform to local space:
        //   for (int i = 0; i < vertices.Length / 2; i++)
        //   {
        //       vertices[i] = _transform.InverseTransformPoint(vertices[i]);
        //       vertices[xParticles * yParticles + i] = vertices[i];
        //   }
        //
        // Hint: You'll need three separate nested loops (one for each part)
        // Hint: Each loop structure is similar: for i, for j, check fixed, get particle
        
        // YOUR CODE HERE
        
        // Update mesh (this part is provided)
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
    
    // TODO: Implement Verlet Integration
    // Verlet integration updates position without explicitly storing velocity.
    // It uses the current position, last position, and acceleration.
    //
    // Formula: newPosition = 2*currentPosition - lastPosition + acceleration*(deltaTime)^2
    //
    // Steps to implement (do this for each particle in part 2):
    //   1. Calculate acceleration from accumulated forces
    //      Formula: acceleration = forceAccumulator / mass
    //   2. Clear the force accumulator for next frame
    //      Set forceAccumulator = Vector3.zero
    //   3. Calculate new position using Verlet formula
    //      newPosition = 2*Position - lastPosition + acceleration*dt*dt
    //      (where dt is Time.deltaTime)
    //   4. Update lastPosition to current Position (BEFORE changing Position!)
    //      lastPosition = Position
    //   5. Update Position to newPosition
    //      Position = newPosition
    //   6. Update velocity for drag calculation next frame
    //      velocity += acceleration * dt
    //      Use: p.SetVelocity(p.GetVelocity() + accel * Time.deltaTime)
    //
    // Important: Steps 4 and 5 order matters! Save lastPosition before updating Position
    //
    // Hint: After this integration, you should call:
    //       - HandleCollisions(p)
    //       - p.CalculateDynamicInverseConstraint()
}