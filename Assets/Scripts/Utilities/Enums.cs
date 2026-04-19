using System;

[Flags]
public enum RoomType
{
    MinorEnemy =1,
    EliteEnemy =2,
    Shop =4,
    Treasure =8,
    RestRoom =16,
    Boss=32,
    Coronavirus=64,
    EColi=128,
    Bacteriophage=256,
    HIV=512,
    SpecialEvent=1024
}


public enum RoomState
{
    Locked,
    Visited,
    Attainable
}

public enum CardType
{
    Attack,
    Defense,
    Abilities
}

public enum EffectTargetType
{
    self,
    Target,
    ALL,
}