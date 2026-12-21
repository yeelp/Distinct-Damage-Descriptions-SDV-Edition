namespace DistinctDamageDescriptionsSDV.Config;

internal sealed class DefaultValues
{
    private static readonly string FIRE_DIST = "[(fire, 1)]";
    internal static readonly string EXPLOSION_DIST = "[(b, 1)]";

    internal static readonly string[] MONSTER_RESISTANCES =
    {
        "Green Slime;[(b, 0.5),(s, -0.5),(thunder, -0.75)];[acid, poison]",
        "Frost Jelly;[(b, 0.5),(s, -0.5),(thunder, -0.75)];[acid, cold, poison]",
        "Sludge;[(s, -0.25),(thunder, -0.75)];[b, acid, fire, poison]",
        "Prismatic Slime;[(s, -0.25),(thunder, -0.75),(cold, 0.1),(fire, 0.1),(lightning, 0.1)];[b, acid, poison]",
        "Tiger Slime;[(s, -0.25),(thunder, -0.75)];[b, acid, poison]",
        "Bat;[(b, -0.25),(lightning, -0.5),(poison, 0.25)];[]",
        "Frost Bat;[(b, -0.25),(lightning, -0.5),(poison, 0.25)];[cold]",
        "Lava Bat;[(b, -0.25),(lightning, -0.5),(poison, 0.25)];[fire]",
        "Iridium Bat;[(b, -0.1),(lightning, -0.5),(psychic, 0.1)];[force, poison]",
        "Haunted Skull;[(b, 0.1),(radiant, -0.5)];[necrotic, poison]",
        "Dust Spirit;[];[poison]",
        "Stone Golem;[(p, -0.5),(s, 0.75),(thunder, -0.5)];[b, psychic]",
        "Wilderness Golem;[(fire, -0.75),(acid, -0.25)];[psychic]",
        "Iridium Golem;[];[s, p, b, force, psychic]",
        "Grub;[(b, -0.5),(p, 0.5)];[poison]",
        "Fly;[(b, -0.5),(p, 0.5)];[poison]",
        "Ghost;[(radiant, -0.5), (force, -0.5)];[s, p, b, poison]",
        "Carbon Ghost;[(radiant, -0.5),(force, -0.5)];[s, p, b, poison]",
        "Putrid Ghost;[(radiant, -0.5),(force, -0.5)];[s, p, b, poison, acid]",
        "Duggy;[(b, -0.25)];[]",
        "Rock Crab;[(b, 0.25),(p, -0.75),(thunder, -1),(poison, -0.25)];[]",
        "Truffle Crab;[(b, 0.25),(psychic, -1)];[poison]",
        "Iridium Crab;[(force, 0.25),(p, -0.5)];[s, b]",
        "Stick Bug;[(poison, -0.75),(s, -0.5),(acid, -0.25),(fire, -0.5),(thunder, 0.5),(b, 0.75)];[]",
        "False Magma Cap;[(poison, -0.5),(fire, 0.1)];[]",
        "Squid Kid;[(force, 0.5)];[psychic]",
        "Skeleton Warrior;[(p, 0.25),(b, -0.1),(radiant, -0.5)];[poison]",
        "Shadow Brute;[(s, 0.5),(p, 0.5),(b, 0.5),(radiant, -1)];[necrotic, poison]",
        "Shadow Shaman;[(s, 0.5),(p, 0.5),(b, 0.5),(radiant, -1), (force, 0.25)];[necrotic, poison]",
        "Skeleton;[(p, 0.25),(b, -0.1),(radiant, -0.5)];[poison]",
        "Metal Head;[(p, -0.5),(b, 0.75),(s, 0.5),(acid, -0.5),(thunder, -0.5)];[fire]",
        "Spiker;[];[]",
        "Bug;[(b, -1),(fire, -0.75),(p, 0.5)];[poison]",
        "Mummy;[(fire, -1)];[necrotic, poison]",
        "Big Slime;[(s, -0.25),(thunder, -0.75)];[b, acid, fire, poison]",
        "Serpent;[(cold, 0.5),(lightning, -0.25),(psychic, -0.5)];[fire]",
        "Pepper Rex;[(fire, 0.5),(cold, -0.5),(psychic, -0.5),(b, 0.25)];[]",
        "Lava Lurk;[(cold, -0.5)];[fire]",
        "Hot Head;[(cold, -0.5)];[fire]",
        "Magma Sprite;[(s, 0.25),(p, 0.25),(b, 0.25),(cold, -1)];[fire]",
        "Magma Duggy;[(b, -0.25), (fire, 0.75)];[]",
        "Magma Sparker;[(s, 0.5),(p, 0.5),(b, 0.5),(cold, -1)];[fire]",
        "Dwarvish Sentry;[(p, -0.25), (fire, 0.5)];[s, b]",
        "Shadow Sniper;[(s, 0.5),(p, 0.5),(b, 0.5),(radiant, -1)];[necrotic, poison]",
        "Spider;[(b, -0.25),(p, 0.25)];[poison]",
        "Royal Serpent;[(cold, 0.5), (psychic, -0.25)];[fire]",
        "Blue Squid;[(cold, 0.25), (p, -0.25), (lightning, -0.5)];[]"
    };

