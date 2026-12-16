using System.Collections.Generic;
using UnityEngine;

namespace MazeEscapeAI
{
    public sealed class MazeEscapeAgentContext : MonoBehaviour
    {
        public Transform VisiblePlayer { get; set; }

        public Transform VisibleSword { get; set; }

        public Transform VisibleChest { get; set; }

        public List<MazeEscapeDirection> AvailableDirections { get; } = new();

        public void ClearPerception()
        {
            VisiblePlayer = null;
            VisibleSword = null;
            VisibleChest = null;
        }
    }
}
