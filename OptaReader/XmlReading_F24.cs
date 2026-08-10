using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;
using OptaReader.Opta;
using OptaReader.Events;

namespace OptaReader
{
    public partial class COptaReader
    {
        public event EventHandler StartF24Reading;
        public event EventHandler FinishF24Reading;

        public event EventHandler FinishF24GamesReading;

        private Thread _readingF24;
        private Thread _readingGamesF24;
        
        private const string Debugs = "277";
        private bool _eventsadded;

        //private object _lock =new object();
        
        
        public void ReadEventdata(string file,string matchid)
        {
            Eventfromgames.Clear();
            Eventfromgames.Add(matchid);
            _currentfileF24 = file;
            _eventsadded = false;
            _readingF24 = new Thread(ThreadRefresh) { IsBackground = true };
            _readingF24.Start();
        }

        public void AddMatchdata(string file, string matchid)
        {

            Eventfromgames.Add(matchid);
            _currentfileF24 = file;
            _eventsadded = true;
            /*_readingF24 = new Thread(ThreadRefresh) { IsBackground = true };
            _readingF24.Start();*/
            ThreadRefresh();
        }

        public bool MatchinEventList(string matchid)
        {
            return Eventfromgames.Any(id => id == matchid);
        }

        public void ReadEventdata()
        {
            _readingF24 = new Thread(ThreadRefresh) {IsBackground = true};
            _readingF24.Start();
        }

        public void ReadGames_F24(string filterid, string filteryear,int matchday)
        {
            Games.Clear();
            //if (string.IsNullOrEmpty(path))
            //    return;
            _matchdayfilter = matchday;
            _gamefilter = "f24-*.xml";
            if (!string.IsNullOrEmpty(filterid) && !string.IsNullOrEmpty(filteryear))
            {
                _gamefilter = string.Format("f24-{0}-{1}-*.xml",filterid,filteryear);
            }
            else if(!string.IsNullOrEmpty(filterid))
            {
                _gamefilter = string.Format("f24-{0}-*.xml", filterid);
            }
            else if (!string.IsNullOrEmpty(filteryear))
            {
                _gamefilter = string.Format("f24-*-{0}-*.xml", filteryear);
            }

            _readingGamesF24 = new Thread(ThreadReadGames) {IsBackground = true};
            _readingGamesF24.Start();
        }
        