    internal static readonly string CURSED_DOLL_RESISTANCES = "[(radiant, -1)];[s, p, b, poison, psychic, necrotic]";

    internal static readonly string SKELETON_MAGE_RESISTANCES = "[(p, 0.25),(b, -0.1),(radiant, -0.5),(fire, 0.25),(cold, 0.5)];[poison]";

    internal static readonly string[] MONSTER_PROJECTILES =
    {
        "Putrid Ghost;[(poison, 1)]",
        "Squid Kid;[(fire, 1)]",
        "Skeleton;[(b, 1)]",
        "Lava Lurk;[(fire, 1)]",
        "Shadow Sniper;[(p, 1)]",
        "Green Slime;[(acid, 1)]",
        "Frost Jelly;[(acid, 0.5), (cold, 0.5)]",
        "Sludge;[(acid, 0.5), (fire, 0.5)]",
        "Shadow Guy;[(necrotic, 1)]"
    };

    internal static readonly string SKELETON_MAGE_PROJECTILE_DAMAGE = "[(cold, 1)]";

    internal static readonly string PEPPER_REX_FIRE_BREATH_DAMAGE = FIRE_DIST;

    internal static readonly string THORNS_RING_DAMAGE = "[(p, 1)]";

    internal static readonly string BURN_DAMAGE = FIRE_DIST;

    internal static readonly string[] SLINGSHOT_PROJECTILES =
    {
        "(O)766;[(acid, 1)]",
        "(O)386;[(b, 0.5),(force, 0.5)]"
    };

    internal static readonly string[] TRINKET_PROJECTILES =
    {
        "(TR)MagicQuiver;[(p, 0.5),(force, 0.5)]"
    };

    internal static readonly string[] SPRITE_TO_TRINKET =
    {
        "16;(TR)MagicQuiver"
    };

    internal static readonly string[] MONSTER_DAMAGE =
    {
        "Green Slime;[(acid, 1)]",
        "Frost Jelly;[(acid, 0.5),(cold, 0.5)]",
        "Sludge;[(acid, 0.5),(fire, 0.5)]",
        "Prismatic Slime;[(acid, 0.5),(force, 0.5)]",
        "Tiger Slime;[(acid, 0.5),(poison, 0.5)]",
        "Bat;[(p, 1)]",
        "Frost Bat;[(p, 0.5),(cold, 0.5)]",
        "Lava Bat;[(p, 0.5),(fire, 0.5)]",
        "Iridium Bat;[(p, 0.25),(force, 0.75)]",
        "Haunted Skull;[(necrotic, 1)]",
        "Dust Spirit;[(b, 1)]",
        "Stone Golem;[(b, 1)]",
        "Wilderness Golem;[(b, 0.5),(s, 0.5)]",
        "Iridium Golem;[(thunder, 0.5),(force, 0.5)]",
        "Grub;[(b, 1)]",
        "Fly;[(p, 0.5),(poison, 0.5)]",
        "Ghost;[(force, 1)]",
        "Carbon Ghost;[(force, 1)]",
        "Putrid Ghost;[(force, 0.5),(poison, 0.5)]",
        "Duggy;[(b, 1)]",
        "Rock Crab;[(b, 1)]",
        "Truffle Crab;[(b, 1)]",
        "Iridium Crab;[(force, 1)]",
        "Stick Bug;[(s, 1)]",
        "False Magma Cap;[(b, 1)]",
        "Squid Kid;[(fire, 1)]",
        "Skeleton Warrior;[(b, 1)]",
        "Shadow Brute;[(psychic, 0.5), (b, 0.5)]",
        "Shadow Shaman;[(psychic, 1)]",
        "Skeleton;[(b, 1)]",
        "Metal Head;[(b, 1)]",
        "Spiker;[(p, 1)]",
        "Bug;[(p, 1)]",
        "Mummy;[(necrotic, 1)]",
        "Big Slime;[(acid, 1)]",
        "Serpent;[(p, 1)]",
        "Pepper Rex;[(b, 1)]",
        "Lava Lurk;[(fire, 1)]",
        "Hot Head;[(fire, 0.5),(b, 0.5)]",
        "Magma Sprite;[(fire, 1)]",
        "Magma Duggy;[(b, 0.5),(fire, 0.5)]",
        "Magma Sparker;[(fire, 1)]",
        "Dwarvish Sentry;[(lightning, 1)]",
        "Shadow Sniper;[(psychic, 0.5),(b, 0.5)]",
        "Spider;[(poison, 1)]",
        "Royal Serpent;[(p, 0.5), (radiant, 0.5)]",
        "Blue Squid;[(b, 1)]"
    };

