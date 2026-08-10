using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using OptaReader.Opta;

namespace OptaReader
{
    partial class COptaReader
    {
        public void ReadPossesion(string gameid)
        {
            Possession op;
            try
            {
                XmlDocument doc = new XmlDocument();
                string file = "opta-"+gameid+"-possession.xml";
                file = Path.Combine(_datapath, file);
                if (!File.Exists(file))
                    return;
                doc.Load(file);
                XmlElement root = doc.DocumentElement;
                XmlNode node;
                _statpossession.Clear();
                if (root != null)
                    node = root;
                else
                {
                    return;
                }
                foreach (XmlNode pw in node.ChildNodes)
                {
                    string powave = pw.Attributes["Type"].InnerText;
                    foreach (XmlNode section in pw.ChildNodes)
                    {
                        switch (section.Name)
                        {
                            case "LastX":
                                continue;
                            case "Intervals":
                                foreach (XmlNode intvlen in section.ChildNodes)
                                {
                                    foreach (XmlNode intv in intvlen.ChildNodes)
                                    {
                                        op=new Possession();
                                        op.Typ = powave;
                                        op.Intervall=intv.Attributes["Type"].InnerText;
                                        foreach (XmlNode values in intv.ChildNodes)
                                        {
                                            switch (values.Name)
                                            {
                                                case "Away":
                                                    op.Away = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                                    break;
                                                case "Home":
                                                    op.Home = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                                    break;
                                                case "Middle":
                                                    op.Middle = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                                    break;
                                            }
                                        }
                                        _statpossession.Add(op);
                                    }    
                                }
                                break;
                            case "Overall":
                                op = new Possession();
                                op.Typ = powave;
                                op.Intervall = "0-90";
                                foreach (XmlNode values in section.ChildNodes)
                                {
                                    switch (values.Name)
                                    {
                                        case "Away":
                                            op.Away = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                            break;
                                        case "Home":
                                            op.Home = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                            break;
                                        case "Middle":
                                            op.Middle = float.Parse(values.InnerText, CultureInfo.InvariantCulture);
                                            break;
                                    }
                                }
                                _statpossession.Add(op);
                                break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public Possession GetPossession(PossessionType typ,int start,int end)
        {
            Possession op=new Possession();
            int m;
            if (start > -1)
            {
                m = start%5;
                if (start < 6)
                    start = 0;
                else
                    start = (start - m)+1;
                if (start < 0)
                    start = 0;
                m = end%5;
                if(m>0)
                    end = end + (5 - m);
                if (end > 90)
                    end = 90;
                /*intervall = end - start;
                if (intervall == 5 || intervall == 4 || intervall == 90)
                {
                    timefilter = start + "-" + end;
                }
                else if ((intervall == 45 || intervall == 44) && (start == 0 || start == 45))
                {
                    timefilter = start + "-" + end;
                }
                else if (intervall == 15 || intervall == 14)
                {
                    m = start%15;
                    if (m > 1)
                        calc = true;
                    else
                        timefilter = start + "-" + end;
                }
                else
                {
                    calc = true;
                }*/
            }
            else
            {
                start = 0;
                end = 90;
            }

            List<Possession> oplist=new List<Possession>();
            Possession top = null;
            int current=start;
            int count = end - start-(start==0?1:0);
            bool calcerror = false;
                

            while (current < end)
            {
                if (current == 0 && count >= 89)
                {
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == current + "-" + (current + 89 + (current == 0 ? 1 : 0))))
                    {
                        top = possession;
                        break;
                    }
                    if (top == null)
                    {
                        calcerror = true;
                        break;
                    }
                    oplist.Add(top);
                    current++;
                    current += 90;
                    count = end - current;
                }
                else if ((current == 0 || current == 46) && count >= 44)
                {
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == current + "-" + (current+ 44 +(current==0?1:0))))
                    {
                        top = possession;
                        break;
                    }
                    if (top == null)
                    {
                        calcerror = true;
                        break;
                    }
                    oplist.Add(top);
                    if (current == 0)
                        current++;
                    current += 45;
                    count = end - current;
                }
                else if ((current == 0 || current == 16 || current == 31 || current == 46 || current == 61 ||
                          current == 76) && count >=14)
                {
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == current + "-" + (current + 14 + (current == 0 ? 1 : 0))))
                    {
                        top = possession;
                        break;
                    }
                    if (top == null)
                    {
                        calcerror = true;
                        break;
                    }
                    oplist.Add(top);
                    if (current == 0)
                        current++;
                    current += 15;
                    count = end - current;
                }
                else if (count>=4)
                {
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == current + "-" + (current + 4 + (current == 0 ? 1 : 0))))
                    {
                        top = possession;
                        break;
                    }
                    if (top == null)
                    {
                        calcerror = true;
                        break;
                    }
                    oplist.Add(top);
                    if (current == 0)
                        current++;
                    current += 5;
                    count = end - current;
                }
            }

            count = oplist.Count;
            if (!calcerror && count>0)
            {
                foreach (Possession t in oplist)
                {
                    op.Home = op.Home + t.Home;
                    op.Away = op.Away + t.Away;
                    op.Middle = op.Middle + t.Middle;
                }
                op.Home = op.Home / count;
                op.Away = op.Away / count;
                op.Middle = op.Middle / count;
            }
            else
            {
                return op;
            }
      
            return op;
        }

        private Possession GetPossessionCalc(PossessionType typ,int intervall, int start, int end,bool nocalc)
        {
            Possession op=new Possession();
            Possession op1 = null;
            Possession op2 = null;
            Possession op3 = null;
            int m;
            int tint1;
            int tint2;
            if (intervall < 14)
            {
                tint1 = start + 5 - (start == 0 ? 0 : 1);
                foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                {
                    op1 = possession;
                    break;
                }
                tint2 = end - 4;
                foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                {
                    op2 = possession;
                    break;
                }
                if (op1 == null || op2 == null)
                    return op;
                op.Home = (op1.Home + op2.Home) / (nocalc?1:2.0f);
                op.Away = (op1.Away + op2.Away) / (nocalc ? 1 : 2.0f);
                op.Middle = (op1.Middle + op2.Middle) / (nocalc ? 1 : 2.0f);
            }
            else if (intervall == 14)
            {
                tint1 = start + 5 - (start == 0 ? 0 : 1);
                foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                {
                    op1 = possession;
                    break;
                }
                tint2 = end - 4;
                foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                {
                    op3 = possession;
                    break;
                }
                foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint1 + 1) + "-" + (tint2 - 1)))
                {
                    op2 = possession;
                    break;
                }
                if (op1 == null || op2 == null || op3 == null)
                    return op;
                op.Home = (op1.Home + op2.Home + op3.Home) / (nocalc ? 1 : 3.0f);
                op.Away = (op1.Away + op2.Away + op3.Away) / (nocalc ? 1 : 3.0f);
                op.Middle = (op1.Middle + op2.Middle + op3.Middle) / (nocalc ? 1 : 3.0f);
            } 
            else if (intervall <= 20)
            {
                m = start % 15;
                if (m < 2)
                {
                    tint1 = start + 15 - (start == 0 ? 0 : 1);
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                    {
                        op1 = possession;
                        break;
                    }
                    tint2 = end - 4;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                    {
                        op2 = possession;
                        break;
                    }
                }
                else
                {
                    tint1 = start + 5 - (start == 0 ? 0 : 1);
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                    {
                        op1 = possession;
                        break;
                    }
                    tint2 = end - 14;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                    {
                        op2 = possession;
                        break;
                    }
                }
                if (op1 == null || op2 == null)
                    return op;
                op.Home = (op1.Home + op2.Home) / (nocalc ? 1 : 2.0f);
                op.Away = (op1.Away + op2.Away) / (nocalc ? 1 : 2.0f);
                op.Middle = (op1.Middle + op2.Middle) / (nocalc ? 1 : 2.0f);
            }
            else if (intervall <= 25)
            {
                if (start % 15 < 2)
                {
                    tint1 = start + 15 - (start == 0 ? 0 : 1);
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                    {
                        op1 = possession;
                        break;
                    }
                    tint1++;
                    op2 = GetPossessionCalc(typ, end - tint1, tint1, end, true);
                }
                else if (end % 15 == 0)
                {
                    tint2 = end - 14;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                    {
                        op2 = possession;
                        break;
                    }
                    tint2--;
                    op1 = GetPossessionCalc(typ, tint2 - start, start, tint2, true);
                }
                else
                {
                    tint1 = start + 5;
                    tint2 = tint1 + 14;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + (tint1 - 1)))
                    {
                        op1 = possession;
                        break;
                    }
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint1 + "-" + tint2))
                    {
                        op2 = possession;
                        break;
                    }
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint2 + 1) + "-" + end))
                    {
                        op3 = possession;
                        break;
                    }
                }
                if (op1 == null || op2 == null|| op3==null)
                    return op;
                op.Home = (op1.Home + op2.Home + op3.Home) / (nocalc ? 1 : 3.0f);
                op.Away = (op1.Away + op2.Away + op3.Away) / (nocalc ? 1 : 3.0f);
                op.Middle = (op1.Middle + op2.Middle + op3.Middle) / (nocalc ? 1 : 3.0f);
            }
            else if (intervall <= 30)
            {
                m = start % 15;
                if (m < 2)
                {
                    tint1 = start + 15 - (start == 0 ? 0 : 1);
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                    {
                        op1 = possession;
                        break;
                    }
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint1 + 1) + "-" + end))
                    {
                        op2 = possession;
                        break;
                    }
                    if (op1 == null || op2 == null)
                        return op;
                    op.Home = (op1.Home + op2.Home) / (nocalc ? 1 : 2.0f);
                    op.Away = (op1.Away + op2.Away) / (nocalc ? 1 : 2.0f);
                    op.Middle = (op1.Middle + op2.Middle) / (nocalc ? 1 : 2.0f);
                }
                else
                {
                    tint1 = start + 4;
                    if (tint1 % 15 < 2)
                    {
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                        {
                            op1 = possession;
                            break;
                        }
                        tint2 = tint1 + 15;
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint1 + 1) + "-" + tint2))
                        {
                            op2 = possession;
                            break;
                        }
                        tint2++;
                        op3 = GetPossessionCalc(typ, end - tint2, tint2, end, true);
                    }
                    else
                    {
                        tint1 = tint1 + 5;
                        op1 = GetPossessionCalc(typ, tint1 - start, start, tint1, true);
                        tint2 = tint1 + 15;
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint1 + 1) + "-" + tint2))
                        {
                            op2 = possession;
                            break;
                        }
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == (tint2 + 1) + "-" + end))
                        {
                            op3 = possession;
                            break;
                        }
                    }
                    if (op1 == null || op2 == null || op3 == null)
                        return op;
                    op.Home = (op1.Home + op2.Home + op3.Home) / (nocalc ? 1 : 4.0f);
                    op.Away = (op1.Away + op2.Away + op3.Away) / (nocalc ? 1 : 4.0f);
                    op.Middle = (op1.Middle + op2.Middle + op3.Middle) / (nocalc ? 1 : 4.0f);
                }
            }
            else if (intervall <= 35)
            {
                if (start % 15 < 2) //15 15 5
                {
                    tint1 = start + 15 - (start == 0 ? 0 : 1);
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                    {
                        op1 = possession;
                        break;
                    }
                    tint1++;
                    tint2 = tint1 + 14;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint1 + "-" + tint2))
                    {
                        op2 = possession;
                        break;
                    }
                    tint2++;
                    foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                    {
                        op3 = possession;
                        break;
                    }

                    if (op1 == null || op2 == null || op3 == null)
                        return op;
                    op.Home = (op1.Home + op2.Home + op3.Home) / (nocalc ? 1 : 3.0f);
                    op.Away = (op1.Away + op2.Away + op3.Away) / (nocalc ? 1 : 3.0f);
                    op.Middle = (op1.Middle + op2.Middle + op3.Middle) / (nocalc ? 1 : 3.0f);
                }
                else
                {
                    tint1 = start + 4;
                    if (tint1 % 15 < 2) //5 15 15
                    {
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == start + "-" + tint1))
                        {
                            op1 = possession;
                            break;
                        }
                        tint1++;
                        tint2 = tint1 + 14;
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint1 + "-" + tint2))
                        {
                            op2 = possession;
                            break;
                        }
                        tint2++;
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint2 + "-" + end))
                        {
                            op3 = possession;
                            break;
                        }
                        if (op1 == null || op2 == null || op3 == null)
                            return op;
                        op.Home = (op1.Home + op2.Home + op3.Home) / 3;//(nocalc ? 1 : 3.0f);
                        op.Away = (op1.Away + op2.Away + op3.Away) / 3;//(nocalc ? 1 : 3.0f);
                        op.Middle = (op1.Middle + op2.Middle + op3.Middle) / 3;//(nocalc ? 1 : 3.0f);
                    }
                    else //10 15 10
                    {
                        tint1 = tint1 + 5;
                        op1 = GetPossessionCalc(typ, tint1 - start, start, tint1, true);
                        tint1++;
                        tint2 = tint1 + 14;
                        foreach (Possession possession in _statpossession.Where(possession => possession.Typ == typ.ToString() && possession.Intervall == tint1 + "-" + tint2))
                        {
                            op2 = possession;
                            break;
                        }
                        tint2++;
                        op3 = GetPossessionCalc(typ, end - tint2, tint2, end, true);
                        if (op1 == null || op2 == null || op3 == null)
                            return op;
                        op.Home = (op1.Home + op2.Home + op3.Home) / (nocalc ? 1 : 5.0f);
                        op.Away = (op1.Away + op2.Away + op3.Away) / (nocalc ? 1 : 5.0f);
                        op.Middle = (op1.Middle + op2.Middle + op3.Middle) / (nocalc ? 1 : 5.0f);
                    }
                }
            }
            return op;
        }
    }
}
