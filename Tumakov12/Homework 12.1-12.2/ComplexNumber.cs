using System;
namespace Tumakov12.Homework_12._1_12._2
{
    internal class ComplexNumber
    {
        public double Real;
        public double Imag;
        public ComplexNumber(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }
        //Переопределение ToString()
        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
        //Сложение
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imag + b.Imag);
        }
        //Вычитание
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imag - b.Imag);
        }
        //Умножение
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real * b.Real - a.Imag * b.Imag, a.Real * b.Imag + a.Imag * b.Real);
        }
        //Равенство
        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            return a.Real == b.Real && a.Imag == b.Imag;
        }
        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }
        //Чтобы не ругался компилятор при перегрузке ==
        public override bool Equals(object obj)
        {
            if (obj is ComplexNumber other)
                return this == other;
            return false;
        }
        public override int GetHashCode()
        {
            return (Real, Imag).GetHashCode();
        }
    }
}
