using System.Collections.Generic;
using System.Drawing;

namespace GUIObj.DataStructs
{
    public enum ElementsTyp
    {       
        ARROW_ASSIST,
        ARROW_FAIL,
        ARROW_OK,
        ARROW_TO,
        ATTACK_SECTOR,
        AVERAGE_POSITION,
        BALL_CONTACT,
        DISTANCE,
        GOALSHOT_GOAL,
        GOALSHOT_MISS,
        GOALSHOT_POST,
        GOALSHOT_SAVE,
        GOALSHOT_BLOCK,
        HEATMAP,
        HEATMAPO,
        TACKLE_FAIL,
        TACKLE_WON,
        AREA_SECTOR

    }

    public class Element
    {
        private ElementsTyp _typ;
        private PointF _pos_1;
        private PointF _pos_2;
        private float _height_1;
        private string _value;
        private float _valuef;
        private int _valuei;
        private string _color;

        public Element(ElementsTyp typ, PointF p1, PointF p2, float h1, string value,float valuef,int valuei,string color)
        {
            _typ = typ;
            _pos_1 = p1;
            _pos_2 = p2;
            _height_1 = h1;
            _value = value.Trim();
            _valuef = valuef;
            _valuei = valuei;
            _color=color;
        }

        public ElementsTyp Typ
        {
            get { return _typ; }
        }

        public float Height1
        {
            get { return _height_1; }
        }

        public string Value
        {
            get { return _value; }
        }

        public string Color
        {
            get { return _color; }
        }

        public PointF Pos1
        {
            get { return _pos_1; }
        }

        public PointF Pos2
        {
            get { return _pos_2; }
        }

        public float Valuef
        {
            get { return _valuef; }
        }

        public int Valuei
        {
            get { return _valuei; }
        }
    }
    
    public class VgElements
    {
        private readonly PointF _p0 = new PointF(0,0);
        private string _name;
        private string _typ;
        private readonly List<Element> _elements;

        public VgElements()
        {
            _elements=new List<Element>();
            _name = _typ = "";
        }

        public string Typ
        {
            get { return _typ; }
            set { _typ = value; }
        }

        public List<Element> Elements
        {
            get { return _elements; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        #region Add

        public void AddArrowOk(PointF p1,PointF p2,int h)
        {
            Element e=new Element(ElementsTyp.ARROW_OK,p1,p2,h,"",0,0,"0000FF");
            Elements.Add(e);
        }

        public void AddArrowFail(PointF p1, PointF p2, int h)
        {
            Element e = new Element(ElementsTyp.ARROW_FAIL, p1, p2, h, "", 0, 0, "FF0000");
            Elements.Add(e);
        }

        public void AddArrowAssist(PointF p1, PointF p2, int h)
        {
            Element e = new Element(ElementsTyp.ARROW_ASSIST, p1, p2, h, "", 0, 0, "00FFFF");
            Elements.Add(e);
        }

        public void AddArrowTo(PointF p1, PointF p2, int h)
        {
            Element e = new Element(ElementsTyp.ARROW_TO, p1, p2, h, "", 0, 0, "000000");
            Elements.Add(e);
        }
        
        public void AddGoalshotGoal(PointF p1, PointF p2, float h)
        {
            Element e = new Element(ElementsTyp.GOALSHOT_GOAL, p1, p2, h, "", 0, 0, "FFFF00");
            Elements.Add(e);
        }
        
        public void AddGoalshotMiss(PointF p1, PointF p2, float h)
        {
            Element e = new Element(ElementsTyp.GOALSHOT_MISS, p1, p2, h, "", 0, 0, "00FF00");
            Elements.Add(e);
        }
        
        public void AddGoalshotBlock(PointF p1, PointF p2, float h)
        {
            Element e = new Element(ElementsTyp.GOALSHOT_BLOCK, p1, p2, h, "", 0, 0, "000000");
            Elements.Add(e);
        }
       
        public void AddGoalshotPost(PointF p1, PointF p2, float h)
        {
            Element e = new Element(ElementsTyp.GOALSHOT_POST, p1, p2, h, "", 0, 0, "0000FF");
            Elements.Add(e);
        }
        
        public void AddGoalshotSave(PointF p1, PointF p2, float h)
        {
            Element e = new Element(ElementsTyp.GOALSHOT_SAVE, p1, p2, h, "", 0, 0, "FF0000");
            Elements.Add(e);
        }

        public void AddTackleFail(PointF p1)
        {
            Element e = new Element(ElementsTyp.TACKLE_FAIL, p1, _p0, 0, "", 0, 0, "FF0000");
            Elements.Add(e);
        }
        
        public void AddTackleWon(PointF p1)
        {
            Element e = new Element(ElementsTyp.TACKLE_WON, p1, _p0, 0, "", 0, 0, "0000FF");
            Elements.Add(e);
        }

        public void AddBallContact(PointF p1)
        {
            Element e = new Element(ElementsTyp.BALL_CONTACT, p1, _p0, 0, "", 0, 0, "FFAE00");
            Elements.Add(e);
        }

        public void AddAveragePosition(PointF p1,string value)
        {
            Element e = new Element(ElementsTyp.AVERAGE_POSITION, p1, _p0, 0, value, 0, 0, "000000");
            Elements.Add(e);
        }

        public void AddAttackSector(string side, float value,string color)
        {
            Element e = new Element(ElementsTyp.ATTACK_SECTOR, _p0, _p0, 0, side, value, 0, color);
            Elements.Add(e);
        }

        public void AddAreaSector(string side, float value, string color)
        {
            Element e = new Element(ElementsTyp.AREA_SECTOR, _p0, _p0, 0, side, value, 0, color);
            Elements.Add(e);
        }

        public void AddDistance(PointF p1, PointF p2,string value)
        {
            Element e = new Element(ElementsTyp.DISTANCE, p1, p2, 0, value, 0, 0, "0000FF");
            Elements.Add(e);
        }

        public void AddHeatmap(PointF sector, PointF size, float value, string color,float alpha,int max)
        {
            Element e = new Element(ElementsTyp.HEATMAP, sector, size, alpha, "", value, max, color);
            Elements.Add(e);
        }
        public void AddHeatmapO(string slot)
        {
            Element e = new Element(ElementsTyp.HEATMAPO, _p0, _p0, 0, slot, 0, 0, "");
            Elements.Add(e);
        }


        #endregion
    }
}
