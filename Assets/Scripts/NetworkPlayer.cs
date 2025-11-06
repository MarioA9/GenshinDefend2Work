using Fusion;
using UnityEngine;

public class NetworkPlayer : NetworkBehaviour
{
    [Networked] public string SelectedCharacter { get; set; }

    [Header("Prefabs de personajes")]
    public GameObject mavuikaPrefab;
    public GameObject raidenPrefab;
    public GameObject furinaPrefab;
    public GameObject zhongliPrefab;

    private GameObject spawnedCharacter;

    public override void Spawned()
    {
        // Solo en el cliente dueño
        if (Object.HasInputAuthority)
        {
            // Enviar el personaje seleccionado a la red
            SelectedCharacter = PlayerInfo.Instance.username;
            RPC_SpawnCharacter(SelectedCharacter);
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_SpawnCharacter(string characterName)
    {
        if (spawnedCharacter != null)
            Destroy(spawnedCharacter);

        GameObject prefab = null;

        switch (characterName)
        {
            case "Mavuika": prefab = mavuikaPrefab; break;
            case "Raiden": prefab = raidenPrefab; break;
            case "Furina": prefab = furinaPrefab; break;
            case "Zhongli": prefab = zhongliPrefab; break;
        }

        if (prefab != null)
        {
            spawnedCharacter = Instantiate(prefab, transform.position, transform.rotation);
            spawnedCharacter.transform.SetParent(null); // ❌ No hijo del vacío
        }
        else
        {
            Debug.LogWarning($"❌ Prefab de {characterName} no encontrado.");
        }
    }
}