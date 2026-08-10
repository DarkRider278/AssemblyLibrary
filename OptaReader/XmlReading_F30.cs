using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    //Scores
    public partial class COptaReader
    {
        public List<TeamStats> ReadSeasonStats()
        {
            List<TeamStats> los=new List<TeamStats>();
            string[] files = Directory.GetFiles(_datapath, "seasonstats-" + _competitionId + "-" + _seasonId + "*.xml");
            XmlDocument doc = new XmlDocument();
            foreach (string file in files)
            {
                try
                {
                    doc.Load(file);
                    XmlElement root = doc.DocumentElement;
                    XmlNode node;
                    if (root != null)
                        node = root;
                    else
                        continue;
                    TeamStats os = new TeamStats();
                    
                    foreach (XmlNode md in node.ChildNodes)
                    {
                        if (md.Name == "Team")
                        {
                            string teamid = GetAttribute(md, "id");
                            if (!teamid.StartsWith("t"))
                                teamid = "t" + teamid;
                            os.IDOrg = teamid;
                            foreach (XmlNode td in md.ChildNodes)
                            {
                                if (td.Name == "Stat")
                                {
                                    if (td.Attributes != null)
                                    {
                                        StatsLine osl = new StatsLine
                                        {
                                            Typ = GetAttribute(td,"name"),                                     
                                        };
                                        try
                                        {
                                            osl.Value = IntParse(td.InnerText);
                                        }
                                        catch (Exception)
                                        {
                                            osl.Value = 0;
                                        }

                                        os.Stats.Add(osl);
                                    }
                                }
                                else if (td.Name == "Player")
                                {
                                    if (td.Attributes != null)
                                    {
                                        string playerid = GetAttribute(td, "player_id");
                                        if (!playerid.StartsWith("p"))
                                            playerid = "p" + playerid;
                                        foreach (XmlNode stat in td.ChildNodes)
                                        {
                                            if (stat.Name == "Stat")
                                            {
                                                if (stat.Attributes != null)
                                                {
                                                    StatsLine osl = new StatsLine
                                                    {
                                                        Typ = GetAttribute(stat,"name"),
                                                        Id=playerid
                                                    };
                                                    try
                                                    {
                                                        osl.Value = IntParse(stat.InnerText);
                                                    }
                                                    catch (Exception)
                                                    {
                                                        osl.Value = 0;
                                                    }

                                                    os.AddPlayerStat(playerid,osl);
                                                }
                                            }
                                        }
                                    }
                                }


                            }
                        }
                    }
                    los.Add(os);

                }
                catch (Exception)
                {
                    // ignored
                }
            }

            return los;
        }
        public TeamStats ReadSeasonStats(string tid,string pid="")
        {
            //typ=0 Goals, typ=1 Team, typ=2 Player
            try
            {
                TeamStats os =new TeamStats();
                XmlDocument doc = new XmlDocument();
                string file = "seasonstats-" + CompetitionID + "-" + SeasonID +"-" +tid+".xml";
                file = Path.Combine(_datapath, file);
                if (!File.Exists(file))
                    return os;
                doc.Load(file);
                XmlElement root = doc.DocumentElement;
                XmlNode node;
                
                if (root != null)
                    node = root;
                else
                {
                    return os;
                }
                foreach (XmlNode md in node.ChildNodes)
                {
                    if (md.Name == "Team")
                    {
                        foreach (XmlNode td in md.ChildNodes)
                        {
                            if (pid=="" && td.Name == "Stat")
                            {
                                if (td.Attributes != null && td.Attributes["name"] == null) continue;
                                if (td.Attributes != null)
                                {
                                    StatsLine osl = new StatsLine
                                        {
                                            Typ = td.Attributes["name"].InnerText,
                                        };
                                    try
                                    {
                                        osl.Value = IntParse(td.InnerText);
                                    }
                                    catch (Exception)
                                    {
                                        osl.Value = 0;
                                    }
                                    os.Stats.Add(osl);
                                }
                            }
                            else if(pid!= "" && td.Name == "Player")
                            {
                                string playerid = GetAttribute(td, "player_id");
                                if (!playerid.StartsWith("p"))
                                    playerid = "p" + playerid;
                                if(td.Attributes != null && playerid==pid)
                                {
                                    foreach (XmlNode stat in td.ChildNodes)
                                    {
                                        if (stat.Name == "Stat")
                                        {
                                            if (stat.Attributes != null && stat.Attributes["name"] != null)
                                            {
                                                StatsLine osl = new StatsLine
                                                                        {
                                                                            Typ = stat.Attributes["name"].InnerText

                                                                        };
                                                try
                                                {
                                                    osl.Value = IntParse(stat.InnerText);
                                                }
                                                catch (Exception)
                                                {
                                                    osl.Value = 0;
                                                }

                                                os.AddPlayerStat(playerid, osl);
                                            }
                                        }
                                    }
                                }
                            }    
                        }
                    }
                }
                return os;
            }
            catch (Exception)
            {
                return new TeamStats();
            }
        }

        public Scorers ReadScorer()
        {
            Scorers os =new Scorers();
            try
            {
                string[] files = Directory.GetFiles(_datapath, "seasonstats-" + _competitionId + "-" + _seasonId + "*.xml");
                foreach (string file in files)
                {
                    if (!file.Contains("seasonstats-")) continue;
                    try
                    {
                        XmlDocument doc = new XmlDocument();

                        doc.Load(file);
                        XmlElement root = doc.DocumentElement;
                        XmlNode team;
                        if (root != null)
                            team = root.ChildNodes[0];
                        else
                        {
                            continue;
                        }
                        if (team.Attributes != null)
                        {
                            string teamid = GetAttribute(team, "id");
                            if (!teamid.StartsWith("t"))
                                teamid = "t" + teamid;
                            foreach (XmlNode entry in team)
                            {
                                int goals = 0;
                                int matches = 0;
                                if(entry.Name=="Player")
                                {
                                    if (entry.Attributes != null)
                                    {
                                        string playerid = GetAttribute(entry, "player_id");
                                        if (!playerid.StartsWith("p"))
                                            playerid = "p" + playerid;
                                        foreach (XmlNode stat in entry.ChildNodes)
                                        {
                                            if (stat.Attributes != null)
                                                switch (stat.Attributes["name"].InnerText)
                                                {
                                                    case "Goals":
                                                        goals = IntParse(stat.InnerText);
                                                        break;
                                                    case "Games Played":
                                                        matches = IntParse(stat.InnerText);
                                                        break;
                                                }
                                        }
                                        if(goals!=0)
                                        {
                                            try
                                            {                                 
                                                ScorerLine osl = new ScorerLine
                                                                 {
                                                                     Team = teamid,
                                                                     Name = playerid,
                                                                     Goals = goals,
                                                                     Games = matches
                                                                 };
                                                os.Scorer.Add(osl); 
                                            }
                                            catch (Exception)
                                            {
                                                // ignored
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }

            os.Scorer.Sort(CompareScore);
            return os;
        }

        public TeamStats ReadStats(string statname)
        {
            TeamStats os = new TeamStats();
            try
            {
                string[] files = Directory.GetFiles(_datapath, "seasonstats-" + _competitionId + "-" + _seasonId + "*.xml");
                foreach (string file in files)
                {
                    if (!file.Contains("seasonstats-")) continue;
                    try
                    {
                        XmlDocument doc = new XmlDocument();

                        doc.Load(file);
                        XmlElement root = doc.DocumentElement;
                        XmlNode team;
                        if (root != null)
                            team = root.ChildNodes[0];
                        else
                        {
                            continue;
                        }
                        if (team.Attributes != null)
                        {
                            foreach (XmlNode entry in team)
                            {
                                int value = 0;
                                if (entry.Name == "Player")
                                {
                                    if (entry.Attributes != null)
                                    {
                                        string playerid = GetAttribute(entry, "player_id");
                                        if (!playerid.StartsWith("p"))
                                            playerid = "p" + playerid;
                                        foreach (XmlNode stat in entry.ChildNodes)
                                        {
                                            if(stat.Attributes != null && stat.Attributes["name"].InnerText==statname)
                                            {
                                                value = IntParse(stat.InnerText);
                                                break;
                                            }
                                    
                                        }
                                        if (value >-1)
                                        {
                                            StatsLine osl = new StatsLine
                                                                {
                                                                    Id = playerid,
                                                                    Value = value,
                                                                };
                                            os.AddPlayerStat(playerid, osl);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }

            //os.PlayerStats.Sort(CompareStats);
            return os;
        }
    }
}