        private void ThreadRefresh()
        {
            _lasterror = "";
            try
            {
               
                if (string.IsNullOrEmpty(_currentfileF24))
                {
                    return;
                }
                //DateTime filedate = File.GetLastWriteTime(_currentfile_f24);
                //DateTime tempeventtime=new DateTime(1900,1,1);
                
                /*if (filedate <= _lastfiletime)
                {
                    //_loadreadytimer.Start();
                    return;
                }*/
                //_loadingtimer.Start();
                if (StartF24Reading != null)
                    StartF24Reading(this, null);
                XmlDocument doc = new XmlDocument();

                doc.Load(_currentfileF24);
                XmlElement root = doc.DocumentElement;
                XmlNode game;

                if (root != null)
                    game = root.ChildNodes[0];
                else
                {
                    return;
                }
                if (!_eventsadded)
                {
                    if (Firstrefresh)
                    {
                        //Firstrefresh = false;
                        SetTeam(game);
                        Teamawayplayer.Clear();
                        Teamhomeplayer.Clear();
                    }
                    Eventlist.Clear();
                    _goalhome = _goalaway = 0;
                }
                else
                {
                    _tempeventlist.Clear();
                    _firstrefresh = false;
                }
                foreach (XmlNode daten in game.ChildNodes)
                {
                    //DateTime eventtime = DateTime.Parse(daten.Attributes["timestamp"].InnerText);
                    if (daten.Attributes == null) continue;
                    string eventid = daten.Attributes["type_id"].InnerText;
                    // if (eventtime <= _lasteventtime && eventid!="43")
                    //     continue;
                    //tempeventtime = eventtime;

                    if (Debugs == daten.Attributes["event_id"].InnerText)
                    {
                        //int kkk = 0;
                    }
                    switch (eventid)
                    {
                        case "1": //pass
                        case "2": //offside Pass
                            AddPass(daten); //1
                            break;
                        case "13": //miss
                        case "14": //post
                        case "15": //attempt save
                        case "16": //goal
                            AddGoalshots(daten); //16
                            break;
                        case "41": //clear punch
                            AddDefaultEvent(daten,false);
                            break;
                        case "43": //delete Event
                        case "84": //Deleted After Review
                            DeleteEvent(daten);
                            break;
                        case "3": //take on
                        case "4": //foul
                        case "7": //tackel won
                        case "44": //aerial
                        case "45": //tackel lost challenge                     
                        case "50": //tackel lose
                        case "54": //GK smother
                            AddTackel(daten);
                            break;
                        case "8": //interception
                            AddDefaultEvent(daten,false);
                            break;
                        case "34": //team setup 
                            if(Firstrefresh)
                                ReadingTeamData(daten);
                            break;
                            //case "51":  //Error
                            //    AddDefaultEvent(daten);
                            //    break;
                        case "18":
                        case "19": //Substitute
                            Substitute(daten);
                            break;                       
                        case "10": //save
                        case "11": //GK claim
                        case "12": //clear
                        case "42": //good Skill
                        case "49": //ball recovery
                        case "51": //error
                        case "52": //GK pickup 
                        case "53": //GK crossfail  
                        case "55": //Offside provoked  
                        case "56": //Shield Ball 
                        case "59": //Keeper Sweeper
                        case "60": //Chance missed 
                        case "61": //ball touch 
                        case "67": //50/50
                        case "69": //Failed to Block
                        case "72": //Caught Offside
                        case "74": //Blocked Pass 
                            AddDefaultEvent(daten,false);
                            break;
                        case "17": //cards
                            Card(daten);
                            break;
                        case "5": //out   
                        case "6": //cornerkick 
                        case "9": //obsolate                                                                                   
                        case "20": //player retired
                        case "21": //player return
                        case "22": //Player->GK
                        case "23": //GK->Player
                        case "24": //Condition change
                        case "25": //Official change
                        case "27":
                        case "28": //delay
                        case "30": //end
                        case "32": //start   
                        case "35": //Player change position
                        case "36": //Player change number
                        case "37": //EODC
                        case "38": //tmp Goal
                        case "39": //tmp attemp
                        case "40": //formation change                   
                        case "57": //Foul throw in
                        case "58": //GK Penalty                       
                        case "63": //tmp save
                        case "64": //resume 
                        case "65": //referee Decisions
                        case "66": //Possesion Data                        
                        case "68": //Ref Stop                        
                        case "70": //Injury Time
                        case "71": //Coach Setup                        
                        case "73": //DFL Event                       
                        case "75": //Delayed Start
                            //NA
                            break;
                        default:
                            Console.WriteLine("Unknow Event: " + eventid);
                            break;
                    }
                }

                //            frm_main.Title = "F24 Watcher";
                //_lasteventtime = tempeventtime;
                //_loadingtimer.Stop();
                //_loadreadytimer.Start();
                if (_eventsadded)
                {
                    foreach (EventMain eventMain in _tempeventlist)
                    {
                        Eventlist.Add(eventMain);
                    }
                }
                if (FinishF24Reading != null)
                    FinishF24Reading(this, null);
            }
            catch (Exception ecx)
            {
                _lasterror = ecx.Message;
            }
        }

        private void SetTeam(XmlNode teamdata)
        {
            if (teamdata.Attributes != null) _teamhomeid = IntParse(teamdata.Attributes["home_team_id"].InnerText);
            // IntParse(teamdata.Attributes["away_team_id"].InnerText);
        }

        private void ReadingTeamData(XmlNode node)
        {
            if (node.Attributes == null) return;
            int tid = IntParse(node.Attributes["team_id"].InnerText);
            string[] ids = new string[1];
            string[] nrs = new string[1];
            string[] split = { "," };
            int count = 0;

            foreach (XmlNode subnode in node.ChildNodes)
            {
                if (subnode.Attributes == null) continue;
                string qid = subnode.Attributes["qualifier_id"].InnerText;

                switch (qid)
                {
                    case "30":
                        ids = subnode.Attributes["value"].InnerText.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        break;
                    case "59":
                        nrs = subnode.Attributes["value"].InnerText.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        break;
                }
            }

            foreach (string id in ids)
            {
                Player p = new Player {Id = IntParse(id), Nr = nrs[count], Team = tid};
                if(count<11)
                    p.Active = true;
                count++;
                if (tid == _teamhomeid)
                {
                    Teamhomeplayer.Add(p);
                }
                else
                {
                    Teamawayplayer.Add(p);
                }

            }
            LoadCurrentTeamdata(tid);
        }

