using System;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GUIObj.DataStructs;
using Color = System.Windows.Media.Color;
using Path = System.IO.Path;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace GUIObj.Controls
{
    /// <summary>
    /// Interaktionslogik für ElementPreview.xaml
    /// </summary>
    [ToolboxBitmap(typeof(ElementPreview))]
    public partial class ElementPreview
    {
        private string _heatmapPath = "";
        private string _pathBgDefaultfield;
        private readonly string _pathBgSpecial1;
        public ElementPreview()
        {
            _pathBgDefaultfield = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res\\EP_Bg\\footballfield.png");
            _pathBgSpecial1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res\\EP_Bg\\catwheelfield.png");
            InitializeComponent();
        }

        public string HeatmapPath
        {
            set { _heatmapPath = value; }
        }

        public void Clear()
        {
            try
            {
                img_background.Source = null;
                ca_elements.Children.Clear();
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public void ChangeBg(string bg)
        {
            if(bg!="")
                _pathBgDefaultfield = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res\\EP_Bg\\"+bg+".png");
        }

        public void Generate(VgElements graphic)
        {
            try
            {
                switch (graphic.Typ)
                {
                    case "CATWHEEL":
                        if (File.Exists(_pathBgSpecial1))
                        {
                            try
                            {
                                BitmapImage bi = new BitmapImage();
                                bi.BeginInit();
                                bi.UriSource = new Uri(_pathBgSpecial1);
                                bi.EndInit();
                                img_background.Source = bi;
                            }
                            catch (Exception)
                            {
                                img_background.Source = null;
                            }
                        }
                        else
                        {
                            img_background.Source = null;
                        }
                        break;
                    default:
                        if (File.Exists(_pathBgDefaultfield))
                        {
                            try
                            {
                                BitmapImage bi = new BitmapImage();
                                bi.BeginInit();
                                bi.UriSource = new Uri(_pathBgDefaultfield);
                                bi.EndInit();
                                img_background.Source = bi;
                            }
                            catch (Exception)
                            {
                                img_background.Source = null;
                            }
                        }
                        else
                        {
                            img_background.Source = null;
                        }
                        break;
                }

                ca_elements.Children.Clear();
                img_imagelayer.Source = null;
                //Point p1=new Point(267,0);
                //Point p2= new Point(267,420);
                //ca_elements.Children.Add(DrawLinkArrow(p1, p2));
                foreach (Element element in graphic.Elements)
                {
                    switch (element.Typ)
                    {
                        case ElementsTyp.ARROW_ASSIST:
                        case ElementsTyp.ARROW_FAIL:
                        case ElementsTyp.ARROW_OK:
                        case ElementsTyp.ARROW_TO:
                        case ElementsTyp.GOALSHOT_GOAL:
                        case ElementsTyp.GOALSHOT_MISS:
                        case ElementsTyp.GOALSHOT_POST:
                        case ElementsTyp.GOALSHOT_SAVE:
                        case ElementsTyp.GOALSHOT_BLOCK:
                           DrawLinkArrow(ConvertPoint(element.Pos1),ConvertPoint(element.Pos2),getColor(element.Color));
                            break;
                        case ElementsTyp.BALL_CONTACT:
                            DrawCircle(ConvertPoint(element.Pos1), getColor(element.Color),30);
                            break;
                        case ElementsTyp.TACKLE_FAIL:
                        case ElementsTyp.TACKLE_WON:
                           DrawCircle(ConvertPoint(element.Pos1), getColor(element.Color), 18);
                            break;
                        case ElementsTyp.AVERAGE_POSITION:
                            DrawCircleNumber(ConvertPoint(element.Pos1),element.Value, getColor(element.Color));
                            break;
                        case ElementsTyp.ATTACK_SECTOR:
                            DrawAttack(element.Value, element.Valuef, getColor(element.Color));
                            break;
                        case ElementsTyp.AREA_SECTOR:
                            DrawArea(element.Value, element.Valuef, getColor(element.Color));
                            break;
                        case ElementsTyp.DISTANCE:
                            DrawDistance(ConvertPoint(element.Pos1), ConvertPoint(element.Pos2), element.Value, getColor(element.Color));
                            break;
                        case ElementsTyp.HEATMAP:
                            DrawHeatmapSquare(element.Pos1, element.Pos2, getColor(element.Color),element.Height1);
                            break;
                        case ElementsTyp.HEATMAPO:
                            DrawHeatmapOrganic(element.Value);
                            break;
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private Point ConvertPoint(PointF p)
        {
            Point newPoint = new Point { X = (534 / 6800.0) * p.X, Y = (840 / 10500.0) * p.Y };
            return newPoint;
        }

        private Color getColor(string color)
        {
            Color c=new Color();
            c.A = 255;
            byte r, g, b;
            try
            {
                if (color.Length == 6)
                {
                    r = Convert.ToByte(color.Substring(0, 2), 16);
                    g = Convert.ToByte(color.Substring(2, 2), 16);
                    b = Convert.ToByte(color.Substring(4, 2), 16);
                    c = Color.FromRgb(r, g, b);
                }
            }
            catch (Exception)
            {
                // ignored
            }

            return c;
        }

        private void DrawLinkArrow(Point p1, Point p2, Color color)
        {
            GeometryGroup lineGroup = new GeometryGroup();
            double theta = Math.Atan2((p2.Y - p1.Y), (p2.X - p1.X)) * 180 / Math.PI;

            PathGeometry pathGeometry = new PathGeometry();
            PathFigure pathFigure = new PathFigure();
            
            pathFigure.StartPoint = p2;

            Point lpoint = new Point(p2.X + 8, p2.Y + 15);
            Point rpoint = new Point(p2.X - 8, p2.Y + 15);
            
            LineSegment seg1 = new LineSegment();
            seg1.Point = lpoint;
            pathFigure.Segments.Add(seg1);

            LineSegment seg2 = new LineSegment();
            seg2.Point = rpoint;
            pathFigure.Segments.Add(seg2);

            LineSegment seg3 = new LineSegment();
            seg3.Point = p2;
            pathFigure.Segments.Add(seg3);

            pathGeometry.Figures.Add(pathFigure);
            
            RotateTransform transform = new RotateTransform();
            transform.Angle = theta + 90;
            transform.CenterX = p2.X;
            transform.CenterY = p2.Y;
            pathGeometry.Transform = transform;
            lineGroup.Children.Add(pathGeometry);

            LineGeometry connectorGeometry = new LineGeometry();
            connectorGeometry.StartPoint = p1;
            connectorGeometry.EndPoint = p2;
            lineGroup.Children.Add(connectorGeometry);
            
            System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
            path.Data = lineGroup;
            path.StrokeThickness = 4;
            
            path.Stroke = path.Fill = new SolidColorBrush(color);

            ca_elements.Children.Add(path);
        }

        private void DrawCircle(Point p, Color color,int size)
        {
            Ellipse ellipse=new Ellipse();
            ellipse.StrokeThickness = 4;
            ellipse.Stroke = System.Windows.Media.Brushes.Black;
            ellipse.Fill=new SolidColorBrush(color);
            ellipse.Width = ellipse.Height = size;
            Canvas.SetLeft(ellipse, p.X-(size/2.0));
            Canvas.SetTop(ellipse, p.Y-(size/2.0));
            ca_elements.Children.Add(ellipse);
        }

        private void DrawCircleNumber(Point p,string text, Color color)
        {
            int size = 75;
            Ellipse ellipse = new Ellipse();
            ellipse.StrokeThickness = 4;
            ellipse.Stroke = new SolidColorBrush(color);
            ellipse.Fill = System.Windows.Media.Brushes.White;
            ellipse.Width = ellipse.Height = size;
            
            Canvas.SetLeft(ellipse, p.X - (size / 2.0));
            Canvas.SetTop(ellipse, p.Y - (size / 2.0));
            ca_elements.Children.Add(ellipse);

            TextBlock textBlock = new TextBlock();
            textBlock.FontSize = 40;
            textBlock.Text = text;
            textBlock.Foreground = System.Windows.Media.Brushes.Black;
            textBlock.TextAlignment= TextAlignment.Center;
            int tpo = 20;
            if (text.Length == 1)
                tpo = 10;
            Canvas.SetLeft(textBlock, p.X-tpo);
            Canvas.SetTop(textBlock, p.Y - 30);
            ca_elements.Children.Add(textBlock);
        }

        private void DrawAttack(string side,float value,Color color)
        {
            int startx =0 ;

            switch (side)
            {
                case "left":
                    
                    break;
                case "center":
                    startx = 178;
                    break;
                case "right":
                    startx = 356;
                    break;
            }

            Rectangle r=new Rectangle();
            r.Width = 178;
            r.Height = 420;
            r.StrokeThickness = 0;
            color.A = 128;
            r.Fill=new SolidColorBrush(color);
            Canvas.SetLeft(r,startx);
            Canvas.SetTop(r, 0);
            ca_elements.Children.Add(r);

            TextBlock textBlock = new TextBlock();
            textBlock.FontSize = 40;
            textBlock.Text = value+"%";
            textBlock.Foreground = System.Windows.Media.Brushes.Black;
            textBlock.TextAlignment = TextAlignment.Center;

            Canvas.SetLeft(textBlock,startx+10 );
            Canvas.SetTop(textBlock, 210);

            ca_elements.Children.Add(textBlock);

        }

        private void DrawArea(string side, float value, Color color)
        {
            int starty = 0;
            int height = 280;

            switch (side)
            {
                case "front":
                    break;
                case "center":
                    starty = 280;
                    break;
                case "back":
                    starty = 560;
                    break;
                case "own":
                    starty = 420;
                    height = 280;
                    break;
                case "opposite":
                    height = 280;
                    break;
            }

            Rectangle r = new Rectangle();
            r.Width = 534;
            r.Height = height;
            r.StrokeThickness = 0;
            color.A = 128;
            r.Fill = new SolidColorBrush(color);
            Canvas.SetLeft(r, 0);
            Canvas.SetTop(r, starty);
            ca_elements.Children.Add(r);

            TextBlock textBlock = new TextBlock();
            textBlock.FontSize = 40;
            textBlock.Text = value + "%";
            textBlock.Foreground = System.Windows.Media.Brushes.Black;
            textBlock.TextAlignment = TextAlignment.Center;

            Canvas.SetLeft(textBlock, 200);
            Canvas.SetTop(textBlock, starty+(height/2));

            ca_elements.Children.Add(textBlock);

        }

        private void DrawDistance(Point p1, Point p2, string text,Color color)
        {
            GeometryGroup lineGroup = new GeometryGroup();
            
            LineGeometry connectorGeometry = new LineGeometry();
            connectorGeometry.StartPoint = p1;
            connectorGeometry.EndPoint = p2;
            lineGroup.Children.Add(connectorGeometry);

            System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
            path.Data = lineGroup;
            path.StrokeThickness = 4;

            path.Stroke = path.Fill = new SolidColorBrush(color);
            
            ca_elements.Children.Insert(0,path);

            TextBlock textBlock = new TextBlock();
            textBlock.FontSize = 40;
            textBlock.Text = text+" m";
            textBlock.Foreground = System.Windows.Media.Brushes.Black;
            textBlock.TextAlignment = TextAlignment.Center;
            Canvas.SetLeft(textBlock, p1.X+10);
            Canvas.SetTop(textBlock, p1.Y-((p1.Y- p2.Y))/2.0);
            ca_elements.Children.Add(textBlock);
        }

        private void DrawHeatmapSquare(PointF sector, PointF size, Color color,float alpha)
        {
            int dx = (int) (534 / size.Y);
            int dy = (int) (840 / size.X);
            Rectangle r=new Rectangle();
            if (alpha > 1)
                alpha = 1;
            color.A = (byte) (alpha*255);
            //r.StrokeThickness = 1;
            //r.Stroke = System.Windows.Media.Brushes.White;
            r.Fill=new SolidColorBrush(color);
            r.Width = dx-1;
            r.Height = dy-1;
            Canvas.SetLeft(r,(sector.X * dx)+1);
            Canvas.SetTop(r, (sector.Y * dy)+1);

            ca_elements.Children.Add(r);
        }

        private void DrawHeatmapOrganic(string slot)
        {
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bi.UriSource = new Uri(Path.Combine(_heatmapPath,"heatmap_"+slot+".png"));
                bi.EndInit();
                img_imagelayer.Source = bi;
            }
            catch (Exception)
            {
                img_imagelayer.Source = null;
            }
        }
    }
}
