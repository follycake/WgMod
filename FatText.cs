using System.Collections.Generic;
using System.Text;
using Terraria;

namespace WgMod;

public struct FatTextOptions
{
    public bool MoanSfx; // opt1
    public bool BurpSfx; // opt2
    public bool TootSfx; // opt4
    public bool GutSfx; // opt9
    public bool StutteredWords; // opt5
    public float SfxAmount; // sliderValue. From 0 to 1
}

// Original javascript code by SkeleSoda: https://skelesoda.itch.io/fat-speak-translator
public static class FatText
{
    public static bool IsVowel(char c) => char.ToLowerInvariant(c) switch
    {
        'a' or 'e' or 'i' or 'o' or 'u' => true,
        _ => false
    };

    public static string Translate(string input, FatTextOptions options)
    {
        string[] words = input.Split(' ', System.StringSplitOptions.TrimEntries | System.StringSplitOptions.RemoveEmptyEntries);
        StringBuilder translated = new();
        List<string[]> selectedArrays = [];
        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            if (word.Contains('s'))
                word = word.Replace("s", "sh");
            if (word.Contains('z'))
                word = word.Replace("z", "zh");
            if (word.EndsWith('t'))
                word += "'sh";
            if (word.StartsWith("the"))
                word = word.Replace("th", "d");
            if (word.StartsWith("The"))
                word = word.Replace("Th", "D");
            if (word.EndsWith('s') || word.EndsWith('z'))
                word += "'h";
            if (word.Length > 1 && word[^1] == 'g' && !IsVowel(word[^2]))
                word = word[..(word.Length - 1)] + "'";
            word = word switch
            {
                "my" => "muh",
                "My" => "Muh",
                "more" => "moah",
                "More" => "Moah",
                _ => word
            };

            if (options.StutteredWords)
            {
                if (word.Length > 1 && i % 3 == 0)
                    word = word[0] + "-" + word;
            }

            translated.Append(word);
            translated.Append(' ');

            if (i < words.Length - 1 && Main.rand.NextFloat() < options.SfxAmount)
            {
                selectedArrays.Clear();
                if (options.MoanSfx)
                    selectedArrays.Add(_randomWords);
                if (options.BurpSfx)
                    selectedArrays.Add(_randomBurps);
                if (options.TootSfx)
                    selectedArrays.Add(_randomToot);
                if (options.GutSfx)
                    selectedArrays.Add(_randomGut);
                if (selectedArrays.Count > 0)
                {
                    string[] chosenArray = selectedArrays[Main.rand.Next(selectedArrays.Count)];
                    string chosenSfx = chosenArray[Main.rand.Next(chosenArray.Length)];
                    translated.Append(chosenSfx);
                    translated.Append(' ');
                }
            }
        }
        return translated.ToString().TrimEnd();
    }

    static readonly string[] _randomWords =
    [
        "...*wheeze*...",
        "...*huff*...",
        "...*puff*...",
        "...*groan*...",
        "...*whimper*...",
        "...*gasp*...",
        "...*mmpphhff*...",
        "...*nggnhh*...",
        "...*hahhh*...",
        "...*aaahhh*...",
        "...*nggnhh*...",
        "...*nff*...",
        "...*hahhh*...",
        "...*mmpphhff*...",
        "...*uhhhnn*...",
        "...*ehhmm*...",
        "...*nnghh*...",
        "...*hmphhh*...",
        "...*uhhrrgh*...",
        "...*mmphh*...",
        "...*ehhnn*...",
        "...*hnnghh*...",
        "...*uhhhmm*...",
        "...*hmmff*...",
        "...*mmehh*...",
        "...*uhhhrrgh*...",
        "...*nnnff*...",
        "...*hmphh*...",
        "...*uhhmm*...",
        "...*hnnff*...",
        "...*ehhrrgh*...",
        "...*mmhff*...",
        "...*uhhnngh*...",
        "...*nnghhmm*...",
        "...*ehhphh*..."
    ];

    static readonly string[] _randomBurps =
    [
        "~hfffbUAARRP~",
        "~hrrpPPPHH~",
        "~blurrrRPPP~",
        "~BRRRPPphh~",
        "~urrrPPhhh~",
        "~grrrRPP~",
        "~burRRPPpp~",
        "~HRRPPphh~",
        "~blurrRRPPP~",
        "~BBBRRRpp~",
        "~urrRPPphh~",
        "~gurrrPP~",
        "~ROOORRPPP~",
        "~burrRRPP~",
        "~HRRPPphh~",
        "~gurrRRPPP~",
        "~BRRRPPpp~",
        "~pruurRPP~",
        "~grrrrRRPPp~",
        "~bworrRRPPp~",
        "~urrrRRPPP~",
        "~blurRRPPhh~",
        "~rrrRPPPphh~"
    ];

    static readonly string[] _randomToot =
    [
        "...* pffft *...",
        "...*brrrt*...",
        "...*toot*...",
        "...*prrrt*...",
        "...*frrt*...",
        "...*splat*...",
        "...*squelch*...",
        "...*plblblb*...",
        "...*thbbbt*...",
        "...*splutter*...",
        "...*prrbt*...",
        "...*brap*...",
        "...*frPPp*...",
        "...*PffpffrrptTT*...",
        "...*FprrpffrRrptlbllltTT*...",
        "...*Splrrpffrtbtlt*...",
        "...*Bllbbfffttt*...",
        "...*PFFFPTTT*...",
        "...*Rrrltbllpft*...",
        "...*Sblrrpfffttt*...",
        "...*BlllffftTT*...",
        "...*PffpfFRrpbltt*...",
        "...*Splrrrpffbllltt*...",
        "...*Frrrpffltbtt*...",
        "...*BlrrrppffftTT*...",
        "...*Plbllpffttt*...",
        "...*FlrtpffblTT*...",
        "...*Brrbllpfft*...",
        "...*Splrrrpffltt*...",
        "...*Pffpffrrrtblt*...",
        "...*Frrrpffpbltt*...",
        "...*Sblrrpffttt*...",
        "...*BRRPFFBLTTT*...",
        "...*Pffpffrttt*...",
        "...*Frrrpfflbltt*...",
        "...*SplrrpffTTbt*...",
        "...*Blrrbpfft*...",
        "...*PblttFFf*..."
    ];

    static readonly string[] _randomGut =
    [
        "*grrrrb*",
        "*bwwwwworb*",
        "*gloooorp*",
        "*blurrrg*",
        "*murrmble*",
        "*glrrrrnk*",
        "*grooann*",
        "*bllooooorrrp*",
        "*hruuuuummm*",
        "*grulllll*",
        "*brrrrgle*"
    ];
}
