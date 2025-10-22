using UnityEngine;

public class Item : ScriptableObject
{
    public string _nameItem = "New Item";
    public Sprite _iconItem = null;
    public bool ShowInInventory = true;

    public virtual void Use()
    {
        Debug.Log("using " + _nameItem);
    }

    public void RemoveFromInventory ()
	{
		InventoryManager._instance.Remove(this);
	}
}