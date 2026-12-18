namespace BrickBreaker;

public class Paddle : Panel, IMoveable
{
    protected int xMovingPixel = 0;
    public Paddle(Color color, Size size)
    {
        BackColor = color;
        Size = size;
    }

    public void MoveElement(Size formSize)
    {
        
    }
}
