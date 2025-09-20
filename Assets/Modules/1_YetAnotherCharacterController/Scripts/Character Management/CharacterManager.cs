using KinematicCharacterController;
using Unity.Cinemachine;
using UnityEngine;

namespace YetAnotherCharacterSystem
{
    [RequireComponent(typeof(CharacterMotorControllerBase))]
    public class CharacterManager : MonoBehaviour
    {
        public Transform CameraFollowTarget;
        public Transform CameraLookAtTarget;

        private InputControllerBase _inputController;
        public CharacterMotorControllerBase CharacterController { get; private set; }

        public bool IsControlled { get; private set; }

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            CharacterController = GetComponent<CharacterMotorControllerBase>();
        }

        // Transfer inputs onto the character controller directly
        public void SetCharacterInputs(Vector3 moveInput, Vector3 lookInput, bool jumpInput)
        {
            if (CharacterController == null) return;

            CharacterController.ReceiveCharacterInputs(moveInput, lookInput, jumpInput);
        }

        public void GetControlled(InputControllerBase inputController)
        {
            _inputController = inputController;
            IsControlled = true;
        }

        public void StopControlling()
        {
            _inputController = null;
            IsControlled = false;
        }
    }
}