    internal static readonly string[] WEAPON_DAMAGE =
    {
        "(T)Axe;[(s, 0.5),(b, 0.5)]",
        "(T)CopperAxe;[(s, 0.5),(b, 0.5)]",
        "(T)SteelAxe;[(s, 0.5),(b, 0.5)]",
        "(T)GoldAxe;[(s, 0.5),(b, 0.5)]",
        "(T)IridiumAxe;[(s, 0.5),(b, 0.5)]",
        "(T)Pickaxe;[(p, 1)]",
        "(T)CopperPickaxe;[(p, 1)]",
        "(T)SteelPickaxe;[(p, 1)]",
        "(T)GoldPickaxe;[(p, 1)]",
        "(T)IridiumPickaxe;[(p, 1)]",
        "(W)47;[(s, 1)]",
        "(W)53;[(s, 1)]",
        "(W)66;[(s, 1)]",
        "(W)0;[(s, 1)]",
        "(W)1;[(s, 1)]",
        "(W)2;[(s, 0.5),(necrotic, 0.5)]",
        "(W)3;[(s, 0.25),(radiant, 0.75)]",
        "(W)4;[(s, 0.5),(force, 0.5)]",
        "(W)5;[(s, 1)]",
        "(W)6;[(s, 0.5),(b, 0.5)]",
        "(W)7;[(s, 1)]",
        "(W)8;[(s, 1)]",
        "(W)9;[(s, 0.5),(fire, 0.5)]",
        "(W)10;[(s, 0.5),(b, 0.5)]",
        "(W)11;[(s, 0.5),(p, 0.5)]",
        "(W)12;[(s, 0.5),(b, 0.5)]",
        "(W)13;[(poison, 0.5),(acid, 0.5)]",
        "(W)14;[(s, 0.25),(b, 0.25),(cold, 0.25),(lightning, 0.25)]",
        "(W)15;[(s, 0.5),(acid, 0.5)]",
        "(W)16;[(p, 1)]",
        "(W)17;[(p, 1)]",
        "(W)18;[(p, 1)]",
        "(W)19;[(p, 0.5),(psychic, 0.5)]",
        "(W)20;[(p, 1)]",
        "(W)21;[(p, 1)]",
        "(W)22;[(p, 0.5),(thunder, 0.5)]",
        "(W)23;[(p, 0.5),(force, 0.5)]",
        "(W)24;[(b, 1)]",
        "(W)25;[(b, 1)]",
        "(W)26;[(b, 0.75),(poison, 0.25)]",
        "(W)27;[(b, 1)]",
        "(W)28;[(b, 1)]",
        "(W)29;[(b, 0.5),(force, 0.5)]",
        "(W)30;[(b, 1)]",
        "(W)31;[(b, 1)]",
        "(W)35;[(p, 1)]",
        "(W)36;[(b, 1)]",
        "(W)37;[(b, 1)]",
        "(W)38;[(b, 0.75),(thunder, 0.25)]",
        "(W)39;[(s, 1)]",
        "(W)40;[(p, 1)]",
        "(W)41;[(b, 1)]",
        "(W)42;[(lightning, 1)]",
        "(W)43;[(s, 1)]",
        "(W)44;[(s, 1)]",
        "(W)45;[(p, 0.5), (necrotic, 0.5)]",
        "(W)46;[(b, 1)]",
        "(W)48;[(s, 0.25),(cold, 0.75)]",
        "(W)49;[(p, 1)]",
        "(W)50;[(s, 1)]",
        "(W)51;[(p, 1)]",
        "(W)52;[(s, 0.5),(b, 0.5)]",
        "(W)54;[(s, 1)]",
        "(W)55;[(p, 1)]",
        "(W)56;[(b, 0.5),(thunder, 0.5)]",
        "(W)57;[(s, 0.5),(p, 0.5)]",
        "(W)58;[(s, 0.5),(p, 0.5)]",
        "(W)59;[(s, 0.5),(b, 0.5)]",
        "(W)60;[(s, 1)]",
        "(W)61;[(p, 0.5),(force, 0.5)]",
        "(W)62;[(s, 0.5),(fire, 0.5)]",
        "(W)63;[(s, 0.5),(lightning, 0.5)]",
        "(W)64;[(b, 0.5),(radiant, 0.5)]",
        "(W)65;[(s, 0.5),(psychic, 0.5)]"
    };

