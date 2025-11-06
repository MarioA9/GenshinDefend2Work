using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public static PlayerInfo singLeton;
    public static PlayerInfo Instance => singLeton;

    public string username { get; private set; }

    private void Awake() 
    {
        if(singLeton != null && singLeton != this)
        {
            Destroy(this);
        }
        else
        {
            singLeton = this;
        }
    }

    public void SetUsername(string user)
    {
        username = user;
    }
}
