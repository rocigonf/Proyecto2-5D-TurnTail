using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "ManagerInput", menuName = "Scriptable Objects/Managers/ManagerInput")]
public class SOManagerInput : ScriptableObject
{
	static SOManagerInput Instance => Resources.Load<SOManagerInput>("ScriptableObjects/Managers/ManagerInput");

	[SerializeField, Foldout("Resources"), Required]
	InputActionAsset inputActions;

	[field: SerializeField, Foldout("Status"), ReadOnly]
	public InputControlScheme ControlScheme { get; private set; }

	public static bool WasPressed(string actionName)
	{
		return Instance.inputActions.FindAction(actionName).WasPressedThisFrame();
	}

	public static bool WasAnyPressed(params string[] actionNames)
	{
		return actionNames.Select(actionName => Instance.inputActions.FindAction(actionName)).Any(action => action.WasPressedThisFrame());
	}

	public static bool IsHolding(string actionName)
	{
		return Instance.inputActions.FindAction(actionName).IsPressed();
	}

	public static bool WasReleased(string actionName)
	{
		return Instance.inputActions.FindAction(actionName).WasReleasedThisFrame();
	}

	public static float GetVector1(string actionName)
	{
		return Instance.inputActions.FindAction(actionName).ReadValue<float>();
	}

	public static Vector2 GetVector2(string actionName)
	{
		return Instance.inputActions.FindAction(actionName).ReadValue<Vector2>();
	}

	public void SetActionMap(string actionMapName)
	{
		if (!inputActions) return;

		foreach (InputActionMap actionMap in inputActions.actionMaps)
			if (actionMap.name == actionMapName && !actionMap.enabled) actionMap.Enable();
			else if (actionMap.enabled) actionMap.Disable();
	}

	public static bool UsingPad(out Vector2 stick)
	{
		stick = Gamepad.current != null ? Gamepad.current.rightStick.ReadValue() : Vector2.zero;
		return stick.sqrMagnitude > 0.01f;
	}
}