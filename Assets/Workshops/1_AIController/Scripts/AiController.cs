using UnityEngine;
using UnityEngine.AI;

namespace YetAnotherCharacterSystem
{
	public class AiController : InputControllerBase
	{
		private NavMeshPath _navPath;

		private Vector3 _currPos = Vector3.zero;
		private Vector3 _moveTarg = Vector3.zero;

		private GameObject _playerObj;
		private GameObject _aiObj;
		
		private CharacterManager _aiCharacter;

		private float _speed = 100.0f;
		private float _tickTimer = 0.0f;
		private int _cornerId = 0;

		protected override void Start()
		{
			base.Start();

			_navPath = new NavMeshPath();

			_playerObj = GameObject.FindWithTag("Player");
			_aiObj = GameObject.FindWithTag("AiCharacter");

			_aiCharacter = _aiObj.GetComponent<CharacterManager>();
			base.ControllingCharacter = _aiCharacter;

			GetPath();
		}

        protected override void TransferInputsToCharacter()
		{
			_currPos = _aiObj.transform.position;
			
			Tick();

			// Check if near target
			if(Vector3.Distance(_currPos, _moveTarg) <= 1.0f)
			{
				// Increment target corner id if possible
				if(_cornerId + 1 < _navPath.corners.Length)
					_cornerId++;
				else {
					//_cornerId = _navPath.corners.Length;
				}
			}

			_moveTarg = _navPath.corners[_cornerId];
			
			Vector3 dir = GetMoveDirection(_currPos, _moveTarg);
			_characterLookInput = dir;
			
			// Don't move if too close to player
			if(Vector3.Distance(_currPos, _playerObj.transform.position) < 2.0f)
				dir = Vector3.zero;

			_characterMoveInput = (dir * _speed * Time.deltaTime);

			base.TransferInputsToCharacter();
		}

		private void Tick()
		{
			// Decrement timer
			if(_tickTimer > 0.0f)
			{
				_tickTimer -= Time.deltaTime;
				return;
			} 
			
			// If timer falls bellow 0 do stuff 
			GetPath();

			// Reset timer back to one second
			_tickTimer = 1.0f;	
		}

		private Vector3 GetMoveDirection(Vector3 source, Vector3 dest) 
		{
			return (dest - source).normalized;
		}

		private void GetPath()
		{
			NavMesh.CalculatePath(_currPos, _playerObj.transform.position, 1, _navPath);
			
			if(_navPath.corners.Length > 1) {
				_cornerId = 1;
				_moveTarg = _navPath.corners[_cornerId];
			}
		}
	}
}
