namespace VIZCommunicator
{
    public interface iGetData
    {
        string getTeamLogo(string teamname);
        string getPlayerPhoto(string teamname, string playername);
        string getPlayerHsPhoto(string teamname, string playername);
        string getPlayerActionPhoto(string teamname, string playername);
        string getTeamnameLayout(string teamname);
    }
}
