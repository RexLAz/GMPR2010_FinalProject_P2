using UnityEngine;

namespace MazeEscapeAI
{
    [RequireComponent(typeof(MazeEscapeAgentContext))]
    public sealed class MazeEscapePerceptionSensor : MonoBehaviour
    {
        #region Inspector Variables

        [SerializeField]
        private float perceptionRadius = 7f;

        [SerializeField]
        private float eyeHeight = 0.45f;

        [SerializeField]
        private float movementDetectionDistance = 0.62f;

        [SerializeField]
        private float movementSensorRadius = 0.28f;

        [SerializeField]
        private float movementSensorHeight = 0.25f;

        [SerializeField]
        private LayerMask detectedObjectMask;

        [SerializeField]
        private LayerMask visionObstructionMask;

        [SerializeField]
        private LayerMask movementBlockMask;

        #endregion

        #region Private Variables

        private MazeEscapeAgentContext context;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            context = GetComponent<MazeEscapeAgentContext>();
        }

        private void Update()
        {
            BuildContext();
        }

        #endregion

        #region Private Methods

        private void BuildContext()
        {
            context.ClearPerception();
            context.AvailableDirections.Clear();

            DetectVisibleObjects();

            AddAvailableDirection(MazeEscapeDirection.North);
            AddAvailableDirection(MazeEscapeDirection.East);
            AddAvailableDirection(MazeEscapeDirection.South);
            AddAvailableDirection(MazeEscapeDirection.West);
        }

        private void AddAvailableDirection(MazeEscapeDirection direction)
        {
            if (IsDirectionAvailable(direction.ToVector()))
            {
                context.AvailableDirections.Add(direction);
            }
        }

        private void DetectVisibleObjects()
        {

            Collider[] detectedColliders = Physics.OverlapSphere(
                transform.position,
                perceptionRadius,
                detectedObjectMask);

            foreach (Collider detectedCollider in detectedColliders)
            {
                Transform detectedObject = GetDetectedObject(detectedCollider);

                if (detectedObject != null)
                {
                    if (HasLineOfSight(detectedObject))
                    {
                        if (detectedObject.CompareTag("Player"))
                        {
                            context.VisiblePlayer = detectedObject;
                        }
                        else if (detectedObject.CompareTag("Sword"))
                        {
                            context.VisibleSword = detectedObject;
                        }
                        else if (detectedObject.CompareTag("Chest"))
                        {
                            context.VisibleChest = detectedObject;
                        }
                    }
                }
            }
        }

        private Transform GetDetectedObject(Collider detectedCollider)
        {
            Transform detectedObject = detectedCollider.transform.root;

            if (detectedObject.CompareTag("Player")
                || detectedObject.CompareTag("Sword")
                || detectedObject.CompareTag("Chest"))
            {
                return detectedObject;
            }

            return null;
        }

        private bool HasLineOfSight(Transform detectedObject)
        {

            Vector3 origin =
                transform.position + Vector3.up * eyeHeight;

            Vector3 target =
                detectedObject.position + Vector3.up * eyeHeight;

            Vector3 direction = target - origin;

            if (Physics.Raycast(
                origin,
                direction.normalized,
                direction.magnitude,
                visionObstructionMask))
            {
                return false;
            }

            return true;
        }

        private bool IsDirectionAvailable(Vector3 direction)
        {

            Vector3 origin =
                transform.position + Vector3.up * movementSensorHeight;

            RaycastHit hit;

            if (Physics.SphereCast(
                origin,
                movementSensorRadius,
                direction,
                out hit,
                movementDetectionDistance,
                movementBlockMask))
            {
                return false;
            }

            return true;
        }

        #endregion
    }
}