using System;
using System.Xml.Linq;

public class MyPoint
{
	private int x;
	private int y;
    public int X
	{
		get
		{
			return x;
		}
		set
		{
            x=value;
        }
    }
	public int Y
	{
		get
		{
			return y;
		}
		set
		{
			y=value;
		}
	}
}
