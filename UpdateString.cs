using TMPro;
using UnityEngine;

public class UpdateString : MonoBehaviour
{
	private SnapchatAlternate mngr;

	public bool girl;

	public bool hero;

	public bool bully;

	public bool mob;

	private void Start()
	{
		mngr = GameObject.Find("Canvas").GetComponent<SnapchatAlternate>();
		if (girl)
		{
			if (gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text += mngr.pname;
			}
			if (gameObject.GetComponent<TextMeshPro>() != null)
			{
				gameObject.GetComponent<TextMeshPro>().text += mngr.pname;
			}
		}
		if (hero)
		{
			if (gameObject.GetComponent<TextMeshPro>() != null)
			{
				gameObject.GetComponent<TextMeshPro>().text += mngr.mname;
			}
			if (gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text += mngr.mname;
			}
		}
		if (bully)
		{
			if (gameObject.GetComponent<TextMeshPro>() != null)
			{
				gameObject.GetComponent<TextMeshPro>().text += mngr.bname;
			}
			if (gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text += mngr.bname;
			}
		}
		if (mob)
		{
			if (gameObject.GetComponent<TextMeshPro>() != null)
			{
				gameObject.GetComponent<TextMeshPro>().text += mngr.mobname;
			}
			if (gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text += mngr.mobname;
			}
		}
	}

	private void Update()
	{
	}
}
