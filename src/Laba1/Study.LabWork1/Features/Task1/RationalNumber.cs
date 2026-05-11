using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task1
{
    public class RationalNumber
    {
        private int numerator;
        private int denоminator;

        public int Numerator
        {
            get => numerator;
            private set => numerator = value;
        }

        public int Denоminator
        {
            get => denоminator;
            private set => denоminator = value;
        }

        public RationalNumber(int numerator, int denоminator)
        {
            
            if (denоminator == 0)
                throw new DivideByZeroException("Знаменатель рационального числа не может равняться 0!");

            if (denоminator < 0)
            {
                numerator = -numerator;
                denоminator = -denоminator;
            }

            int divisor = GetNOD(Math.Abs(numerator), denоminator);
            numerator /= divisor;
            denоminator /= divisor;


            Numerator = numerator;
            Denоminator = denоminator;
        }

        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denоminator + b.Numerator * a.Denоminator, a.Denоminator * b.Denоminator);
        }

        public static RationalNumber operator +(RationalNumber a)
        {
            return new RationalNumber(+a.Numerator, a.Denоminator);
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denоminator - b.Numerator * a.Denоminator, a.Denоminator * b.Denоminator);
        }

        public static RationalNumber operator -(RationalNumber a)
        {
            return new RationalNumber(-a.Numerator, a.Denоminator);
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Numerator, a.Denоminator * b.Denоminator);
        }

        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denоminator, a.Denоminator * b.Numerator);
        }

        public static bool operator ==(RationalNumber a, RationalNumber b)
        {
            return (a.Numerator == b.Numerator) && (a.Denоminator == b.Denоminator);
        }

        public static bool operator !=(RationalNumber a, RationalNumber b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоminator < b.Numerator * a.Denоminator;
        }

        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоminator > b.Numerator * a.Denоminator;
        }

        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоminator <= b.Numerator * a.Denоminator;
        }

        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоminator >= b.Numerator * a.Denоminator;
        }

        public override string ToString()
        {
            if (Denоminator == 1)
                return Numerator.ToString();
            return $"{Numerator}/{Denоminator}";
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (ReferenceEquals(obj, null))
            {
                return false;
            }

            if (obj is RationalNumber other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denоminator);
        }

        private static int GetNOD(int a, int b)
        {
            while (b != 0)
            {
                int tmp = b;
                b = a % b;
                a = tmp;
            }
            return Math.Abs(a);
        }
    }
}