    internal static readonly string[] CLOTHES_RESISTANCES =
    {
        "(B)504;[(b, 1)]",
        "(B)505;[(acid, 1),(b, 0.5),(lightning, 1),(thunder, 1)]",
        "(B)506;[(s, 0.5),(p, 0.25),(b, 1)]",
        "(B)507;[(s, 0.5),(p, 0.25),(b, 0.5)]",
        "(B)508;[(s, 1),(p, 1),(b, 1)]",
        "(B)509;[(b, 0.75),(s, 0.25),(cold, 0.5)]",
        "(B)510;[(b, 1),(cold, 1),(fire, 0.5)]",
        "(B)511;[(necrotic, 1),(psychic, 1),(s, 0.25),(p, 0.25),(b, 0.25)]",
        "(B)512;[(fire, 1),(cold, 0.5),(b, 0.25)]",
        "(B)513;[(force, 1),(radiant, 1),(s, 0.25),(b, 0.25)]",
        "(B)514;[(force, 0.25),(radiant, 0.25),(s, 0.75),(p, 0.75),(b, 0.75)]",
        "(B)515;[(s, 0.5),(p, 0.25),(b, 1)]",
        "(B)804;[(fire, 1),(cold, 1),(poison, 1),(psychic, 1),(s, 0.5),(b, 0.5),(p, 0.5)]",
        "(B)806;[(poison, 1), (psychic, 0.75)]",
        "(B)853;[(fire, 1),(force, 0.75),(psychic, 1),(b, 0.25)]",
        "(B)854;[(cold, 1),(lightning, 1),(p, 1)]",
        "(B)855;[(p, 1),(fire, 1),(b, 1),(s, 1)]",
        "(B)878;[(p, 1),(b, 1),(acid, 1)]",
        "(P)5;[(fire, 0.5)]",
        "(P)15;[(psychic, 0.5)]",
        "(P)998;[(force, 0.5), (radiant, 0.5)]",
        "(P)999;[(force, 0.5), (radiant, 0.5)]",
        "(S)1127;[(s, 0.5),(b, 0.5),(p, 0.5)]",
        "(S)1148;[(s, 0.5),(b, 0.5),(p, 0.5)]",
        "(S)1149;[(s, 0.25),(b, 0.25),(p, 0.25)]",
        "(S)1150;[(s, 0.5),(b, 0.5),(p, 0.5),(fire, 0.25)]",
        "(S)1151;[(s, 0.5),(b, 0.5),(p, 0.5),(force, 0.5)]",
        "(S)1179;[(force, 0.75)]",
        "(S)1223;[(poison, 1)]",
        "(S)1260;[(acid, 0.5), (lightning, 0.5)]",
        "(S)1997;[(force, 1), (b, 1)]",
        "(S)1998;[(radiant, 1)]",
        "(S)1999;[(necrotic, 1)]",
        "(S)MysteryShirt;[(psychic, 1)]",
        "(H)27;[(b, 0.25)]",
        "(H)41;[(thunder, 0.25)]",
        "(H)42;[(poison, 0.25)]",
        "(H)50;[(s, 0.25),(b, 0.25),(p, 0.25)]",
        "(H)51;[(s, 0.25),(b, 0.25),(p, 0.25)]",
        "(H)60;[(force, 0.25)]",
        "(H)67;[(necrotic, 0.25), (radiant, 0.25)]",
        "(H)75;[(s, 0.25),(b, 0.25)]",
        "(H)82;[(force, 0.25)]",
        "(H)86;[(force, 0.25)]",
        "(H)MysteryHat;[(psychic, 0.25)]",
        "(H)InfinityCrown;[(psychic, 0.25), (radiant, 0.25)]",
    };
}