namespace InClassExercise2;

public struct AngleStruct
{
    private float radians;
    private float degrees;

    public AngleStruct(float radian, float degree)
    {
        this.radians = radian;
        this.degrees = degree;
    }
    
    public float Radians
    {
        get { return this.radians; }
        set { this.radians = value; }
    }
    
    public float Degrees 
    {
        get { return this.degrees; }
        set { this.degrees = value; }
    }
}