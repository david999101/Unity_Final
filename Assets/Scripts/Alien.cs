using UnityEngine;

public class Alien : MonoBehaviour
{
    [SerializeField] private AlienHand _alienHand;
    [HideInInspector]public int _alienDamage;
    
    private void Start()
    {
        _alienHand.damage = _alienDamage;
    }
}
