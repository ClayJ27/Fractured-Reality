using UnityEngine;

public class XPPickup : MonoBehaviour
{

    public float XPSpeed = 5f;
    public float XPRadius = 5;
    public float XPPickupRadius = 1;
    public int XPValue;
    public int TotalXP;
    public int XPToLevelUP;
    public int Level;
    public LayerMask Collectible;
    [SerializeField] XPLevelHUD XPLevelHUDScript;
    [SerializeField] GameObject LevelHUD;
    [SerializeField] GameObject LevelUpUI;


    void Update()
    {
        CollectiblePickup();
    }

    public void CollectiblePickup()
    {
        // Array hols all objects on the collectible layer within the players set radius 'XPRadius'
        Collider2D[] Collectibles = Physics2D.OverlapCircleAll(transform.position, XPRadius, Collectible);

        // Loops through the array and moves all collectibles towards the player at a set speed 'XPSpeed'
        for (int i = 0, length = Collectibles.Length; i < length; i++)
        {
            if (Collectibles[i] == null)
                continue; 
            Collectibles[i].transform.position = Vector2.MoveTowards(Collectibles[i].transform.position, transform.position, XPSpeed * Time.deltaTime);
        }

        // Array holds all objects on the collectible layer within the players set radius 'XPPickupRadius'
        Collider2D[] PickupColliders = Physics2D.OverlapCircleAll(transform.position, XPPickupRadius, Collectible);

        // Loops through the array and checks if the object has the tag 'XP' and adds the XP value to the players total XP, then destroys the object
        for (int i = 0, length = PickupColliders.Length; i < length; i++)
        {
            if (PickupColliders[i] == null)
                continue; 
            if (PickupColliders[i].CompareTag("XP")) 
            {
                TotalXP = TotalXP + XPValue; 
                XPLevelHUDScript.UpdateXP(); 


                if (TotalXP >= XPToLevelUP)
                {
                    LevelUP();
                }
            }

            Destroy(PickupColliders[i].gameObject); 
        }
    }

    public void LevelUP()
    {
        if (TotalXP >= XPToLevelUP)
        {
            Debug.Log("Level Up!");
            Level++;
            TotalXP = TotalXP - XPToLevelUP;
            XPToLevelUP = Mathf.CeilToInt(Level + 3) * Mathf.CeilToInt(Level + 3); 
            XPLevelHUDScript.UpdateXP();
            LevelHUD.SetActive(false);
            LevelUpUI.SetActive(true);
            // UpgradeManager.LevelUp(); This is to be added
        }
    }

}
