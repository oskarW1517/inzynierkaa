using System.Collections;
using System.Collections.Generic;
using System.Net;

using UnityEngine;

public class TerrainGeneration : MonoBehaviour
{
    [Header("Atlas")]
    public TileAtlas tileAtlas;
    public float seed;

    [Header("Biomes")]
    public BiomeClass[] biomes;
    public Texture2D biomeMap;
    private int[,] biomesMap;
    public Texture2D biomeTexture;
    public int biomesGrid = 20;
    public float noiseMult = 0.1f;
    public float noiseDist = 0.1f;

    [Header("Generation Settings")]
    public int chunkSize = 16;
    public int worldSize = 100;
    public int heightAddition = 25;
    public bool generateCaves = true;

    [Header("Noise Settings")]
    public Texture2D caveNoiseTexture;

    [Header("Ore Settings")]
    public OreClass[] ores;

    private GameObject[,] worldChunks;
    private List<Vector2> worldTiles = new List<Vector2>();
    private List<GameObject> worldTilesObjects = new List<GameObject>();
    private List<TileClass> worldTileClasses = new List<TileClass>();
    private BiomeClass curBiome;
    private Color[] biomeCols;
    [SerializeField] private Transform player;
    private Inventory inventory;

    private void Start()
    {


        RandomSeed();//generuje seed'a
        GenerateBiomeMap();//generuje mape biomów 
        DrawCavesAndOres();//generuje mapt surowców i jaskiń
        CreateChunks();//tworzy chunki
        GenerateTerrain();//wstawia odpowiednie bloki 
        InvokeRepeating("RefreshChunks", 0f, 1f); ;  //co sekunde wywyołaj funkcje RefreshChunks 


    }

    private void RandomSeed()
    {
        seed = Random.Range(-10000, 10000);


        biomeCols = new Color[biomes.Length];
        for (int i = 0; i < biomes.Length; ++i)
        {
            biomeCols[i] = biomes[i].biomeCol;
        }
    }

    void RefreshChunks()
    {
        // Uproszczono: Funkcja RefreshChunks
        for (int i = 0; i < worldChunks.GetLength(0); ++i)
        {
            for (int j = 0; j < worldChunks.GetLength(1); ++j)
            {
                float distanceX = Mathf.Abs((i * chunkSize) + (chunkSize / 2) - player.position.x);
                float distanceY = Mathf.Abs((j * chunkSize) + (chunkSize / 2) - player.position.y);
                bool isActive = distanceX <= Camera.main.orthographicSize * 4.5f && distanceY <= Camera.main.orthographicSize * 3f;

                worldChunks[i, j].SetActive(isActive);
            }
        }
    }

    public void DrawCavesAndOres()
    {
        caveNoiseTexture = new Texture2D(worldSize, worldSize);

        for (int i = 0; i < ores.Length; ++i)
        {
            ores[i].spreadTexture = new Texture2D(worldSize, worldSize);//tworzy potrzebne textury
        }

        for (int x = 0; x < worldSize; ++x)
        {
            for (int y = 0; y < worldSize; ++y) //dla każdego pixela
            {
                curBiome = GetCurrentBiome(x, y);

                float v = Mathf.PerlinNoise((x + seed) * curBiome.caveFreq, (y + seed) * curBiome.caveFreq);
                caveNoiseTexture.SetPixel(x, y, v > curBiome.surfaceValue ? Color.white : Color.black);

                for (int i = 0; i < ores.Length; i++)     //dla każdego surowca 
                {
                    ores[i].spreadTexture.SetPixel(x, y, Color.black);

                    if (curBiome.ores != null)  //  warunek sprawdzający, czy curBiome.ores nie jest null
                    {
                        for (int j = 0; j < curBiome.ores.Length; j++)  //dla każdej rudy w biomie
                        {
                            if (curBiome.ores[j].name == ores[i].name)//dla rud bedących w biomie
                            {
                                float o = Mathf.PerlinNoise((x + seed) * curBiome.ores[j].frequency, (y + seed) * curBiome.ores[j].frequency);
                                if (o < curBiome.ores[j].size)
                                {
                                    ores[i].spreadTexture.SetPixel(x, y, Color.white);  //zmienia pixel textury map na biały
                                }
                            }
                        }
                    }
                }
            }
        }
        for (int i = 0; i < ores.Length; i++)
        {
            ores[i].spreadTexture.Apply();  //zapisuje zmiany w texturach rud 
        }
        caveNoiseTexture.Apply();       //zapisuje zmiany w texturze mapy jaskiń
    }


    public void CreateChunks()
    {
        int numChunksX = worldSize / chunkSize;
        int numChunksY = worldSize / chunkSize;
        worldChunks = new GameObject[numChunksX, numChunksY];

        for (int i = 0; i < numChunksX; ++i)
        {
            for (int j = 0; j < numChunksY; ++j)
            {
                GameObject newChunk = new GameObject();
                newChunk.name = $"Chunk_{i}_{j}";
                newChunk.transform.parent = this.transform;
                worldChunks[i, j] = newChunk;
            }
        }
    }

