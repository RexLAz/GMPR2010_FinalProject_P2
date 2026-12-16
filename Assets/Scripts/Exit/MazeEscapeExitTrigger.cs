using UnityEngine;

public class MazeEscapeExitTrigger : MonoBehaviour
{
    [SerializeField] private MazeEscapeEvent gameEvent;
    [SerializeField] private MazeEscapeGrid grid;
    [SerializeField] private MazeEscapeCompanion companion;
    [SerializeField] private TextMesh exitLabel;
    private bool hasTriggered;

    private void FixedUpdate()
    {
        if (hasTriggered) return;

        MazeEscapeNode goalNode = grid.NodeAt(transform.position);
        bool playerInside = grid.NodeAt(companion.player.position) == goalNode;
        bool companionInside = grid.NodeAt(companion.transform.position) == goalNode;
        exitLabel.text = playerInside && !companionInside ? "WAIT" : "EXIT";

        if (playerInside && companionInside)
        {
            hasTriggered = true;
            gameEvent.Raise();
        }
    }
}
