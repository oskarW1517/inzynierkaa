using UnityEngine;

// Klasa umożliwiająca zarządzanie generowaniem liczb losowych na podstawie ziarna.
public static class SeedRandom
{
    // Ziarno generatora liczb losowych.
    static int seed;

    // Moduł używany do ograniczania wartości generatora do zakresu.
    static int mod = 1000000007;

    // Aktualna wartość generatora.
    static long cur;

    // Ustawienie nowego ziarna dla generatora liczb losowych.
    public static void SetSeed(int newSeed)
    {
        seed = newSeed;

        // Inicjalizacja generatora na podstawie nowego ziarna.
        cur = seed % mod;
        cur += 17;
        cur *= (cur + 13);
        cur += 1003 * seed;
        cur %= mod;
    }

    // Generowanie kolejnej liczby losowej.
    public static int Next()
    {
        // Aktualizacja wartości generatora.
        cur += 17;
        cur *= (cur + 13);
        cur += 1003 * seed;
        cur %= mod;

        // Zwrócenie wygenerowanej liczby.
        return (int)cur;
    }

    // Pobranie wartości losowej na podstawie współrzędnych x i y.
    public static int Get(int x, int y)
    {
        // Obliczenie wartości na podstawie współrzędnych i ziarna.
        long ret = x * x + 4 * y + seed + 997;
        ret %= mod;
        ret *= x ^ seed + y ^ seed + 7;
        ret += 3 * seed + 17 * y + seed * seed + 10007;
        ret %= mod;

        // Zwrócenie wygenerowanej wartości.
        return (int)ret;
    }
}
