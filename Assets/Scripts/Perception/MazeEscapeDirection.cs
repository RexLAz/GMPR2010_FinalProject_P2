using UnityEngine;

namespace MazeEscapeAI
{
    public enum MazeEscapeDirection
    {
        None,
        North,
        East,
        South,
        West
    }

    public static class MazeEscapeDirectionExtensions
    {
        public static Vector3 ToVector(this MazeEscapeDirection direction)
        {
            switch (direction)
            {
                case MazeEscapeDirection.North:
                    return Vector3.forward;

                case MazeEscapeDirection.East:
                    return Vector3.right;

                case MazeEscapeDirection.South:
                    return Vector3.back;

                case MazeEscapeDirection.West:
                    return Vector3.left;

                default:
                    return Vector3.zero;
            }
        }

        public static MazeEscapeDirection Opposite(this MazeEscapeDirection direction)
        {
            switch (direction)
            {
                case MazeEscapeDirection.North:
                    return MazeEscapeDirection.South;

                case MazeEscapeDirection.East:
                    return MazeEscapeDirection.West;

                case MazeEscapeDirection.South:
                    return MazeEscapeDirection.North;

                case MazeEscapeDirection.West:
                    return MazeEscapeDirection.East;

                default:
                    return MazeEscapeDirection.None;
            }
        }
    }
}
