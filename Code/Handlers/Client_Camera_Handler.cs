using System.Numerics;

namespace elemio;

public class Client_Camera_Handler
{
    public Vector2 cameraCenter = new(0f, 0f);

    public void Initialize()
    {
        Map_Client.Update();
    }
}
