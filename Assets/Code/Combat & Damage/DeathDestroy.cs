using UnityEngine;

public class DeathDestroy : Death
{
    public override void Die()
    {
        //Object is destoryed
        Destroy(gameObject);
    }
}
