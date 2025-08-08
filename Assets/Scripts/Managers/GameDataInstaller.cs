using UnityEngine;
using Zenject;

public class GameDataInstaller : MonoInstaller
{
    public GameData gameData;

    public override void InstallBindings()
    {
        Container.Bind<GameData>().FromInstance(gameData).AsSingle();
    }
} 