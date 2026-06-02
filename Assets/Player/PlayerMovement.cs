using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : NetworkBehaviour
    {
        private CharacterController _controller;

        private GameInputs _controlInputs;
        private Vector2 _moveInput;
        private Rigidbody2D _rb;

        public float speed = 5f;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _controlInputs = new GameInputs();

        }

        public void OnEnable()
        {
            _controlInputs.Player.Enable();
        }

        private void OnDisable()
        {
            _controlInputs.Player.Disable();
        }

        private void Update()
        {
            if (IsOwner)
            {
                _moveInput = _controlInputs.Player.Movment.ReadValue<Vector2>();
                MovePlayer();
            }
        }

        private void MovePlayer()
        {
            Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
            _controller.Move(moveDirection * speed * Time.deltaTime);
        }
    }
}