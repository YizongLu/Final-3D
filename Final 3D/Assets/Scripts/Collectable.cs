using System;
using System.IO.Pipes;
using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common, Uncommon, Rare
}
public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    [SerializeField] private Rarity _rarity;
    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;
    private bool _isCollected = false;

    private float _flyUpSpeed=5.0f;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _gameController = FindFirstObjectByType<GameController>();
        _rigidbody=GetComponent<Rigidbody>();
        _colliders=GetComponents<Collider>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect (Transform _sphereTransform)
    {
        // Set the new parent and position of the Collectable.
        // Disable all of this object's colliders.
        if (_isCollected)
        {
            return ;
        }
        _isCollected=true;
        transform.SetParent(_sphereTransform);

        foreach(Collider collider in _colliders)
        {
            collider.enabled=false;
        }

        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;

        // Tell the GameController that we collected this item.
        _gameController.CollectItem(_rarity);
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (Vector3 dropPosition)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //  and give it a new position ABOVE the Katamari sphere.

        if (!_isCollected)
        {
            return ;
        }
        _isCollected=false;
        transform.SetParent(null);

        transform.position=dropPosition;

        NPC npc = GetComponent<NPC>();
        if (npc != null)
        {
            npc.Eject();
        }

        // Enable all of this object's colliders.
        foreach(Collider collider in _colliders)
        {
            collider.enabled=true;
        }

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.AddForce(Vector3.up*_flyUpSpeed,ForceMode.Impulse);

        // Tell the UI that we removed this item.
        _gameController.RemoveItem(_rarity);
    }
}