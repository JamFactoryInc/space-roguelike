

namespace SpaceRoguelike.Assets;

public readonly record struct AssetId
{
    private readonly string domain;
    private readonly string id;

    public string Domain => domain;
    public string Id => id;

    public AssetId(string domain, string id)
    {
        this.domain = domain;
        this.id = id;
    }

    public bool IsBase => domain == "base";

    public static AssetId Base(string literalId) => new("base", literalId);

    public override string ToString() => $"{this.domain}:{this.id}";
}