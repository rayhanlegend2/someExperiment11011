using UnityEngine;

public class SettingsMamagerScript : MonoBehaviour
{
	public int StartLove;

	public int StartPurity;

	public int StartPath;

	public int StartMessage;

	private void Start()
	{
		Object.DontDestroyOnLoad(gameObject);
	}

	private void Update()
	{
	}
}
