using KinematicCharacterController;
using System.Collections.Generic;
using UnityEngine;

namespace YetAnotherCharacterSystem
{
    [RequireComponent(typeof(KinematicCharacterMotor))]
    public abstract class CharacterMotorControllerBase : MonoBehaviour, ICharacterController
    {
        public KinematicCharacterMotor CharacterMotor { get; private set; }
        public List<Collider> IgnoredColliders = new List<Collider>();

        protected Vector3 _internalVelocity = Vector3.zero;

        private void Awake()
        {
            Initialize();
        }

        protected virtual void Initialize()
        {
            CharacterMotor = GetComponent<KinematicCharacterMotor>();

            // Assign the characterController to the motor
            CharacterMotor.CharacterController = this;
        }

        public abstract void ReceiveCharacterInputs(Vector3 moveInput, Vector3 lookInput, bool jumpInput);

        public virtual void AddVelocity(Vector3 velocity)
        {
            _internalVelocity += velocity;
        }

        public abstract void BeforeCharacterUpdate(float deltaTime);

        public abstract void UpdateRotation(ref Quaternion currentRotation, float deltaTime);

        public abstract void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime);

        public abstract void AfterCharacterUpdate(float deltaTime);

        // Here is a good example of why we are using abstraction
        // I don't think that always exposing PostGroundingUpdate is a good idea for the character controller. Its access could be hidden.
        // Virtual CAN be overriden by a child class, but doesn't have to. Abstract HAS TO be overriden by the child class.
        // As such, the abstracted methods accessible here are OnStableGroundEnter and OnStableGroundExit only.
        public virtual void PostGroundingUpdate(float deltaTime)
        {
            // Handle landing and leaving ground
            if (CharacterMotor.GroundingStatus.IsStableOnGround && !CharacterMotor.LastGroundingStatus.IsStableOnGround)
            {
                OnStableGroundEnter();
            }
            else if (!CharacterMotor.GroundingStatus.IsStableOnGround && CharacterMotor.LastGroundingStatus.IsStableOnGround)
            {
                OnStableGroundExit();
            }
        }
        protected abstract void OnStableGroundEnter();
        protected abstract void OnStableGroundExit();

        public virtual void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
        {
        }

        public virtual void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
        {
        }

        public virtual void OnDiscreteCollisionDetected(Collider hitCollider)
        {
        }

        public virtual bool IsColliderValidForCollisions(Collider coll)
        {
            if (IgnoredColliders.Count == 0)
            {
                return true;
            }

            if (IgnoredColliders.Contains(coll))
            {
                return false;
            }

            return true;
        }

        public virtual void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
        {
        }
    }
}