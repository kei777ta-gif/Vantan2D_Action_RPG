using UnityEngine;

<<<<<<< HEAD
namespace Vantan2D.RPG
=======
namespace Vantan2d.ActionRPG
>>>>>>> feature/enemy
{
    public class Enemy : MonoBehaviour
    {
        public float _hp;

        public float _power;

<<<<<<< HEAD
        bool _isPaused;

        Vector3 _initPosition;

        float _angle;

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            _isPaused = false;
        }
        void Start()
        {
            _initPosition = transform.position;
            _angle = 0f;
=======

        void Start()
        {

>>>>>>> feature/enemy
        }

        void Update()
        {
<<<<<<< HEAD
            if (_isPaused)
            {
                return;
            }

            _angle += Time.deltaTime * 1.5f;
            var x = _initPosition.x + Mathf.Cos(_angle) * 2f;
            var y = _initPosition.y + Mathf.Sin(_angle) * 2f;
            transform.position = new Vector3(x, y, _initPosition.z);
        }
    }
}
=======

        }
    }
}
>>>>>>> feature/enemy
