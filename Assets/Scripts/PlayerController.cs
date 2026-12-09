using System.Reflection.Metadata.Ecma335;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{
    Vector2 moveAmout;
    CharacterController characterControlller;
    void Awake()
    {
        characterControlller = GetComponent<CharacterController>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveAmout = context.ReadValue<Vector2>();
    }

    void Update()
    {
        if (!IsOwner) return;

        Vector3 direction = new Vector3(moveAmout.x, 0f, moveAmout.y);
        characterControlller.Move(direction * 5f * Time.deltaTime);
    }
}
