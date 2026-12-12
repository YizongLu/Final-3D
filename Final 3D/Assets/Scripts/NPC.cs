using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;
    [SerializeField] private AudioSource _explosionAudio;
    [SerializeField] private GameController _gameController;
    private Transform _playerTransform;
    private bool _wasCaptured=false;
    private bool _wasEjected=false;
    private bool _hasExploded=false;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        GameObject _player = GameObject.FindWithTag("Player");
        if (_player != null)
        {
            _playerTransform=_player.transform;
        }
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_gameController.IsGameEnabled()&&_navAgent.enabled==true&&Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance)
        {
            // Use the GetPositionAwayFromPlayer() method to set this object's
            //      NavMeshAgent destination.
            // If used properly, this will make the NPC run away from the player.

            _navAgent.SetDestination(GetPositionAwayFromPlayer());
        }

        _animator.SetBool("running", _navAgent.velocity.magnitude > 0.0f);
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private Vector3 GetPositionAwayFromPlayer()
    {
        Vector3 awayFromPlayer = transform.position +
            (transform.position - _playerTransform.position).normalized * _runDistance;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(awayFromPlayer, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }
    
    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void PickUp ()
    {
        _wasCaptured = true;
        _navAgent.enabled = false;
        _wasEjected=false;
        enabled = false;
        _animator.SetBool("trapped", true);
    }

    // ------------------------------------------------------------------------
    // Add a built-in Unity method to detect COLLISIONS.
    // IF this NPC was previously captured in the Katamari,
    //      then when it collides with something,
    //      it should explode.
    private void OnCollisionEnter(Collision collision)
    {
        if (_wasCaptured && _wasEjected && !_hasExploded)
        {
            if (collision.gameObject.CompareTag("Items"))
            {
                return ;
            }
            _hasExploded=true;
            GameObject explosion = Instantiate(_explosionVFX,transform.position,Quaternion.identity);
            Destroy(explosion,5.0f);
            
            AudioSource _audio=Instantiate(_explosionAudio,transform.position,Quaternion.identity);
            _audio.Play();
            Destroy(gameObject);
        }
    }
    public bool WasCaptured()
    {
        return _wasCaptured;
    }

    public void Eject()
    {
        if (_wasCaptured)
        {
            _wasEjected=true;
        }
    }
}
