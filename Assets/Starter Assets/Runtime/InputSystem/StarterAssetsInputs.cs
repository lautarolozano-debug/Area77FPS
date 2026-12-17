using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    public class StarterAssetsInputs : MonoBehaviour
    {
        [Header("Character Input Values")]
        public Vector2 move;
        public Vector2 look;
        public bool jump;
        public bool sprint;

        [Header("Movement Settings")]
        public bool analogMovement;
        public bool lookFromTouch;

        [Header("Mouse Cursor Settings")]
        public bool cursorLocked = true;
        public bool cursorInputForLook = true;

        [Header("Shooting Settings")]
        public GameObject projectilePrefab;
        public Transform projectileSpawnPoint;
        public float projectileForce = 20f;
        public float shootCooldown = 0.5f; // Tiempo en segundos entre disparos

        [Header("Shooting Audio")]
        public AudioSource shootAudioSource;
        public AudioClip shootClip;

        private float nextShootTime = 0f;

#if ENABLE_INPUT_SYSTEM
        public void OnMove(InputValue value)
        {
            MoveInput(value.Get<Vector2>());
        }

        public void OnLook(InputValue value)
        {
            if (cursorInputForLook)
            {
                lookFromTouch = false;
                LookInput(value.Get<Vector2>());
            }
        }

        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed);
        }

        public void OnShoot(InputValue value)
        {
            // Si el juego está pausado o en Game Over, no dispara
            if (Time.timeScale == 0f) return;

            // value.isPressed evita que dispare también al soltar el clic
            if (value.isPressed && Time.time >= nextShootTime)
            {
                nextShootTime = Time.time + shootCooldown;
                Shoot();
            }
        }

        private void Shoot()
        {
            if (projectilePrefab != null && projectileSpawnPoint != null)
            {
                GameObject newprojectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
                newprojectile.GetComponent<Rigidbody>().AddForce(projectileSpawnPoint.up * projectileForce, ForceMode.Impulse);
                Destroy(newprojectile, 5f);
            }

            // Reproduce el sonido de disparo sin cortar otros sonidos
            if (shootAudioSource != null && shootClip != null)
            {
                shootAudioSource.PlayOneShot(shootClip);
            }
        }

        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed);
        }
#endif

        public void MoveInput(Vector2 newMoveDirection)
        {
            move = newMoveDirection;
        }

        public void LookInput(Vector2 newLookDirection)
        {
            look = newLookDirection;
        }

        public void JumpInput(bool newJumpState)
        {
            jump = newJumpState;
        }

        public void SprintInput(bool newSprintState)
        {
            sprint = newSprintState;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SetCursorState(cursorLocked);
        }

        private void SetCursorState(bool newState)
        {
            Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
        }
    }
}