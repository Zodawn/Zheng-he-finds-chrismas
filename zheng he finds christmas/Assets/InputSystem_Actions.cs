using UnityEngine.InputSystem;

public class InputSystem_Actions
{
    private readonly InputActionMap player;

    public PlayerActions Player => new PlayerActions(player);

    public InputSystem_Actions()
    {
        player = new InputActionMap("Player");
        var move = player.AddAction(
            "Move",
            InputActionType.Value,
            expectedControlLayout: "Vector2");

        move.AddBinding("<Gamepad>/leftStick");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
    }

    public struct PlayerActions
    {
        private readonly InputActionMap map;

        internal PlayerActions(InputActionMap map)
        {
            this.map = map;
        }

        public InputAction Move => map.FindAction("Move");

        public void Enable()
        {
            map.Enable();
        }

        public void Disable()
        {
            map.Disable();
        }
    }
}
