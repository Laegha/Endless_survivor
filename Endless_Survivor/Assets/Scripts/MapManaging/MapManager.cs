using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapManager : MonoBehaviour
{
    MapGenerationConfig _generationConfig;
    [SerializeField]MapGenerationHandler _generationHandler = new();
    [SerializeField]MapUpdatingHandler _updatingHandler;

    List<Biome> _activeBiomes = new();
    List<Tile> _loadedTiles = new();

    public MapGenerationConfig GenerationConfig {  get { return _generationConfig; } }
    public MapGenerationHandler GenerationHandler {  get { return _generationHandler; } }
    public List<Biome> ActiveBiomes { get { return _activeBiomes; } }
    public List<Tile> LoadedTiles {  get { return _loadedTiles; } }
    public List<Tile> LoadedFloorTiles { get { return _loadedTiles.Where(tile => !tile.IsWall).ToList(); } }
    public List<Tile> LoadedAvailableTiles { get { return _loadedTiles.Where(tile => !tile.IsWall && tile.TileSupportObj == null).ToList(); } }

    static MapManager instance;
    public static MapManager mm
    {
        get
        {
            return instance;
        }
    }
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        _generationConfig = GameManager.gm.MapGenerationConfig;
        for(int i = 0; i < _generationConfig.MaxBiomes; i++)
        {
            GenerateBiome();
        }
        UpdateBiome();
        GameManager.gm.DelayActionAFrame(() => GameManager.gm.DelayActionAFrame(EndGeneration, null), null);
    }
    public async void EndGeneration()
    {
        var op = SceneManager.LoadSceneAsync("Game", LoadSceneMode.Additive);
        while (!op.isDone)
            await Task.Yield();
        var gameScene = SceneManager.GetSceneByName("Game");
        SceneManager.SetActiveScene(gameScene);
        var sceneObjs = SceneManager.GetSceneByName("GameLoading").GetRootGameObjects();
        foreach(var obj in sceneObjs)
        {
            if(obj.GetComponent<Canvas>() != null || obj.transform.root != obj.transform) continue;
            SceneManager.MoveGameObjectToScene(obj, gameScene);
        }
        GameManager.gm.DelayAction(3, () => SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("GameLoading")), null);
    }
    public void GenerateBiome()
    {
        var updateInstance = _generationHandler.GenerateBiome();
        _updatingHandler.AddUpdateInstance(updateInstance);
    }
    public void UpdateBiome()
    {
        _updatingHandler.UpdateCurrInstanceTiles();
    }

    public MapElementInfo<T> GetRandomPlaceableMapElement<T>(Vector2 startPos, List<RouletteElementChance<MapElementInfo<T>>> possibleElementsOriginal, Func<Tile, bool> additionalPlacingCondition)
    {
        List<RouletteElementChance<MapElementInfo<T>>> possibleElements = new(possibleElementsOriginal);
        possibleElements.RemoveAll(x => x.Chance == 0);
        MapElementInfo<T> placeableElement = null;
        if(additionalPlacingCondition == null)
            additionalPlacingCondition = (Tile tile) => false;

        bool found = false;
        while (!found)
        {
            if (possibleElements.Count == 0)//there are no fitting elements (all possible need a tile that isn't available)
            {
                found = true;
                break;

            }
            MapElementInfo<T> elemInfo = Utility.GetRouletteElement(possibleElements);
            List<Vector2> occupyingTilesOffsets = elemInfo.MapElementSize.ElementOccupyingPositions;
            List<Vector2> banningOffsets = new();

            foreach (Vector2 offset in occupyingTilesOffsets)
            {
                Vector2 tilePos = startPos + offset;
                if (!MapManager.mm.GenerationHandler.TileMatrix.ContainsKey(tilePos))
                {
                    banningOffsets.Add(offset);
                    continue;
                }

                var tilesInOffset = MapManager.mm.GenerationHandler.TileMatrix[tilePos];

                if (tilesInOffset.Count > 1 || additionalPlacingCondition(tilesInOffset[0]) || tilesInOffset[0].IsWall)
                    banningOffsets.Add(offset);

            }

            if (banningOffsets.Count == 0)//a fitting element was found
            {
                placeableElement = elemInfo;

                found = true;
                break;

            }

            List<RouletteElementChance<MapElementInfo<T>>> removedDecors = new(possibleElements.Where(x => x.RouletteElement.MapElementSize.ElementOccupyingPositions.Intersect(banningOffsets).Count() > 0));//all decors that need a tile that is unavailable
            foreach (var removedDecor in removedDecors)
            {
                possibleElements.Remove(removedDecor);
            }
        }
        return placeableElement;
    }
}
