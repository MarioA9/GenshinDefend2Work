using Fusion;
using UnityEngine;

// Estructura que envía la información del input al servidor
public struct NetworkInputData : INetworkInput
{
    public Vector2 direction;
}
