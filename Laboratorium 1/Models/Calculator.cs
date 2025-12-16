using static Laboratorium_1.Controllers.HomeController;

namespace Laboratorium_1.Models
{
    public enum Operators
    { 
        Add,
        Subtract,
        Multiply,
        Divide
    }

    public class Calculator
    {
        public Operators? Operator { get; set; }
        public double? a { get; set; }
        public double? b { get; set; }

        public String Op
        {
            get
            {
                switch (Operator)
                {
                    case Operators.Add:
                        return "+";
                    case Operators.Subtract:
                        return "-";
                    case Operators.Multiply:
                        return "*";
                    case Operators.Divide:
                        return "/";
                    default:
                        return "Unknown";
                }
            }
        }

        public bool IsValid()
        {
            return Op != null && a != null && b != null;
        }

        public double Calculate()
        {
            switch (Operator)
            {
                case Operators.Add:
                    return (double)(a + b);
                case Operators.Subtract:
                    return (double)(a - b);
                case Operators.Multiply:
                    return (double)(a * b);
                case Operators.Divide:
                    if(b == 0)
                        return double.NaN;
                    else
                        return (double)(a / b);

                default: return double.NaN;
            }
        }

    }
}
