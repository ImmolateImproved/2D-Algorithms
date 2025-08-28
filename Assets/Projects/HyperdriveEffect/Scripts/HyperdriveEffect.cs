using UnityEngine;

public class HyperdriveEffect : MonoBehaviour
{
    public Star starPrefab;
    public int starsCount;
    public float mapSize;
    public float starAcceleration;
    private Star[] stars;

    private void Start()
    {
        stars = new Star[starsCount];

        for (int i = 0; i < stars.Length; i++)
        {
            var star = Instantiate(starPrefab);
            star.Init(mapSize);
            stars[i] = star;
        }
    }

    private void Update()
    {
        foreach (var star in stars)
        {
            star.UpdateStar(starAcceleration, mapSize);

            if (!star.IsOnScreen())
            {
                star.Init(mapSize);
            }

            star.UpdateAplhaAndSize(mapSize);
        }
    }
}