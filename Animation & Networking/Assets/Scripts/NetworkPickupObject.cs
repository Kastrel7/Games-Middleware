using System;
using Unity.Netcode;
using UnityEngine;

public class NetworkPickupObject : NetworkBehaviour
{
    private NetworkVariable<bool> isHeld = new NetworkVariable<bool>(false);
    private NetworkVariable<ulong> holderClientId = new NetworkVariable<ulong>(0);

    private Rigidbody rb;
    private Collider col;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = rb.GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isHeld.Value)
        {
            if (RobotController.players.TryGetValue(holderClientId.Value, out var player))
            {
                Transform hand = player.hand;

                rb.isKinematic = true;
                col.enabled = false;
                transform.position = hand.position;
                transform.rotation = hand.rotation;
            }
        }
        else
        {
            col.enabled = true;
            rb.isKinematic = false;
        }
    }

    public void TryPickup(ulong clientId)
    {
        if (!IsServer) return;

        if (!isHeld.Value)
        {
            isHeld.Value = true;
            holderClientId.Value = clientId;
        }
    }

    public void TryDrop(ulong clientId)
    {
        if (!IsServer) return;

        if (isHeld.Value && holderClientId.Value == clientId)
        {
            isHeld.Value = false;
            holderClientId.Value = 0;
        }
    }
}
