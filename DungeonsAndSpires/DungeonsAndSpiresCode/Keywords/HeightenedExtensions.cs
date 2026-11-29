using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;

public static class HeightenedExtensions
{
    public static bool IsHeightened(this CardModel card) => GetHeightenedLevel(card) > 0;

    public static int GetHeightenedLevel(this CardModel card)
    {
        if (card.Keywords.Contains(CoreKeywords.Heightened5)) return 5;
        if (card.Keywords.Contains(CoreKeywords.Heightened4)) return 4;
        if (card.Keywords.Contains(CoreKeywords.Heightened3)) return 3;
        if (card.Keywords.Contains(CoreKeywords.Heightened2)) return 2;
        if (card.Keywords.Contains(CoreKeywords.Heightened1)) return 1;
        return 0;
    }

    public static void SetHeightened(this CardModel card, int level)
    {
        ClearHeightened(card);
        switch (level)
        {
            case >= 5:
                card.AddKeyword(CoreKeywords.Heightened5);
                break;
            case 4:
                card.AddKeyword(CoreKeywords.Heightened4);
                break;
            case 3:
                card.AddKeyword(CoreKeywords.Heightened3);
                break;
            case 2:
                card.AddKeyword(CoreKeywords.Heightened2);
                break;
            case 1:
                card.AddKeyword(CoreKeywords.Heightened1);
                break;
        }
    }

    public static void ClearHeightened(this CardModel card)
    {
        card.RemoveKeyword(CoreKeywords.Heightened1);
        card.RemoveKeyword(CoreKeywords.Heightened2);
        card.RemoveKeyword(CoreKeywords.Heightened3);
        card.RemoveKeyword(CoreKeywords.Heightened4);
        card.RemoveKeyword(CoreKeywords.Heightened5);
    }
}
