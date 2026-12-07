using BerkeAdam.ModularFirstPersonController;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace BerkeAdam.ModularFirstPersonController
{
    public class SurfaceDetector : MonoBehaviour
    {
        [System.Serializable]
        public class Settings
        {
            [Header("Surface Settings")]
            public string name;
            public LayerMask surfaceLayerMask;
            public AudioClip WalkClipSound;

            [Header("Movement Setting")]
            public float walkSpeed;

            [Header("Jump Setting")]
            public float jumpForce;

            [Header("Head Bobbing Settings")]
            public float bobSpeed_;
            public float bobAmount_;
        }

        [SerializeField] private List<Settings> settings = new List<Settings>();
        private Settings currentSurfaceSettings;

        private PlayerMovement playerMovement;
        private float originalWalkSpeed;

        private PlayerJump playerjump;
        private float originalJumpForce;

        private HeadBobbing headBobbing;
        private float originalBobSpeed;
        private float originalBobAmount;

        private PlayerAudio playerAudio;
        private AudioClip originalClip;

        private RaycastHit hit;
        private bool isGrounded_;
        private float rayDistance;
        private GroundCheck groundCheck;

        void Awake()
        {
            playerMovement = GetComponent<PlayerMovement>();
            originalWalkSpeed = playerMovement != null ? playerMovement.speed : 0f;
            originalClip = playerAudio != null ? playerAudio.footstepClip : null;

            playerjump = GetComponent<PlayerJump>();
            originalJumpForce = playerjump != null ? playerjump.force : 0f;

            headBobbing = GetComponentsInChildren<HeadBobbing>(true)[0];
            originalBobAmount = headBobbing != null ? headBobbing.bobAmount : 0f;
            originalBobSpeed = headBobbing != null ? headBobbing.bobSpeed : 0f;

            groundCheck = GetComponent<GroundCheck>();

            if (playerMovement == null)
                Debug.LogError("PlayerMovement script is not assigned in SurfaceDetector script");

            foreach (var setting in settings)
            {
                if (setting.surfaceLayerMask == 0) // eğer layer mask atanmamışsa
                    Debug.LogError($"Surface layer mask is not assigned for surface '{setting.name}' in SurfaceDetector script");
            }
        }

        void Update()
        {
            if (playerMovement == null) // Eğer playerMovement null ise, Update fonksiyonundan çık
                return;

            Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;

            bool isGrounded = Physics.Raycast(rayOrigin, Vector3.down, out hit, 1.5f);

            Settings matchedSettings = null; // bu değişkeni, eşleşen ayarları tutmak için kullanacağız

            if (isGrounded)
            {
                for (int i = 0; i < settings.Count; i++)
                {
                    if ((settings[i].surfaceLayerMask.value & (1 << hit.collider.gameObject.layer)) != 0) // LayerMask kontrolü
                    {
                        matchedSettings = settings[i];
                        break;
                    }
                }
            }

            if (matchedSettings != null) // Eğer eşleşen bir ayar bulunduysa, playerMovement ve headBobbing ayarlarını güncelle
            {
                currentSurfaceSettings = matchedSettings;
                playerMovement.speed = matchedSettings.walkSpeed;

                if (playerjump != null)
                {
                    playerjump.force = matchedSettings.jumpForce;
                }

                if (groundCheck != null)
                {
                    groundCheck.layerMask |= matchedSettings.surfaceLayerMask;
                }

                if (playerAudio != null)
                {
                    playerAudio.footstepClip = matchedSettings.WalkClipSound;
                }
                
                if (headBobbing != null)
                {
                    headBobbing.bobSpeed = matchedSettings.bobSpeed_;
                    headBobbing.bobAmount = matchedSettings.bobAmount_;
                }
            }

            else // Eğer eşleşen bir ayar bulunamadıysa, varsayılan ayarlara geri dön
            {
                currentSurfaceSettings = null;
                playerMovement.speed = originalWalkSpeed;

                if (playerjump != null)
                {
                    playerjump.force = originalJumpForce;
                }

                if (playerAudio != null)
                {
                    playerAudio.footstepClip = originalClip;
                }

                if (headBobbing != null)
                {
                    headBobbing.bobSpeed = originalBobSpeed;
                    headBobbing.bobAmount = originalBobAmount;
                }
            }
        }
    }
}

