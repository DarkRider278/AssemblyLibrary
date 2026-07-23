using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    //Scores
    public partial class COptaReader
    {
        public void ImportSchedule()
        {
            string file = Path.Combine(_datapath, "srml-" + _competitionId + "-" + _seasonId + "-results.xml");
            ReadScores(file,0,true);
        }
        public void ReadScores(string file,int matchday, bool updategames)
        {
            try
            {
                string cid = "";
                string sid = "";
                XmlDocument doc = new XmlDocument();

                doc.Load(file);
                XmlElement root = doc.DocumentElement;
                XmlNode node;
                _scores.Clear();
                if(updategames)
                    _games.Clear();
                if (root != null)
                    node = root.ChildNodes[0];
                else
                {
                    return;
                }
                try
                {
                    if (node.Attributes != null)
                    {
                        cid = node.Attributes["competition_id"].InnerText;
                        sid = node.Attributes["season_id"].InnerText;
                    }
                }
                catch (Exception)
                {
                    // ignored
                }

                foreach (XmlNode md in node.ChildNodes)
                {
                    if(md.Name!="MatchData")
                        continue;
                    MatchResult mr=new MatchResult();
                    Game og=new Game();
                    mr.MId = GetAttribute(md,"uID").Remove(0, 1);
                    mr.IDOrg = GetAttribute(md, "uID");
                    og.MatchId = mr.IDOrg;
                    og.File =Path.Combine(_datapath,"srml-" + cid + "-" + sid + "-f"+mr.MId+"-matchresults.xml");
                    foreach (XmlNode n in md.ChildNodes)
                    {
                        if(n.Name=="MatchInfo")
                        {
                            mr.MDay = IntParse(GetAttribute(n,"MatchDay"));
                            mr.Status = GetAttribute(n,"Period");
                            og.MatchDay = mr.MDay;
                            mr.MatchWinner = GetAttribute(n,"MatchWinner");//.Remove(0, 1);
                            foreach (XmlNode n2 in n.ChildNodes)
                            {
                                if(n2.Name=="Date")
                                {
                                    mr.Date=DateTime.Parse(n2.InnerText);
                                    //og.Date = n2.InnerText;
                                    og.SetDateTime(n2.InnerText);
                                }
                            }
                        }
                        else if (n.Name == "Stat")
                        {
                            if (GetAttribute(n, "Type") == "City")
                            {
                                og.Place = n.InnerText;
                            }
                        }
                        else if(n.Name=="TeamData")
                        {
                            if(GetAttribute(n,"Side")=="Home")
                            {
                                mr.HomeId = IntParse(GetAttribute(n,"TeamRef").Remove(0, 1));
                                og.HomeId = mr.HomeId;
                                og.OrgHomeId = GetAttribute(n, "TeamRef");
                                og.Home = GetTeamname(og.HomeId);
                                if (n.Attributes["Score"] != null)
                                {
                                    mr.GoalHome = n.Attributes["Score"].InnerText;
                                    og.ScoreHome = IntParse(n.Attributes["Score"].InnerText);
                                }
                            }
                            else
                            {
                                mr.GuestId = IntParse(GetAttribute(n, "TeamRef").Remove(0, 1));
                                og.OrgGuestId = GetAttribute(n, "TeamRef");
                                og.GuestId =mr.GuestId;
                                og.Guest = GetTeamname(og.GuestId);
                                if (n.Attributes["Score"] != null)
                                {
                                    mr.GoalGuest = n.Attributes["Score"].InnerText;
                                    og.ScoreGuest = IntParse(n.Attributes["Score"].InnerText);
                                }
                            }
                        }
                    }
                    if (!updategames && (mr.MDay == matchday )&& (mr.GoalGuest == "-1" || mr.GoalHome == "-1"))
                    {
                        TeamStats  os = ReadMatchResult(og.File, 0, "");
                        if (os.GoalHome > -1 && os.GoalAway > -1)
                        {
                            mr.GoalHome = os.GoalHome.ToString(CultureInfo.InvariantCulture);
                            mr.GoalGuest = os.GoalAway.ToString(CultureInfo.InvariantCulture);
                            mr.Status = "FullTime";
                        }
                    }
                    _scores.Add(mr);
                    og.Text = og.Home + " - " + og.Guest;
                    if (matchday == 0 || og.MatchDay == matchday)
                        if (updategames)
                            Games.Add(og);
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public List<MatchResult> GetScores(int matchday)
        {
            List<MatchResult> list = _scores.Where(optaMatchResult => optaMatchResult.MDay == matchday).ToList();
            list.Sort(CompareDate);
            return list;
        }

        
    }
}