    public BiomeClass GetCurrentBiome(int x, int y)
    {
        int index = System.Array.IndexOf(biomeCols, biomeTexture.GetPixel(x, y));


        if (index >= 0)
        {
            return biomes[index];
        }
        UnityEngine.Debug.Log("biom niewykryty " + index);
        // Jeśli kolor nie zostanie znaleziony, zwróć domyślny biome
        return biomes[0];
    }

    public void GenerateTerrain()
    {
        TileClass tileClass;
        for (int x = 0; x < worldSize; ++x)
        {
            for (int y = 0; y < worldSize; ++y)//dla każdej kratki na mapie
            {
                curBiome = GetCurrentBiome(x, y); //sprawdzane w jakim biomie znajduje się kratka 
                tileClass = curBiome.biomesTiles.stone;//przypisywanie podsatowej kratki
                if (ores[0].spreadTexture.GetPixel(x, y).r > 0.5f)  //sprawdzanie czy powinna to być kratka rudy
                { tileClass = tileAtlas.coal; }
                if (ores[1].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.iron; }
                if (ores[2].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.brownIron; }
                if (ores[3].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.silver; }
                if (ores[4].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.gold; }
                if (ores[5].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.emerald; }
                if (ores[6].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.ruby; }
                if (ores[7].spreadTexture.GetPixel(x, y).r > 0.5f)
                { tileClass = tileAtlas.diamond; }

                if (curBiome.generateCaves)      //jeśli biom zawiera jaskinie 
                {
                    if (caveNoiseTexture.GetPixel(x, y).r > 0.5f)
                    {
                        PlaceTile(tileClass, x, y);//wstawianie kratki jeślnie nie
                    }
                    else
                    {
                        PlaceTile(tileClass.wallVariant, x, y);//wstawianie kratki w tle w jaskiniach
                    }
                }
                else
                {
                    PlaceTile(tileClass, x, y);//wstaw odpowiednią kratke 
                }
            }
        }
    }


    public void RemoveTile(int x, int y)
    {
        if (worldTiles.Contains(new Vector2Int(x, y)) && x >= 0 && x <= worldSize && y >= 0 && y <= worldSize)
        {
            if (worldTileClasses[worldTiles.IndexOf(new Vector2(x, y))].Position == 10)
            {
                int index = worldTiles.IndexOf(new Vector2(x, y));
                TileClass temp = worldTileClasses[index];

                Destroy(worldTilesObjects[index]);
                worldTilesObjects.RemoveAt(index);
                worldTileClasses.RemoveAt(index);
                worldTiles.RemoveAt(index);

                if (temp != null)
                {
                    if (temp.wallVariant != null && temp.Position == 10)
                    {
                        PlaceTile(temp.wallVariant, x, y);
                    }

                }

                if (temp != null)
                {
                    if (temp.tileDrop == true && temp.Position == 10)
                    {

                        ItemClass item = new ItemClass(temp);       //to tworzy item typu blok dla kratki temp

                        player.GetComponent<Inventory>().Add(item);                        //dodaj do inventory gracza item przypisany do bloku
                    }
                }
            }
        }
    }


