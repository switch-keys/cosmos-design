namespace hd.server.Core.Models.HumanModel;
public class Center
{
    private Center(CenterId centerId, string name)
    {
        CenterId = centerId;
        Name = name;
    }
    public CenterId CenterId { get; private set; }
    public string Name { get; private set; }
    public static List<Center> ListAll()
    {
        var centers = new List<Center>
        {
            new(CenterId.Head, "Head"),
            new(CenterId.Ajna, "Ajna"),
            new(CenterId.Throat, "Throat"),
            new(CenterId.Identity, "Identity"),
            new(CenterId.Heart, "Heart"),
            new(CenterId.Sacral, "Sacral"),
            new(CenterId.Emotional, "Emotional"),
            new(CenterId.Spleen, "Spleen"),
            new(CenterId.Root, "Root"),
        };
        return centers;
    }
    public static Center Get(CenterId centerId)
        => ListAll().SingleOrDefault(c =>  c.CenterId == centerId);
}
public enum CenterId
{
    Head = 1,
    Ajna = 2,
    Throat = 3,
    Identity = 4,
    Heart = 5,
    Sacral = 6,
    Emotional = 7,
    Spleen = 8,
    Root = 9
}
