namespace Server.Models
{
    public enum TradeStatus
    {
        Pending,
        Accepted,
        Canceled
    }
    public enum ElementType
    {
        Fire,
        Water,
        Normal

    }
    public enum CardType
    {
        Monster,
        Spell
    }
    public enum Rarity
    {
        Common,
        Rare,
        Superrare
    }
    public enum ElementalWeather
    {
        Clear,
        Rainstorm,  // Water +20% DMG, Fire -20%
        Heatwave,   // Fire +20% DMG, Water -20%
        Windstorm   // Spell +10% DMG, Monsters -10% DMG
    }
}