        private void Substitute(XmlNode node)
        {
            if (node.Attributes == null) return;
            string eventid = node.Attributes["type_id"].InnerText;
            int teamid = IntParse(node.Attributes["team_id"].InnerText);
            int minute = Int32.Parse(node.Attributes["min"].InnerText);
            int playerId=-1;
            try
            {
                playerId = IntParse(node.Attributes["player_id"].InnerText);
            }
            catch (Exception)
            {
                // ignored
            }

            foreach (Player player in teamid==_teamhomeid?Teamhomeplayer:Teamawayplayer)
            {
                if(player.Id==playerId)
                {
                    player.Active = eventid != "18";
                    if (eventid == "18")
                        player.TimeOut = minute;
                    else
                        player.TimeIn = minute;
                    break;
                }
            }
        }

        private void Card(XmlNode node)
        {
            if (node.Attributes == null) return;
            int teamid = IntParse(node.Attributes["team_id"].InnerText);
            int minute = Int32.Parse(node.Attributes["min"].InnerText);
            int playerId = -1;
            bool isout = false;
            try
            {
                playerId = IntParse(node.Attributes["player_id"].InnerText);
            }
            catch (Exception)
            {
                // ignored
            }

            foreach (XmlNode subnode in node.ChildNodes)
            {
                if (subnode.Attributes != null)
                {
                    string qid = subnode.Attributes["qualifier_id"].InnerText;
                    switch (qid)
                    {
                        case "32":
                        case "33":
                            isout = true;
                            break;
                    }
                }
            }

            if (!isout) return;
            foreach (Player player in (teamid == _teamhomeid ? Teamhomeplayer : Teamawayplayer).Where(player => player.Id == playerId))
            {
                player.Active = false;
                player.TimeOut = minute;
            }
        }

        private void ThreadReadGames()
        {
            if(!Directory.Exists(_datapath))
                return;
            Games.Clear();
            string[] files = Directory.GetFiles(_datapath, _gamefilter);
            foreach (string file in files)
            {
                //if (!file.Contains("f24-")) continue;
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
                    if (game.Attributes == null) continue;
                    int md = IntParse(game.Attributes["matchday"].InnerText);
                    string dt = game.Attributes["game_date"].InnerText;
                    string smd = "";
                    if (md > 0)
                    {
                        smd = string.Format(" ({0:00} ST)", md);
                    }

                    Game ga = new Game
                    {//" + game.Attributes["matchday"].InnerText + " ST.
                        File = file,
                        Text = GetCompetitionName(game.Attributes["competition_id"].InnerText) + " (" + GetTranslatetYear(game.Attributes["season_id"].InnerText) + ") " +
                               game.Attributes["home_team_name"].InnerText + " - " +
                               game.Attributes["away_team_name"].InnerText + smd,
                        Home = game.Attributes["home_team_name"].InnerText,
                        Guest = game.Attributes["away_team_name"].InnerText,
                        CompetitionId = IntParse(game.Attributes["competition_id"].InnerText),
                        HomeId = IntParse(game.Attributes["home_team_id"].InnerText),
                        GuestId = IntParse(game.Attributes["away_team_id"].InnerText),
                        SeasonID = IntParse(game.Attributes["season_id"].InnerText),
                        MatchId = game.Attributes["id"].InnerText,
                        MatchDay = md
                    };
                    ga.SetDateTime(dt);
                    if(_matchdayfilter<1 || _matchdayfilter==ga.MatchDay)    
                        Games.Add(ga);
                }
                catch (Exception)
                {
                    // ignored
                }
            }
            Games.Sort();
            if (FinishF24GamesReading != null)
                FinishF24GamesReading(this, null);
        }

        public void CopyGamesfrom_F24(List<Game> srcgames)
        {
            _games.Clear();
            foreach (Game optaGamese in srcgames)
            {
                _games.Add(optaGamese);
            }
        }
        
        public void AddGamesfrom_F24(Game srcgames)
        {
            _games.Add(srcgames);
        }

        public void Clear_F24()
        {
            _currentfileF24 = "";
            _eventlist.Clear();
            Teamawayplayer.Clear();
            Teamhomeplayer.Clear();
            _goalaway = _goalhome = 0;
            _teamhomeid = -1;
            Firstrefresh = true;
        }
    }
}