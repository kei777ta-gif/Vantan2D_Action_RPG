using UnityEngine;

namespace Vantan2d.ActionRPG
{
    public class DungeonController : MonoBehaviour
    {
        [SerializeField] Camera _camera;

        [SerializeField] Player _player;

        void Update()
        {
            var pos = _player.transform.position;
            _camera.transform.position = new Vector3(pos.x, pos.y, _camera.transform.position.z);
        }


    }
}