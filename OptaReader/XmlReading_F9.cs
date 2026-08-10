using System;
using System.IO;
using System.Linq;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    //Scores
    public partial class COptaReader
    {
        public TeamStats ReadMatchResult(string file,int typ,string id)
        {
            //typ=0 Goals, typ=1 Team, typ=2 Player
            try
            {
                TeamStats os =new TeamStats();
                if(!File.Exists(file))
                {
                    return os;
                }
                XmlDocument doc = new XmlDocument();

                doc.Load(file);
                XmlElement root = doc.DocumentElement;
                XmlNode node;
                string tid="";
                
                if (root != null)
                    node = root.ChildNodes[0];
                else
                {
                    return os;
                }
                
                foreach (XmlNode md in node.ChildNodes)
                {
                    if (md.Name == "MatchData")
                    {
                        os.GoalHome = os.GoalAway = 0;
                        foreach (XmlNode td in md.ChildNodes)
                        {
                            if (td.Name == "TeamData")
                            {
                                bool ishome = !(td.Attributes != null && td.Attributes["Side"].InnerText != "Home");
                                if (td.Attributes != null && td.Attributes["TeamRef"] != null)
                                {
                                    tid = GetAttribute(td,"TeamRef");
                                }
                                foreach (XmlNode tde in td.ChildNodes)
                                {
                                    if(tde.Name=="Goal")
                                    {
                                        if (ishome)
                                            os.GoalHome++;
                                        else
                                            os.GoalAway++;
                                        StatsGoal g = new StatsGoal {IsHome = ishome};
                                        g.Time = GetAttribute(tde, "Time");
                                        try
                                        {
                                            if (tde.Attributes != null)
                                            {
                                                g.Player = GetAttribute(tde,"PlayerRef");
                                                g.Goaltime = getTimefromTimeStamp(GetAttribute(tde,"TimeStamp"));
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            // ignored
                                        }

                                        os.Goals.Add(g);
                                    }
                                    if(typ==1 && tid==id) //Team
                                    {
                                        if(tde.Name=="Stat" && tde.Attributes != null)
                                        {
                                            StatsLine osl = new StatsLine
                                                                {
                                                                    Typ = tde.Attributes["Type"].InnerText,
                                                                };
                                            try
                                            {
                                                osl.Value = IntParse(tde.InnerText);
                                            }
                                            catch (Exception)
                                            {
                                                osl.Value = 0;
                                            }
                                            os.Stats.Add(osl);
                                        }
                                    }
                                    if (typ == 0) continue;
                                    if (tde.Name != "PlayerLineUp") continue;
                                    foreach (XmlNode player in tde.ChildNodes)
                                    {
                                        if (player.Attributes != null && player.Attributes["PlayerRef"].InnerText == id || player.Attributes != null &&  typ == 1 && tid == id)
                                        {
                                            foreach (XmlNode stat in player.ChildNodes)
                                            {
                                                if (stat.Name != "Stat") continue;
                                                if (stat.Attributes != null && stat.Attributes["Type"] == null) continue;
                                                if (typ == 1 && stat.Attributes["Type"].InnerText!="fouls")
                                                    continue;
                                                if (stat.Attributes != null)
                                                {
                                                    StatsLine osl = new StatsLine
                                                                    {
                                                                        Typ = GetAttribute(stat,"Type"),
                                                                        Id = GetAttribute(stat,"PlayerRef")
                                                                    };
                                                    try
                                                    {
                                                        osl.Value =IntParse(stat.InnerText);
                                                    }
                                                    catch (Exception)
                                                    {
                                                        osl.Value = 0;
                                                    }
                                                    os.AddPlayerStat(osl.Id, osl);
                                                    if (typ == 1)
                                                        break;
                                                }
                                            }
                                        }
                                    }
                                }
                               
                            }
                        }
                    }
                }
                os.Goals.Sort(CompareTimestamp);
                return os;
            }
            catch (Exception)
            {
                return new TeamStats();
            }
        }

        public void ReadGames_F9(string path, int matchday)
        {
            try
            {
                Games.Clear();

                string[] files = Directory.GetFiles(path, "*-matchresults.xml");
                foreach (string file in files)
                {
                    //if (!file.Contains("-matchresults")) continue;
                    try
                    {
                        XmlDocument doc = new XmlDocument();

                        doc.Load(file);
                        XmlElement root = doc.DocumentElement;
                        XmlNode game;
                        if (root != null)
                            game = root.ChildNodes[0];
                        else
                        {
                            continue;
                        }
                        Game ga = new Game {File = file};
                        foreach (XmlNode game2 in game.ChildNodes)
                        {
                            if(game2.Name=="Competition")
                            {
                                ga.CompetitionId = IntParse(game2.Attributes["uID"].InnerText.Remove(0,1));
                                foreach (XmlNode node in game2.ChildNodes.Cast<XmlNode>().Where(node => node.Name=="Stat"))
                                {
                                    if(node.Attributes != null && (node.Attributes["Type"]!=null && node.Attributes["Type"].InnerText=="matchday"))
                                    {
                                        ga.MatchDay = IntParse(node.InnerText);
                                    }
                                    if (node.Attributes != null && (node.Attributes["Type"] != null && node.Attributes["Type"].InnerText == "season_id"))
                                    {
                                        ga.SeasonID = IntParse(node.InnerText);
                                    }
                                }
                            }
                            if (game2.Name == "MatchData")
                            {
                                foreach (
                                    XmlNode game3 in
                                        game2.ChildNodes.Cast<XmlNode>().Where(game3 => game3.Name == "TeamData"))
                                {
                                    if (game3.Attributes != null && game3.Attributes["Side"].InnerText == "Home")
                                    {
                                        ga.HomeId = IntParse(game3.Attributes["TeamRef"].InnerText.Remove(0, 1));
                                        ga.Home = GetTeamname(ga.HomeId);
                                    }
                                    else
                                    {
                                        ga.GuestId = IntParse(game3.Attributes["TeamRef"].InnerText.Remove(0, 1));
                                        ga.Guest = GetTeamname(ga.GuestId);
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(ga.Home) && !string.IsNullOrEmpty(ga.Guest))
                                break;
                            if(game2.Name=="Team")
                            {
                                if(IntParse(game2.Attributes["uID"].InnerText.Remove(0,1))==ga.HomeId)
                                {
                                    ga.Home = game2["Name"].InnerText;
                                }
                                if (IntParse(game2.Attributes["uID"].InnerText.Remove(0, 1)) == ga.GuestId)
                                {
                                    ga.Guest = game2["Name"].InnerText;
                                }
                            }
                        }
                    
                    
                        ga.Text = ga.Home + " - " + ga.Guest;
                        if(matchday==0 ||ga.MatchDay==matchday)
                            Games.Add(ga);

                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
                Games.Sort();
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}