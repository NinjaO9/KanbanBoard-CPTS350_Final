namespace ConsoleApplication1
{
    public class Temperature
    {
        private double _val;
        
        // We will assume the input temperature is Celsius
        // Doing this because there seems to be fewer calculations to go from Celsius -> ?
        public Temperature(double c) => this._val = c;

        public void Raise(double c) => this._val += c;
        
        public double Lower(double c) => this._val -= c;
        
        public double GetFahrenheit() => (this._val * 9.5/5) + 32;
        
        public double GetCelsius() => this._val;
        
        public double GetKelvin() => this._val +  273.15;
        
    }
}