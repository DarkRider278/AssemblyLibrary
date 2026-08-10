using System;
using System.IO;
using System.Linq;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    public partial class COptaReader
    {
        public void ImportTeamdata(int tid)
        {
            string file = Path.Combine(_datapath, "srml-" + _competitionId + "-" + _seasonId + "-squads.xml");
            ImportTeamdata(file,tid);
        }

        public void ImportTeamdata(int competitionId, int seasonId, int tid)
        {
            string file = Path.Combine(_datapath, "srml-" + competitionId + "-" + seasonId + "-squads.xml");
            ImportTeamdata(file, tid);
        }
        public void ImportAllTeamdata()
        {
            Teams.Clear();
            string file = Path.Combine(_datapath, "srml-" + _competitionId + "-" + _seasonId + "-squads.xml");
            ImportTeamdata(file, -1);
        }
        public void ImportTeamdata(string file,int tid)
        {
            try
            {
                if(!File.Exists(file))
                    return;
                XmlDocument doc = new XmlDocument();
               
                doc.Load(file);
                //doc.Load(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_team.xml"));
                XmlElement root = doc.DocumentElement;
                XmlNode node;
                //Teams.Clear();
                if (root != null)
                {
                    node = root.ChildNodes[0];
                    for (int i = 0; i < root.ChildNodes.Count; i++)
                    {
                        node = root.ChildNodes[i];
                        if (node.Name == "SoccerDocument")
                            break;
                    }
                }
                else
                {
                    return;
                }
                _competitionName = GetAttribute(node, "competition_name");
                _competitionCode = GetAttribute(node, "competition_code");
                foreach (XmlNode t in node.ChildNodes)
                {
                    if(t.Name!="Team")
                        continue;
                    Team oteam = new Team
                    {
                        TeamID = IntParse(GetAttribute(t, "uID").Remove(0, 1)),
                        IDOrg = GetAttribute(t, "uID"),
                        ShortName = GetAttribute(t, "short_club_name")
                    };
                    if(tid>-1 && oteam.TeamID!=tid)
                        continue;
                    foreach (XmlNode tp in t.ChildNodes)
                    {
                        if (tp.Name == "Player")
                        {
                            Player oplayer = new Player
                            {
                                Id = IntParse(GetAttribute(tp, "uID").Remove(0, 1)),
                                IDOrg = GetAttribute(tp, "uID"),
                                Nr = "-1"
                            };


                            foreach (XmlNode pa in tp.ChildNodes)
                            {
                                if(pa.Name=="Name")
                                {
                                    oplayer.Name = pa.InnerText;
                                }
                                else if (pa.Name == "Position")
                                {
                                    oplayer.PlayPosition = pa.InnerText;
                                }
                                else if(pa.Name=="Stat")
                                {
                                    switch (GetAttribute(pa,"Type"))
                                    {
                                        case "jersey_num":
                                            oplayer.Nr = IntParse(pa.InnerText).ToString();
                                            break;
                                        case "last_name":
                                            oplayer.SureName = pa.InnerText;
                                            break;
                                        case "known_name":
                                            oplayer.Name = pa.InnerText;
                                            oplayer.KnowName = pa.InnerText;
                                            break;
                                        case "first_name":
                                            oplayer.ForeName = pa.InnerText;
                                            break;
                                        case "birth_date":
                                            oplayer.Birthdate = pa.InnerText;
                                            break;
                                        case "first_nationality":
                                            oplayer.Nationality = pa.InnerText;
                                            break;
                                    }
                                }
                            }
                            oteam.Players.Add(oplayer);
                        }
                        else if(tp.Name=="Name")
                        {
                            oteam.Name = tp.InnerText;
                        }
                        else if(tp.Name=="SYMID")
                        {
                            oteam.Symid = tp.InnerText;
                        }
                        else if(tp.Name=="TeamOfficial")
                        {
                            //if (pa.Attributes != null && pa.Attributes["Type"] != null && pa.Attributes["Type"].InnerText == "jersey_num")
                            {
                                if (tp.Attributes != null)
                                {
                                    Player oplayer = new Player
                                    {
                                        Id = IntParse(GetAttribute(tp,"uID").Remove(0,3)),
                                        IDOrg = GetAttribute(tp, "uID"),
                                        IsOfficial = true
                                        
                                    };
                                    //if (tp.Attributes["Type"]!=null) 
                                    var func = GetAttribute(tp,"Type");
                                    oplayer.Nr = string.IsNullOrEmpty(func) ? "OFF" : func;

                                    foreach (XmlNode pa in tp.ChildNodes[0].ChildNodes)
                                    {
                                        if (pa.Name == "Last")
                                        {
                                            oplayer.SureName = pa.InnerText;
                                        }
                                        else if (pa.Name == "First")
                                        {
                                            oplayer.ForeName = pa.InnerText;
                                        }
                                        else if (pa.Name == "BirthDate")
                                        {
                                            oplayer.Birthdate = pa.InnerText;
                                        }
                                    }
                                    oplayer.Name ="[O]"+ oplayer.ForeName + " " + oplayer.SureName;
                               
                                    oteam.Players.Add(oplayer);
                                }
                            }
                        }
                    }
                    oteam.Players.Sort(Comparison);
                    Teams.Add(oteam);
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void LoadCurrentTeamdata(int tid)
        {
            try
            {
                foreach (Team optaTeam in Teams)
                {
                    if (optaTeam.TeamID != tid) continue;
                    foreach (Player player in tid == _teamhomeid?Teamhomeplayer:Teamawayplayer)
                    {
                        foreach (Player optaPlayer in optaTeam.Players)
                        {
                            if(optaPlayer.Id==player.Id)
                            {
                                player.Name = optaPlayer.Name;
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

        public string GetTeamname(int tid)
        {
            foreach (Team optaTeam in _teams.Where(optaTeam => optaTeam.TeamID == tid))
            {
                return optaTeam.Name;
            }
            return "";
        }

        public Team GetTeam(int tid)
        {
            foreach (Team optaTeam in _teams.Where(optaTeam => optaTeam.TeamID == tid))
            {
                return optaTeam;
            }
            return new Team();
        }

        public string GetSymID(string teamname)
        {
            foreach (Team optaTeam in _teams.Where(optaTeam => optaTeam.Name == teamname))
            {
                return optaTeam.Symid;
            }
            return "";
        }

        public string GetPlayerNr(string teamname, string playername)
        {
            foreach (Player op in from optaTeam in _teams.Where(optaTeam => optaTeam.Name == teamname) from op in optaTeam.Players where op.Name==playername select op)
            {

                return op.Nr.Length<2?"0"+op.Nr:op.Nr;
            }
            return "";
        }
        /*public string getPlayerID(string teamname, string playername)
        {
            foreach (OptaPlayer op in from optaTeam in _teams.Where(optaTeam => optaTeam.Name == teamname) from op in optaTeam.Players where op.Name == playername select op)
            {
                return op.Id;
            }
            return "";
        }*/
        public int GetPlayerID2(int tid, string playername)
        {
            foreach (Player op in from optaTeam in _teams.Where(optaTeam => optaTeam.TeamID == tid) from op in optaTeam.Players where op.Name == playername select op)
            {
                return op.Id;
            }
            return -1;
        }

        public string GetPlayerNameFull(int tid, int pid)
        {
            foreach (Player op in from optaTeam in _teams.Where(optaTeam => optaTeam.TeamID == tid) from op in optaTeam.Players where op.Id == pid select op)
            {
                return op.Name;
            }
            return "";
        }
        public string GetPlayerName(int tid, int pid)
        {
            foreach (Player op in from optaTeam in _teams.Where(optaTeam => optaTeam.TeamID == tid) from op in optaTeam.Players where op.Id == pid select op)
            {
                return op.KnowName!=""?op.KnowName:op.SureName;
            }
            return "";
        }

    }
}
