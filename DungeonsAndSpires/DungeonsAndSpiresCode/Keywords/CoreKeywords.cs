using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;

namespace DungeonsAndSpires.DungeonsAndSpiresCode.Keywords;

public static class CoreKeywords
{
    // Potent keywords indicate that the card uses ability potency for some stats 
    [CustomEnum("Potent")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Potent;
    
    // spells who have concentration apply an effect as an orb, removing the card from your hand until concentration breaks
    [CustomEnum("Concentration")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Concentration;
    
    [CustomEnum("Heightened1")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Heightened1;

    [CustomEnum("Heightened2")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Heightened2;

    [CustomEnum("Heightened3")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Heightened3;

    [CustomEnum("Heightened4")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Heightened4;

    [CustomEnum("Heightened5")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Heightened5;
    
    // Quickened cards also deal their effects to a random enemy (or ally).
    [CustomEnum("Quickened")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Quickened;
    
    // Ritual spells do not consume a spellslot when your energy is above 50% (when max is 3, its above 2)
    [CustomEnum("Ritual")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Ritual;
    
    // scrolled can only be applied to spell, at which they gain exhaust and are free to play. not on cantrips
    [CustomEnum("Scrolled")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Scrolled;
    
    [CustomEnum("Cantrip")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Cantrip;
    
    // Finesse weapons may also use dex to add to its damage, whichever is highest
    [CustomEnum("Finesse")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Finesse;
    
    // Two handed weapons deal 20% more damage on subsequent attacks with the same weapon.
    [CustomEnum("TwoHanded")] 
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword TwoHanded;
    
    // ======= Damage types
    [CustomEnum("Prismatic")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Prismatic;
    
    [CustomEnum("Fire")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Fire;
    
    [CustomEnum("Cold")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Cold;
    
    [CustomEnum("Thunder")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Thunder;
    
    [CustomEnum("Lightning")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Lightning;
    
    [CustomEnum("Acid")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Acid;
    
    [CustomEnum("Poison")] 
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Poison;
    
}