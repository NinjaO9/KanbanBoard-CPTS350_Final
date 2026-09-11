namespace InClassExercise2;


// increase
public class Angle
{

    public enum MODE
    {
        degrees,
        radians
    }
    private float degree;
    private float radian;
    private bool mode;
    
    public float Degree { get => degree; set => degree = value;}
    public float Radian { get => radian; set => radian = value;}
    
    
    public Angle(float degree, MODE m = MODE.degrees)
    {
        if (m == MODE.radians)
        {
            this.radian = degree;
            this.degree = (this.radian*180)/Single.Pi;
        }
        else
        {
            this.degree = degree;
            this.radian = (degree * Single.Pi) / 180;
        }

        this.mode = (m == MODE.degrees);
    }

    public void PrintAngle()
    {
        if (mode)
        {
            Console.WriteLine($"Degrees: {Degree}");
        }
        else
        {
            Console.WriteLine($"Radians: {Radian}");
        }
    }








}