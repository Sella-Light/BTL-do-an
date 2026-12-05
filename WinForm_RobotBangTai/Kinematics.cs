using System;
using System.Collections.Generic;
using System.Globalization;

namespace RobotBangTai
{
    /// <summary>Mot nghiem dong hoc nguoc.</summary>
    public class IkSolution
    {
        public double[] Joint;     // goc khop [t1, t2, t3] (do)
        public double[] Servo;     // goc servo [de, vai, khuyu] (do)
        public bool ElbowUp;       // true = khuyu tren
    }

    /// <summary>
    /// DONG HOC THUAN / NGUOC canh tay 3 bac tu do (de xoay + vai + khuyu).
    /// Cung cong thuc voi Python_DongHoc/dong_hoc.py.
    ///
    /// He truc: goc tai tam truc servo de, tren mat ban.
    ///   x: thang phia truoc, y: sang trai, z: len tren (don vi cm)
    ///   t1: goc xoay de (0 = huong x)
    ///   t2: goc vai so voi phuong ngang
    ///   t3: goc khuyu so voi tay tren (0 = duoi thang, am = gap xuong)
    ///
    ///   r = A + L1*cos(t2) + L2*cos(t2+t3)
    ///   z = D1 + L1*sin(t2) + L2*sin(t2+t3)
    ///   x = r*cos(t1),  y = r*sin(t1)
    /// </summary>
    public static class Kinematics
    {
        // ====================================================================
        //  THONG SO - CHI CAN SUA O DAY (phai giong dong_hoc.py)
        // ====================================================================
        public static double D1 = 9.80;    // mat ban -> tam truc vai (cm)
        public static double L1 = 10.60;   // tam truc vai -> tam truc khuyu (cm)
        public static double L2 = 15.53;   // tam truc khuyu -> tam phoi kep (cm)
        public static double A = 2.57;     // lech ngang truc de -> truc vai (+ = ra truoc) (cm)

        // Thu tu trong mang: [de, vai, khuyu]
        // goc_khop = DIR * (goc_servo - ZERO)
        // Da do 04/12 (giong dong_hoc.py)
        public static readonly double[] ServoZero = { 90, 135, 0 };
        public static readonly double[] ServoDir = { 1, -1, -1 };
        public static readonly double[] ServoMin = { 0, 40, 0 };      // phai trung ANG_MIN trong .ino
        public static readonly double[] ServoMax = { 180, 132, 101 }; // phai trung ANG_MAX trong .ino

        public static double ZMin = 0.5;   // khong cho tam kep thap hon muc nay (cm)

        // ====================================================================
        private static double Rad(double d) { return d * Math.PI / 180.0; }
        private static double Deg(double r) { return r * 180.0 / Math.PI; }

        public static double[] ServoToJoint(double[] servo)
        {
            var j = new double[3];
            for (int i = 0; i < 3; i++) j[i] = ServoDir[i] * (servo[i] - ServoZero[i]);
            return j;
        }

        public static double[] JointToServo(double[] joint)
        {
            var s = new double[3];
            for (int i = 0; i < 3; i++) s[i] = ServoZero[i] + joint[i] / ServoDir[i];
            return s;
        }

        public static bool InRange(double[] servo)
        {
            for (int i = 0; i < 3; i++)
                if (servo[i] < ServoMin[i] - 1e-6 || servo[i] > ServoMax[i] + 1e-6) return false;
            return true;
        }

        /// <summary>Dong hoc thuan: goc khop (do) -> [x, y, z] (cm).</summary>
        public static double[] Forward(double[] joint)
        {
            double t1 = Rad(joint[0]), t2 = Rad(joint[1]), t3 = Rad(joint[2]);
            double r = A + L1 * Math.Cos(t2) + L2 * Math.Cos(t2 + t3);
            double z = D1 + L1 * Math.Sin(t2) + L2 * Math.Sin(t2 + t3);
            return new[] { r * Math.Cos(t1), r * Math.Sin(t1), z };
        }

        /// <summary>Dong hoc thuan tu goc servo (de, vai, khuyu).</summary>
        public static double[] ForwardServo(double[] servo)
        {
            return Forward(ServoToJoint(servo));
        }

        /// <summary>
        /// Dong hoc nguoc: (x, y, z) cm -> danh sach nghiem hop le (khuyu tren xep truoc).
        /// Neu khong co nghiem: tra ve danh sach rong va ly do trong 'error'.
        /// </summary>
        public static List<IkSolution> Inverse(double x, double y, double z, out string error)
        {
            error = null;
            var sols = new List<IkSolution>();
            var ci = CultureInfo.InvariantCulture;

            if (z < ZMin)
            {
                error = string.Format(ci, "z = {0:0.0} cm thấp hơn giới hạn mặt bàn (ZMin = {1:0.0} cm)", z, ZMin);
                return sols;
            }

            double rxy = Math.Sqrt(x * x + y * y);
            // Moi ung vien: [t1 (do), r co dau]. Servo de chi quay 180 do nen thu ca
            // cach xoay de nguoc 180 do va "voi ra sau" (r am).
            var cands = new List<double[]>();
            if (rxy < 1e-9) cands.Add(new[] { 0.0, 0.0 });
            else
            {
                double t1 = Deg(Math.Atan2(y, x));
                double t1b = t1 > 0 ? t1 - 180 : t1 + 180;
                cands.Add(new[] { t1, rxy });
                cands.Add(new[] { t1b, -rxy });
            }

            foreach (double[] c in cands)
            {
                double t1 = c[0];
                double r = c[1] - A;          // khoang cach ngang tinh tu truc vai
                double h = z - D1;
                double D = (r * r + h * h - L1 * L1 - L2 * L2) / (2 * L1 * L2);
                if (D > 1 + 1e-9 || D < -1 - 1e-9) continue;
                D = Math.Max(-1.0, Math.Min(1.0, D));
                foreach (int sign in new[] { -1, 1 })        // -1: khuyu tren, +1: khuyu duoi
                {
                    double t3 = sign * Math.Acos(D);
                    double t2 = Math.Atan2(h, r) - Math.Atan2(L2 * Math.Sin(t3), L1 + L2 * Math.Cos(t3));
                    var joint = new[] { t1, Deg(t2), Deg(t3) };
                    var servo = JointToServo(joint);
                    if (InRange(servo))
                        sols.Add(new IkSolution { Joint = joint, Servo = servo, ElbowUp = sign < 0 });
                }
            }

            if (sols.Count == 0)
            {
                double dist = Math.Sqrt((rxy - A) * (rxy - A) + (z - D1) * (z - D1));
                if (dist > L1 + L2)
                    error = string.Format(ci, "Điểm nằm NGOÀI tầm với (cách vai {0:0.0} cm > L1+L2 = {1:0.0} cm)", dist, L1 + L2);
                else if (dist < Math.Abs(L1 - L2))
                    error = string.Format(ci, "Điểm quá GẦN trục vai ({0:0.0} cm < |L1-L2| = {1:0.0} cm)", dist, Math.Abs(L1 - L2));
                else
                    error = "Có nghiệm hình học nhưng góc servo vượt giới hạn MIN/MAX";
                return sols;
            }

            sols.Sort((a, b) =>
            {
                int ea = a.ElbowUp ? 0 : 1, eb = b.ElbowUp ? 0 : 1;
                if (ea != eb) return ea.CompareTo(eb);
                return Math.Abs(a.Servo[0] - 90).CompareTo(Math.Abs(b.Servo[0] - 90));
            });
            return sols;
        }
    }
}