    public void PlaceTile(TileClass tile, int x, int y) // Metoda umieszczająca kafelek w świecie
{
    int position = tile.Position; // Pobranie typu/pozycji kafelka z obiektu tile

    if (!worldTiles.Contains(new Vector2Int(x, y)) && x >= 0 && x <= worldSize && y >= 0 && y <= worldSize) // Sprawdzenie, czy pole nie jest zajęte i mieści się w granicach świata
    {
        int chunkCoordX = Mathf.FloorToInt(x / chunkSize); // Obliczenie współrzędnej X chunku
        int chunkCoordY = Mathf.FloorToInt(y / chunkSize); // Obliczenie współrzędnej Y chunku

        if (chunkCoordX >= 0 && chunkCoordX < worldChunks.GetLength(0) && chunkCoordY >= 0 && chunkCoordY < worldChunks.GetLength(1)) // Sprawdzenie, czy współrzędne chunku są w tablicy
        {
            if (worldChunks[chunkCoordX, chunkCoordY] != null) // Sprawdzenie, czy obiekt chunku istnieje
            {
                GameObject newTile = new GameObject(); // Utworzenie nowego GameObjectu dla kafelka
                newTile.transform.parent = worldChunks[chunkCoordX, chunkCoordY].transform; // Ustawienie rodzica na odpowiedni chunk

                newTile.AddComponent<SpriteRenderer>(); // Dodanie komponentu SpriteRenderer
                int spriteIndex = Random.Range(0, tile.tileSprites.Length); // Wybór losowego sprite'a z dostępnych
                newTile.GetComponent<SpriteRenderer>().sprite = tile.tileSprites[spriteIndex]; // Przypisanie wybranego sprite'a

                newTile.name = tile.tileSprites[0].name; // Nadanie nazwy kafelkowi (na podstawie pierwszego sprite'a)
                newTile.transform.position = new Vector2(x + 0.5f, y + 0.5f); // Ustawienie pozycji kafelka (wycentrowanie w siatce)

                if (position == 10)     // Jeśli kafelek ma pełnić funkcję gruntu
                {
                    newTile.tag = "Ground"; // Ustawienie tagu "Ground"
                    newTile.layer = 10; // Ustawienie warstwy 10 dla kolizji
                    newTile.AddComponent<BoxCollider2D>(); // Dodanie BoxCollider2D
                    newTile.GetComponent<BoxCollider2D>().size = Vector2.one; // Ustawienie rozmiaru collidera na 1x1
                }
                else if (position == 7) // Jeśli kafelek jest tłem
                {
                    newTile.tag = "BackGround"; // Ustawienie tagu "BackGround"
                    newTile.layer = 7; // Ustawienie warstwy 7
                    newTile.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f); // Przyciemnienie koloru tła
                }

                worldTiles.Add(new Vector2Int(x, y)); // Dodanie pozycji kafelka do listy zajętych pól
                worldTilesObjects.Add(newTile); // Dodanie GameObjectu do listy obiektów kafelków
                worldTileClasses.Add(tile); // Dodanie klasy kafelka do listy klas
            }
        }
    }
}


    private void GenerateBiomeMap()
    {
        int biomesNum = biomes.Length; // Pobieramy liczbę dostępnych biomów
        biomesMap = new int[worldSize, worldSize];  // Inicjalizujemy mapę biomów o rozmiarze świata
        System.Random prng = new System.Random(Mathf.RoundToInt(seed)); // Inicjalizujemy generator liczb losowych
        SeedRandom.SetSeed(Mathf.RoundToInt(seed));  // Ustawiamy seed dla generatora losowego

        int xS = prng.Next(10, 20);// Ustawiamy dodatkowe parametry dla generacji biomów
        int yS = prng.Next(10, 20);
        float offsetX = prng.Next(-100000, 100000);
        float offsetY = prng.Next(-100000, 100000);

        for (int x = 0; x < worldSize; x++)   // Iterujemy przez każdy punkt na mapie, aby przypisać mu odpowiedni biom
        {
            for (int y = 0; y < worldSize; y++)
            {
                int gridX = (int)Mathf.Floor(x / biomesGrid);// Określamy współrzędne siatki dla aktualnego punktu
                int gridY = (int)Mathf.Floor(y / biomesGrid);
                if (x / biomesGrid - gridX > 0.5f)  // Korekta współrzędnych siatki na podstawie położenia punktu
                    gridX -= 2;
                else
                    gridX -= 1;

                if (y / biomesGrid - gridY > 0.5f)
                    gridY -= 2;
                else
                    gridY -= 1;

                int closest = 0;// Inicjalizujemy zmienne dla znalezienia najbliższego biomu
                int closestDist = int.MaxValue;
                for (int i = 0; i < 4; i++)  // Iterujemy przez siatkę 4x4 wokół punktu, aby znaleźć najbliższy biom
                {
                    for (int j = 0; j < 4; j++)
                    {
                        int curBiome = i * 4 + j;
                        int biomeX = SeedRandom.Get(gridX + i, gridY + j) % biomesGrid;
                        int biomeY = SeedRandom.Get(gridX + i, gridY + j) % biomesGrid;
                        // Obliczamy odległość od punktu do biomu
                        int dist = ((gridX + i) * biomesGrid + biomeX - x) * ((gridX + i) * biomesGrid + biomeX - x) +
                                   ((gridY + j) * biomesGrid + biomeY - y) * ((gridY + j) * biomesGrid + biomeY - y);
                        // Dodajemy szum Perlin do odległości
                        dist += (int)(Mathf.PerlinNoise(noiseDist * ((gridX + i) * biomesGrid + biomeX - x + offsetX) / 100f,
                                        noiseDist * ((gridY + j) * biomesGrid + biomeY - y + offsetY) / 100f) * noiseMult);

                        if (dist < closestDist)  // Aktualizujemy najbliższy biom, jeśli znaleźliśmy bliższy punkt
                        {
                            closestDist = dist;
                            closest = curBiome;
                        }
                    }
                }
                // Przypisujemy znaleziony biom do aktualnego punktu na mapie
                biomesMap[x, y] = SeedRandom.Get(gridX + closest / 4, gridY + closest % 4) % biomesNum;
            }
        }
        ConvertBiomesMapToTexture();
    }

    void ConvertBiomesMapToTexture()
    {
        biomeTexture = new Texture2D(worldSize, worldSize);

        for (int y = 0; y < worldSize; y++)
        {
            for (int x = 0; x < worldSize; x++)
            {
                Color pixelColor = biomeCols[biomesMap[x, y]];
                biomeTexture.SetPixel(x, y, pixelColor);
            }
        }
        biomeTexture.Apply();
    }
}
