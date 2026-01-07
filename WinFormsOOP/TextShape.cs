using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsOOP
{
    internal class TextShape
    {
        //private double _width;
        //private double _height;
        //private string _letter;
        //public string _result;

        public double width { get; set; }
        public double height { get; set; }
        public string letter { get; set; }
        public string result { get; set; }

        public TextShape()
        {
            this.letter = "A";
            this.width = 0;
            this.height = 0;
        }

        public TextShape(double width, double height)
        {
            this.letter = "A";
            this.width = width;
            this.height = height;
        }

        public TextShape(double Width, double Height, string Letter)
        {
            letter = Letter;
            width = Width;
            height = Height;
        }
        public void DrawTriangle()
        {
            string result = "";
            for(int i = 0; i < height; i++)
            {
                for(int j = 0; j <= i; j++)
                {
                    result += letter;
                }
                result += Environment.NewLine;
            }
            this.result = result;
        }

        public void DrawTriangle(double Height, string Letter)
        {
            height = Height;
            letter = Letter;
            string result = "";
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    result += letter;
                }
                result += Environment.NewLine;
            }
            this.result = result;
        }

        public void DrawRectangle()
        {
            string result = "";
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    result += letter;
                }
                result += Environment.NewLine;
            }
            this.result = result;
        }

    }
}
