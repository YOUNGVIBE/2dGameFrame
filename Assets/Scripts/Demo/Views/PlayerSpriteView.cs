using GameFrame.MVC;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameFrame.Demo
{
    /// <summary>
    /// 2D 角色视图（View 层）：
    /// 1. 监听 PlayerModel 的只读属性与事件，驱动 SpriteRenderer 与 Transform 表现。
    /// 2. 采集玩家输入并转化为 Command 发送给 Controller，不直接修改 Model。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerSpriteView : ViewBase
    {
        [Header("Visual Feedback")]
        [SerializeField] private Color _normalColor = new Color(0.25f, 0.75f, 1f, 1f);
        [SerializeField] private Color _damageColor = new Color(1f, 0.25f, 0.25f, 1f);
        [SerializeField] private Color _healColor = new Color(0.3f, 0.95f, 0.45f, 1f);
        [SerializeField] private Color _deadColor = new Color(0.4f, 0.4f, 0.4f, 0.8f);
        [SerializeField] private float _flashDuration = 0.18f;

        private SpriteRenderer _spriteRenderer;
        private Texture2D _fallbackTexture;
        private Sprite _fallbackSprite;
        private float _flashTimer;
        private bool _isAlive = true;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            EnsureVisibleSprite();
        }

        protected override void OnBind()
        {
            var playerModel = GetModel<PlayerModel>();

            BindProperty(playerModel.Position, OnPositionChanged, invokeImmediately: true);
            BindProperty(playerModel.IsAlive, OnAliveChanged, invokeImmediately: true);

            SubscribeEvent<PlayerDamagedEvent>(OnPlayerDamaged);
            SubscribeEvent<PlayerHealedEvent>(OnPlayerHealed);
            SubscribeEvent<PlayerResetEvent>(OnPlayerReset);
        }

        private void Update()
        {
            if (!IsBound) return;

            UpdateFlashColor(Time.deltaTime);
            HandleInput(Time.deltaTime);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (_fallbackSprite != null)
            {
                Destroy(_fallbackSprite);
                _fallbackSprite = null;
            }

            if (_fallbackTexture != null)
            {
                Destroy(_fallbackTexture);
                _fallbackTexture = null;
            }
        }

        private void OnPositionChanged(Vector2 pos)
        {
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        }

        private void OnAliveChanged(bool isAlive)
        {
            _isAlive = isAlive;
            if (!isAlive)
            {
                _flashTimer = 0f;
                _spriteRenderer.color = _deadColor;
            }
            else if (_flashTimer <= 0f)
            {
                _spriteRenderer.color = _normalColor;
            }
        }

        private void OnPlayerDamaged(PlayerDamagedEvent evt)
        {
            if (!_isAlive) return;
            TriggerFlash(_damageColor);
        }

        private void OnPlayerHealed(PlayerHealedEvent evt)
        {
            if (!_isAlive) return;
            TriggerFlash(_healColor);
        }

        private void OnPlayerReset(PlayerResetEvent evt)
        {
            _flashTimer = 0f;
            _spriteRenderer.color = _normalColor;
        }

        private void TriggerFlash(Color color)
        {
            _spriteRenderer.color = color;
            _flashTimer = _flashDuration;
        }

        private void UpdateFlashColor(float deltaTime)
        {
            if (_flashTimer <= 0f) return;

            _flashTimer -= deltaTime;
            if (_flashTimer <= 0f)
            {
                _spriteRenderer.color = _isAlive ? _normalColor : _deadColor;
            }
        }

        private void HandleInput(float deltaTime)
        {
            Vector2 moveInput = ReadMoveInput();
            if (moveInput.sqrMagnitude > Mathf.Epsilon)
            {
                SendCommand(new MovePlayerCommand(moveInput, deltaTime));
            }

            if (WasDamageKeyPressed())
            {
                SendCommand(new DamagePlayerCommand(20));
            }

            if (WasHealKeyPressed())
            {
                SendCommand(new HealPlayerCommand(15));
            }

            if (WasScoreKeyPressed())
            {
                SendCommand(new AddScoreCommand(10));
            }

            if (WasResetKeyPressed())
            {
                SendCommand<ResetPlayerCommand>();
            }
        }

        private static Vector2 ReadMoveInput()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            return new Vector2(x, y);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#else
            return Vector2.zero;
#endif
        }

        private static bool WasDamageKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.J);
#else
            return false;
#endif
        }

        private static bool WasHealKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.K);
#else
            return false;
#endif
        }

        private static bool WasScoreKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Space);
#else
            return false;
#endif
        }

        private static bool WasResetKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.R);
#else
            return false;
#endif
        }

        private void EnsureVisibleSprite()
        {
            if (_spriteRenderer.sprite != null) return;

            const int size = 64;
            _fallbackTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x < 3 || x >= size - 3 || y < 3 || y >= size - 3;
                    pixels[y * size + x] = isBorder ? new Color(1f, 1f, 1f, 1f) : new Color(0.92f, 0.92f, 0.92f, 1f);
                }
            }
            _fallbackTexture.SetPixels(pixels);
            _fallbackTexture.Apply();

            _fallbackSprite = Sprite.Create(
                _fallbackTexture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                64f);

            _spriteRenderer.sprite = _fallbackSprite;
            _spriteRenderer.color = _normalColor;
        }
    }
}
