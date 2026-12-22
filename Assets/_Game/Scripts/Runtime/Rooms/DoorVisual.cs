using UnityEngine;

namespace Game.Rooms
{
    /// <summary>
    /// Lives on a door's <c>Visual</c>: shows a wall piece when sealed, bars when closed, nothing when open,
    /// plus a coloured frame around a door to the boss room, treasure room or Forge.
    /// </summary>
    public sealed class DoorVisual : MonoBehaviour
    {
        [SerializeField] private Door _door;
        [SerializeField] private GameObject _wallPiece;
        [SerializeField] private GameObject _bars;
        [SerializeField] private GameObject _bossFrame;
        [SerializeField] private GameObject _treasureFrame;
        [SerializeField] private GameObject _forgeFrame;

        private void OnEnable()
        {
            _door.StateChanged += Show;
            Show(_door.State);
        }

        private void OnDisable() => _door.StateChanged -= Show;

        private void Show(Door.DoorState state)
        {
            _wallPiece.SetActive(state == Door.DoorState.Sealed);
            _bars.SetActive(state == Door.DoorState.Closed);
            bool framed = state != Door.DoorState.Sealed;
            ShowFrame(_bossFrame, framed && _door.LeadsTo == Door.DoorLead.Boss);
            ShowFrame(_treasureFrame, framed && _door.LeadsTo == Door.DoorLead.Treasure);
            ShowFrame(_forgeFrame, framed && _door.LeadsTo == Door.DoorLead.Forge);
        }

        private static void ShowFrame(GameObject frame, bool visible)
        {
            if (frame != null)
                frame.SetActive(visible);
        }
    }
}
