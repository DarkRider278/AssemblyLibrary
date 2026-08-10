using System;
using System.Drawing;
using System.Globalization;
using System.Xml;
using OptaReader.Events;

namespace OptaReader
{
    public partial class COptaReader
    {
        private void AddPass(XmlNode node)
        {
            try
            {
                if (node.Attributes != null)
                {
                    EventPass ev = new EventPass
                    {
                        TeamId = Int32.Parse(node.Attributes["team_id"].InnerText),
                        EventId = Int32.Parse(node.Attributes["event_id"].InnerText),
                        Minute = Int32.Parse(node.Attributes["min"].InnerText),
                        EventTyp = Int32.Parse(node.Attributes["type_id"].InnerText)
                    };
                
                    try
                    {
                        ev.PlayerId = Int32.Parse(node.Attributes["player_id"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        ev.Outcome = node.Attributes["outcome"].InnerText != "0";
                    }
                    catch (Exception)
                    {
                        ev.Outcome = false;
                    }

                    float sx = float.Parse(node.Attributes["x"].InnerText, CultureInfo.InvariantCulture);
                    float sy = float.Parse(node.Attributes["y"].InnerText, CultureInfo.InvariantCulture);
                    ev.StartP = Rotateandnormalized(new PointF(sx, sy));
                    try
                    {
                        ev.Eventtime = DateTime.Parse(node.Attributes["timestamp"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }


                    try
                    {
                        ev.Keypass = !string.IsNullOrEmpty(node.Attributes["keypass"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        ev.Assist = !string.IsNullOrEmpty(node.Attributes["assist"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    if (node.Attributes["type_id"].InnerText == "2")
                        ev.Offside = true;
                    float ex = 0, ey = 0;
                    foreach (XmlNode subnode in node.ChildNodes)
                    {
                        if (subnode.Attributes != null)
                        {
                            string qid = subnode.Attributes["qualifier_id"].InnerText;
                            try
                            {
                                switch (qid)
                                {
                                    case "1":
                                        ev.Longpass = true;
                                        break;
                                    case "2":
                                        ev.Wideplay = true;
                                        break;
                                    case "5":
                                        ev.Freekicktacken = true;
                                        break;
                                    case "6":
                                        ev.Corner = true;
                                        break;
                                    case "106":
                                        ev.AttackingPass = true;
                                        break;                                                      
                                    case "107":
                                        ev.Throwin = true;
                                        break;
                                    case "123":
                                        ev.Keeperthrow = true;
                                        break;
                                    case "124":
                                        ev.Goalkick = true;
                                        break;
                                    case "140":
                                        ex = float.Parse(subnode.Attributes["value"].InnerText, CultureInfo.InvariantCulture);
                                        break;
                                    case "141":
                                        ey = float.Parse(subnode.Attributes["value"].InnerText, CultureInfo.InvariantCulture);
                                        break;
                                    case "155":
                                        ev.Chipped = true;
                                        break;
                                    case "212":
                                        ev.Length = Double.Parse(subnode.Attributes["value"].InnerText,
                                            CultureInfo.InvariantCulture);
                                        break;
                                    case "213":
                                        ev.Angle = Double.Parse(subnode.Attributes["value"].InnerText,
                                            CultureInfo.InvariantCulture);
                                        break;    
                                    case "218":
                                        ev.Assist2Nd = true;
                                        break;                            
                                    default:
                                        if (!ev.Isignore(qid))
                                            Console.WriteLine("Unknow Qualifier Pass: " + qid);
                                        break;
                                }
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }
                    ev.EndP = Rotateandnormalized(new PointF(ex, ey));
                    ev.Zone = getZone(sx, sy);
                    if (_eventsadded)
                    {
                        _tempeventlist.Add(ev);
                    }
                    else
                    {
                        Eventlist.Add(ev);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void AddGoalshots(XmlNode node)
        {
            try
            {
                if (node.Attributes != null)
                {
                    EventGoalshots ev = new EventGoalshots
                    {
                        TeamId = Int32.Parse(node.Attributes["team_id"].InnerText),
                        EventId = Int32.Parse(node.Attributes["event_id"].InnerText),
                        Minute = Int32.Parse(node.Attributes["min"].InnerText),
                        EventTyp = Int32.Parse(node.Attributes["type_id"].InnerText)
                    };
                    try
                    {
                        ev.PlayerId = Int32.Parse(node.Attributes["player_id"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        ev.Outcome = node.Attributes["outcome"].InnerText != "0";
                    }
                    catch (Exception)
                    {
                        ev.Outcome = false;
                    }

                    float sx = float.Parse(node.Attributes["x"].InnerText, CultureInfo.InvariantCulture);
                    float sy = float.Parse(node.Attributes["y"].InnerText, CultureInfo.InvariantCulture);
                    ev.StartP = Rotateandnormalized(new PointF(sx, sy));
                    ev.Eventtime = DateTime.Parse(node.Attributes["timestamp"].InnerText);
                    string typ = node.Attributes["type_id"].InnerText;
                    if (typ == "15")
                        ev.Typ = Shottype.SAVE;
                    else if (typ == "14")
                        ev.Typ = Shottype.POST;
                    else if (typ == "13")
                        ev.Typ = Shottype.MISS;
                    else
                    {
                        if (!_eventsadded)
                        {
                            if (IntParse(node.Attributes["team_id"].InnerText) == _teamhomeid)
                                _goalhome = Goalhome + 1;
                            else
                                _goalaway = Goalaway + 1;
                        }
                    }

                    float ex = 0, ey = 0, egy = 0;
                    foreach (XmlNode subnode in node.ChildNodes)
                    {
                        string qid = subnode.Attributes["qualifier_id"].InnerText;
                        try
                        {
                            switch (qid)
                            {
                                case "56":
                                    //ev.Zone = subnode.Attributes["value"].InnerText.ToLower();
                                    break;
                                case "102":
                                    egy = float.Parse(subnode.Attributes["value"].InnerText, CultureInfo.InvariantCulture);
                                    break;
                                case "146":
                                    ex = float.Parse(subnode.Attributes["value"].InnerText, CultureInfo.InvariantCulture);
                                    break;
                                case "147":
                                    ey = float.Parse(subnode.Attributes["value"].InnerText, CultureInfo.InvariantCulture);
                                    break;
                                case "55":
                                    ev.RelatedeventID = int.Parse(subnode.Attributes["value"].InnerText,
                                        CultureInfo.InvariantCulture);
                                    break;
                                case "216":
                                    ev.RelatedeventID2 = int.Parse(subnode.Attributes["value"].InnerText,
                                        CultureInfo.InvariantCulture);
                                    break;
                                case "82":
                                    ev.Wasblock = true;
                                    break;
                                case "103":
                                    ev.Height = float.Parse(subnode.Attributes["value"].InnerText,
                                        CultureInfo.InvariantCulture);
                                    break;
                                default:
                                    if (!ev.Isignore(qid))
                                        Console.WriteLine("Unknow Qualifier Goalshot: " + qid);
                                    break;
                            }
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                    }
                    ev.EndP = ev.Typ == Shottype.SAVE
                        ? Rotateandnormalized(new PointF(ex, ey))
                        : Rotateandnormalized(new PointF(100, egy));

                    ev.Zone = getZone(sx, sy);
                    if (_eventsadded)
                    {
                        _tempeventlist.Add(ev);
                    }
                    else
                    {
                        Eventlist.Add(ev);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void DeleteEvent(XmlNode node)
        {
            if (node.Attributes != null)
            {
                int tid = Int32.Parse(node.Attributes["team_id"].InnerText);
                int eid = Int32.Parse(node.Attributes["event_id"].InnerText);

                /*foreach (XmlNode subnode in node.ChildNodes)
            {
                string qid = subnode.Attributes["qualifier_id"].InnerText;
                if(qid=="144")
                    tid = int.Parse(subnode.Attributes["value"].InnerText);
            }*/
                if (_eventsadded)
                {
                    if (eid != 0)
                    {
                        for (int i = 0; i < _tempeventlist.Count; i++)
                        {
                            if (_tempeventlist[i].EventId == eid && _tempeventlist[i].TeamId == tid)
                            {
                                _tempeventlist.RemoveAt(i);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    if(eid!=0)
                    {
                        for (int i = 0; i < Eventlist.Count;i++ )
                        {
                            if(Eventlist[i].EventId==eid && Eventlist[i].TeamId==tid)
                            {
                                Eventlist.RemoveAt(i);
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void AddTackel(XmlNode node)
        {
            try
            {
                if (node.Attributes != null)
                {
                    EventTackel ev = new EventTackel
                    {
                        TeamId = Int32.Parse(node.Attributes["team_id"].InnerText),
                        EventId = Int32.Parse(node.Attributes["event_id"].InnerText),
                        Minute = Int32.Parse(node.Attributes["min"].InnerText),
                        EventTyp = Int32.Parse(node.Attributes["type_id"].InnerText)
                    };
                    try
                    {
                        ev.PlayerId = Int32.Parse(node.Attributes["player_id"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        ev.Outcome = node.Attributes["outcome"].InnerText != "0";
                    }
                    catch (Exception)
                    {
                        ev.Outcome = false;
                    }

                    float sx = float.Parse(node.Attributes["x"].InnerText, CultureInfo.InvariantCulture);
                    float sy = float.Parse(node.Attributes["y"].InnerText, CultureInfo.InvariantCulture);

                    ev.StartP = Rotateandnormalized(new PointF(sx, sy));
                    ev.Eventtime = DateTime.Parse(node.Attributes["timestamp"].InnerText);

                    if (node.Attributes["type_id"].InnerText == "45" || node.Attributes["type_id"].InnerText == "50")
                        ev.WasLose = true;
                    ev.WasTackel = (node.Attributes["type_id"].InnerText == "50");
                    if (node.Attributes["type_id"].InnerText == "4" || node.Attributes["type_id"].InnerText == "3")
                    {
                        ev.WasLose = !ev.Outcome;
//                    ev.Outcome = false;
                        if (!ev.WasLose)
                            ev.WasTackel = true;
                    }
                    if (node.Attributes["type_id"].InnerText == "44")
                    {
                        ev.WasLose = !ev.Outcome;
                        //                   ev.Outcome = false;
                        ev.WasAir = true;
                    }
                    foreach (XmlNode subnode in node.ChildNodes)
                    {
                        if (subnode.Attributes != null)
                        {
                            string qid = subnode.Attributes["qualifier_id"].InnerText;
                            try
                            {
                                switch (qid)
                                {
                                    case "56":
                                        //ev.Zone = subnode.Attributes["value"].InnerText.ToLower();
                                        break;
                                    default:
                                        if (!ev.Isignore(qid))
                                            Console.WriteLine("Unknow Qualifier Tackel: " + qid);
                                        break;
                                }
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }
                    ev.Zone = getZone(sx, sy);
                    if (_eventsadded)
                    {
                        _tempeventlist.Add(ev);
                    }
                    else
                    {
                        Eventlist.Add(ev);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void AddDefaultEvent(XmlNode node,bool ignorcontact)
        {
            try
            {
                if (node.Attributes != null)
                {
                    EventMain ev = new EventMain
                    {
                        TeamId = Int32.Parse(node.Attributes["team_id"].InnerText),
                        EventId = Int32.Parse(node.Attributes["event_id"].InnerText),
                        Minute = Int32.Parse(node.Attributes["min"].InnerText),
                        EventTyp = Int32.Parse(node.Attributes["type_id"].InnerText),
                        IgnoreContact = ignorcontact
                    };
                    try
                    {
                        ev.PlayerId = Int32.Parse(node.Attributes["player_id"].InnerText);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        ev.Outcome = node.Attributes["outcome"].InnerText != "0";
                    }
                    catch (Exception)
                    {
                        ev.Outcome = false;
                    }
                    float sx = float.Parse(node.Attributes["x"].InnerText, CultureInfo.InvariantCulture);
                    float sy = float.Parse(node.Attributes["y"].InnerText, CultureInfo.InvariantCulture);
                    ev.StartP = Rotateandnormalized(new PointF(sx, sy));
                    ev.Eventtime = DateTime.Parse(node.Attributes["timestamp"].InnerText);
                    foreach (XmlNode subnode in node.ChildNodes)
                    {
                        try
                        {
                            if (subnode.Attributes != null)
                            {
                                string qid = subnode.Attributes["qualifier_id"].InnerText;

                                switch (qid)
                                {
                                    case "56":
                                        //ev.Zone = subnode.Attributes["value"].InnerText.ToLower();                               
                                        break;
                                }
                            }
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                    }
                    ev.Zone = getZone(sx, sy);
                    if (_eventsadded)
                    {
                        _tempeventlist.Add(ev);
                    }
                    else
                    {
                        Eventlist.Add(ev);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}