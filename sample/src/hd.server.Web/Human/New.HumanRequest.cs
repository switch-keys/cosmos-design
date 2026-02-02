namespace hd.server.Web.Human;

public class NewHumanRequest
{
    public const string Route = "/human";

    public string BirthPlace { get; set; }
    public string CurrentPlace { get; set; }
    public int BirthDay { get; set; }
    public int BirthMonth { get; set; }
    public int BirthYear { get; set; }
    public int BirthHour { get; set; }
    public int BirthMinute { get; set; }
    public int BirthSecond { get; set; }

    public DateTime BirthDate => new(BirthYear, BirthMonth, BirthDay, BirthHour, BirthMinute, BirthSecond);
}
