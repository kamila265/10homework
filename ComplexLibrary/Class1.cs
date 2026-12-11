using System;

namespace ComplexLibrary
{
    public class ComplexNumber
    {
        public double Real { get; set; } // Действительная часть
        public double Imaginary { get; set; } // Мнимая часть

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Сложение
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) 
            => new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);

        // Вычитание
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) 
            => new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);

        // Умножение (по формуле (a+bi)*(c+di) = (ac-bd) + (ad+bc)i)
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b) 
            => new ComplexNumber(a.Real * b.Real - a.Imaginary * b.Imaginary, a.Real * b.Imaginary + a.Imaginary * b.Real);

        // Проверка на равенство
        public static bool operator ==(ComplexNumber a, ComplexNumber b) 
            => a.Real == b.Real && a.Imaginary == b.Imaginary;
            
        public static bool operator !=(ComplexNumber a, ComplexNumber b) 
            => !(a == b);
        
        public override bool Equals(object obj) => obj is ComplexNumber c && this == c;
        public override int GetHashCode() => HashCode.Combine(Real, Imaginary);

        // вывод в консоль
        public override string ToString() 
        {
            if (Imaginary >= 0) return $"{Real} + {Imaginary}i";
            else return $"{Real} - {Math.Abs(Imaginary)}i";
        }
    }
}