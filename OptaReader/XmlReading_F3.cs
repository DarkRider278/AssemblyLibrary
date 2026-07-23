using System;
using System.IO;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    public partial class COptaReader
    {
        public void ReadStandings()
        {
            string file = Path.Combine(_datapath, "srml-" + _competitionId + "-" + _seasonId + "-standings.xml");
            ReadStandings(file);
        }
        public void ReadSeasonStandings()
        {
            string file = Path.Combine(_datapath, "srml-" + _competitionId + "-" + _seasonId + "-seasonstandings.xml");
            ReadStandings(file);
        }

        
        //F3 and F36
        public void ReadStandings(string file)
        {
            try
            {
                _standings.Clear();
                XmlDocument doc = new XmlDocument();

                doc.Load(file);
                XmlElement root = doc.DocumentElement;
                XmlNode node;

                if (root != null)
                    node = root.ChildNodes[0].ChildNodes[0];
                else
                {
                    return;
                }
                foreach (XmlNode c in node.ChildNodes)
                {
                    TeamStandings os = new TeamStandings {MatchDay = GetAttribute(c, "Matchday")};
                    foreach (XmlNode md in c.ChildNodes)
                    {
                        if (md.Name != "TeamRecord")
                            continue;
                        TeamStanding ost = new TeamStanding
                        {
                            TeamId = IntParse(GetAttribute(md, "TeamRef").Remove(0, 1)),
                            IDOrg = GetAttribute(md, "TeamRef")
                        };
                        foreach (XmlNode n in md.ChildNodes[0].ChildNodes)
                        {
                            switch (n.Name)
                            {
                                case "AwayAgainst":
                                    ost.GoalsAgainAway = IntParse(n.InnerText);
                                    break;
                                case "AwayDraw":
                                    ost.DrawAway = IntParse(n.InnerText);
                                    break;
                                case "AwayFor":
                                    ost.GoalsAway = IntParse(n.InnerText);
                                    break;
                                case "AwayLost":
                                    ost.LostAway = IntParse(n.InnerText);
                                    break;
                                case "AwayPlayed":
                                    ost.GamesAway = IntParse(n.InnerText);
                                    break;
                                case "AwayPoints":
                                    ost.PointsAway = IntParse(n.InnerText);
                                    break;
                                case "AwayPosition":
                                    ost.PosAway = IntParse(n.InnerText);
                                    break;
                                case "AwayWon":
                                    ost.WinAway = IntParse(n.InnerText);
                                    break;
                                case "HomeAgainst":
                                    ost.GoalsAgainHome = IntParse(n.InnerText);
                                    break;
                                case "HomeDraw":
                                    ost.DrawHome = IntParse(n.InnerText);
                                    break;
                                case "HomeFor":
                                    ost.GoalsHome = IntParse(n.InnerText);
                                    break;
                                case "HomeLost":
                                    ost.LostHome = IntParse(n.InnerText);
                                    break;
                                case "HomePlayed":
                                    ost.GamesHome = IntParse(n.InnerText);
                                    break;
                                case "HomePoints":
                                    ost.PointsHome = IntParse(n.InnerText);
                                    break;
                                case "HomePosition":
                                    ost.PosHome = IntParse(n.InnerText);
                                    break;
                                case "HomeWon":
                                    ost.WinHome = IntParse(n.InnerText);
                                    break;
                                case "Position":
                                    ost.Position = IntParse(n.InnerText);
                                    break;
                                case "StartDayPosition":
                                    try
                                    {
                                        ost.LastPosition = int.Parse(n.InnerText);
                                    }
                                    catch(Exception)
                                    {
                                        ost.LastPosition = -99;
                                    }
                                    break;

                            }
                        }
                        os.Standings.Add(ost);
                    }
                    _standings.Add(os);
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public TeamStandings GetStandings(int matchday=-1, int typ=0)
        {
            TeamStandings os;
            if (matchday == -1)
            {
                os = _standings[_standings.Count - 1];
                switch (typ)
                {
                    case 0:
                        os.Standings.Sort(ComparePosition);
                        break;
                    case 1:
                        os.Standings.Sort(ComparePositionHome);
                        break;
                    default:
                        os.Standings.Sort(ComparePositionAway);
                        break;
                }

                return os;
            }
            foreach (TeamStandings optaStandingse in _standings)
            {
                if (optaStandingse.MatchDay == matchday.ToString())
                {
                    os = optaStandingse;
                    switch (typ)
                    {
                        case 0:
                            os.Standings.Sort(ComparePosition);
                            break;
                        case 1:
                            os.Standings.Sort(ComparePositionHome);
                            break;
                        default:
                            os.Standings.Sort(ComparePositionAway);
                            break;
                    }

                    return os;
                }
            }

            return new TeamStandings();
        }
    }
}