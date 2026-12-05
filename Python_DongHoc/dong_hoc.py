#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
DONG HOC THUAN / NGUOC - CANH TAY ROBOT 3 BAC TU DO (de xoay + vai + khuyu)
=========================================================================

Mo hinh (he truc goc dat tai tam de, tren mat ban):
    - Truc x : huong "thang phia truoc" cua robot (servo de o 90 do)
    - Truc y : sang trai
    - Truc z : thang dung len tren

    theta1 : goc xoay de quanh truc z        (0 = huong x, + = quay sang trai)
    theta2 : goc nang vai so voi phuong ngang (0 = nam ngang, 90 = dung thang)
    theta3 : goc khuyu so voi doan tay tren   (0 = duoi thang, am = gap xuong)

    D1 : chieu cao truc vai so voi mat ban
    A  : do lech ngang tu truc xoay de toi truc vai (+ = lech ve phia truoc)
    L1 : khoang cach truc vai -> truc khuyu
    L2 : khoang cach truc khuyu -> diem giua 2 ma kep (diem tac dong cuoi)

Dong hoc thuan:
    r = A + L1*cos(t2) + L2*cos(t2 + t3)
    z = D1 + L1*sin(t2) + L2*sin(t2 + t3)
    x = r*cos(t1),  y = r*sin(t1)

Cach dung:
    python dong_hoc.py fk 90 90 90            # goc servo de, vai, khuyu -> toa do (cm)
    python dong_hoc.py ik 15 0 5              # toa do x y z (cm) -> goc servo
    python dong_hoc.py ik 15 0 5 --plot       # ve canh tay 3D (can matplotlib)
    python dong_hoc.py ik 15 0 5 --send COM5  # gui goc xuong ESP32 (can pyserial)
    python dong_hoc.py test                   # kiem tra FK(IK(p)) == p
    python dong_hoc.py workspace              # ve vung lam viec

!!! TRUOC KHI DUNG: do lai D1, L1, L2 bang thuoc va hieu chinh SERVO_ZERO / SERVO_DIR
    (xem huong dan o phan HIEU CHINH ben duoi).
"""

import argparse
import math
import random
import sys

# ======================= THONG SO CO KHI (cm) - DA DO (trung binh 3 lan) =======================
D1 = 9.80    # mat ban -> tam truc vai          (97, 100, 97 mm)
L1 = 10.60   # tam truc vai -> tam truc khuyu   (105, 106, 107 mm)
L2 = 15.53   # tam truc khuyu -> tam phoi kep   (154, 155, 157 mm)
A = 2.57     # lech ngang truc de -> truc vai   (24, 27, 26 mm), lech RA TRUOC nen dau +

# ======================= HIEU CHINH SERVO =======================
# Quan he: goc_khop = SERVO_DIR * (goc_servo - SERVO_ZERO)
#   SERVO_ZERO[i]: goc servo (0-180) khi khop i o goc 0 do theo dinh nghia tren
#   SERVO_DIR[i] : +1 neu tang goc servo lam goc khop tang, -1 neu nguoc lai
#
# Cach hieu chinh (che do THU CONG tren WinForm):
#   - De   : keo servo de toi khi tay chi thang ra phia truoc -> doc goc -> SERVO_ZERO[0].
#            Tang goc ma tay quay sang TRAI thi DIR = +1, sang phai thi -1.
#   - Vai  : keo toi khi doan tay tren NAM NGANG huong ra truoc -> SERVO_ZERO[1].
#            Tang goc ma tay ngoc LEN thi DIR = +1.
#   - Khuyu: keo toi khi doan tay truoc THANG HANG voi doan tay tren -> SERVO_ZERO[2].
#            Tang goc ma tay truoc ngoc LEN (so voi tay tren) thi DIR = +1.
#   Neu goc can do nam ngoai 0-180 (khong keo toi duoc), keo toi vi tri vuong goc
#   roi cong/tru 90 do.
# DA DO (04/12): de 90 (+1); vai: 90 = nghieng 45 do, 40 = dung dung, 132 = nam ngang (-1);
# khuyu: 0 = thang hang (sau khi lap lai horn), tang goc -> gap xuong (-1)
SERVO_ZERO = [90.0, 135.0, 0.0]
SERVO_DIR = [+1, -1, -1]
SERVO_MIN = [0, 40, 0]       # trung voi ANG_MIN / ANG_MAX trong code ESP32
SERVO_MAX = [180, 132, 101]

# Mat ban: khong cho diem kep thap hon muc nay (cm)
Z_MIN = 0.5


# ======================= CHUYEN DOI GOC =======================
def servo_to_joint(servo):
    """Goc servo [s1, s2, s3] (do) -> goc khop [t1, t2, t3] (do)."""
    return [SERVO_DIR[i] * (servo[i] - SERVO_ZERO[i]) for i in range(3)]


def joint_to_servo(joint):
    """Goc khop [t1, t2, t3] (do) -> goc servo [s1, s2, s3] (do)."""
    return [SERVO_ZERO[i] + joint[i] / SERVO_DIR[i] for i in range(3)]


def servo_in_range(servo):
    return all(SERVO_MIN[i] - 1e-6 <= servo[i] <= SERVO_MAX[i] + 1e-6 for i in range(3))


# ======================= DONG HOC THUAN =======================
def forward(joint_deg):
    """
    Goc khop (do) -> (x, y, z) cua diem kep va toa do cac khop de ve.
    Tra ve: (diem_cuoi, [goc_de, vai, khuyu, diem_cuoi])
    """
    t1, t2, t3 = (math.radians(a) for a in joint_deg)
    c1, s1 = math.cos(t1), math.sin(t1)

    base = (0.0, 0.0, 0.0)
    shoulder = (A * c1, A * s1, D1)

    r_e = A + L1 * math.cos(t2)
    z_e = D1 + L1 * math.sin(t2)
    elbow = (r_e * c1, r_e * s1, z_e)

    r = r_e + L2 * math.cos(t2 + t3)
    z = z_e + L2 * math.sin(t2 + t3)
    tip = (r * c1, r * s1, z)
    return tip, [base, shoulder, elbow, tip]


def forward_servo(servo_deg):
    return forward(servo_to_joint(servo_deg))


# ======================= DONG HOC NGUOC =======================
def inverse(x, y, z):
    """
    (x, y, z) cm -> danh sach nghiem hop le, moi nghiem la dict:
        {'joint': [t1,t2,t3], 'servo': [s1,s2,s3], 'elbow': 'up'/'down'}
    Nghiem 'khuyu tren' (elbow up) duoc xep truoc.
    Nem ValueError neu diem nam ngoai tam voi.
    """
    if z < Z_MIN:
        raise ValueError("z = %.1f cm thap hon mat ban (Z_MIN = %.1f)" % (z, Z_MIN))

    r_xy = math.hypot(x, y)
    if r_xy < 1e-9:
        candidates = [(0.0, 0.0)]             # diem nam tren truc de: chon tuy y
    else:
        t1 = math.degrees(math.atan2(y, x))
        # Servo de chi quay 180 do -> thu them cach xoay de nguoc 180 do
        # va "voi ra phia sau" (r am)
        t1b = t1 - 180 if t1 > 0 else t1 + 180
        candidates = [(t1, r_xy), (t1b, -r_xy)]

    solutions = []
    for t1, r_signed in candidates:
        r = r_signed - A          # khoang cach ngang tinh tu truc vai
        h = z - D1
        d2 = r * r + h * h
        D = (d2 - L1 * L1 - L2 * L2) / (2 * L1 * L2)
        if D > 1 + 1e-9 or D < -1 - 1e-9:
            continue
        D = max(-1.0, min(1.0, D))
        for elbow, sign in (("up", -1), ("down", +1)):
            t3 = sign * math.acos(D)
            t2 = math.atan2(h, r) - math.atan2(L2 * math.sin(t3), L1 + L2 * math.cos(t3))
            joint = [t1, math.degrees(t2), math.degrees(t3)]
            servo = joint_to_servo(joint)
            if servo_in_range(servo):
                solutions.append({"joint": joint, "servo": servo, "elbow": elbow})

    if not solutions:
        dist = math.sqrt((r_xy - A) ** 2 + (z - D1) ** 2)
        if dist > L1 + L2:
            raise ValueError("Diem nam NGOAI tam voi (cach vai %.1f cm > L1+L2 = %.1f cm)"
                             % (dist, L1 + L2))
        if dist < abs(L1 - L2):
            raise ValueError("Diem qua GAN truc vai (%.1f cm < |L1-L2| = %.1f cm)"
                             % (dist, abs(L1 - L2)))
        raise ValueError("Co nghiem hinh hoc nhung goc servo vuot gioi han SERVO_MIN/MAX")

    solutions.sort(key=lambda s: (s["elbow"] != "up", abs(s["servo"][0] - 90)))
    return solutions


# ======================= TIEN ICH =======================
def fmt3(v, nd=2):
    return "(" + ", ".join(("%." + str(nd) + "f") % a for a in v) + ")"


def plot_arm(points_list, title="", target=None):
    try:
        import matplotlib.pyplot as plt
    except ImportError:
        print("Chua cai matplotlib: pip install matplotlib")
        return
    fig = plt.figure(figsize=(7, 6))
    ax = fig.add_subplot(111, projection="3d")
    for k, pts in enumerate(points_list):
        xs, ys, zs = zip(*pts)
        ax.plot(xs, ys, zs, "-o", lw=4 if k == 0 else 2, alpha=1 if k == 0 else 0.35,
                label="Nghiem %d" % (k + 1))
    if target:
        ax.scatter(*target, s=80, c="red", marker="x", label="Diem dich")
    R = abs(A) + L1 + L2
    ax.set_xlim(-R, R); ax.set_ylim(-R, R); ax.set_zlim(0, D1 + R)
    ax.set_xlabel("x (cm)"); ax.set_ylabel("y (cm)"); ax.set_zlabel("z (cm)")
    ax.set_title(title)
    ax.legend()
    plt.tight_layout()
    plt.show()


def plot_workspace(n=6000):
    try:
        import matplotlib.pyplot as plt
    except ImportError:
        print("Chua cai matplotlib: pip install matplotlib")
        return
    pts = []
    for _ in range(n):
        s = [random.uniform(SERVO_MIN[i], SERVO_MAX[i]) for i in range(3)]
        tip, _ = forward_servo(s)
        if tip[2] >= Z_MIN:
            pts.append(tip)
    xs, ys, zs = zip(*pts)
    fig = plt.figure(figsize=(12, 5))
    ax1 = fig.add_subplot(121, projection="3d")
    ax1.scatter(xs, ys, zs, s=1, c=zs, cmap="viridis")
    ax1.set_xlabel("x"); ax1.set_ylabel("y"); ax1.set_zlabel("z")
    ax1.set_title("Vung lam viec 3D (cm)")
    ax2 = fig.add_subplot(122)
    rs = [math.hypot(p[0], p[1]) for p in pts]
    ax2.scatter(rs, zs, s=1)
    ax2.axhline(0, color="k", lw=1)
    ax2.set_xlabel("Khoang cach ngang tu tam de r (cm)")
    ax2.set_ylabel("z (cm)")
    ax2.set_title("Mat cat dung (r - z)")
    ax2.set_aspect("equal")
    plt.tight_layout()
    plt.show()


def send_to_esp32(port, servo):
    try:
        import serial
    except ImportError:
        print("Chua cai pyserial: pip install pyserial")
        return
    import time
    with serial.Serial(port, 115200, timeout=1, dsrdtr=False, rtscts=False) as ser:
        ser.dtr = False
        ser.rts = False
        time.sleep(0.3)
        ser.write(b"MODE MANUAL\n")
        for i in range(3):
            cmd = "SERVO %d %d\n" % (i, round(servo[i]))
            ser.write(cmd.encode())
            print(">", cmd.strip())
            time.sleep(0.05)
    print("Da gui toi", port)


def self_test(n=2000):
    ok = fail = 0
    max_err = 0.0
    for _ in range(n):
        s = [random.uniform(SERVO_MIN[i], SERVO_MAX[i]) for i in range(3)]
        tip, _ = forward_servo(s)
        if tip[2] < Z_MIN:
            continue
        try:
            sols = inverse(*tip)
        except ValueError:
            fail += 1
            continue
        for sol in sols:
            t2, _ = forward(sol["joint"])
            err = math.dist(tip, t2)
            max_err = max(max_err, err)
        ok += 1
    print("Kiem tra %d diem ngau nhien: %d thanh cong, %d that bai" % (ok + fail, ok, fail))
    print("Sai so lon nhat FK(IK(p)) - p = %.2e cm" % max_err)
    return fail == 0 and max_err < 1e-6


# ======================= CLI =======================
def main():
    ap = argparse.ArgumentParser(description="Dong hoc canh tay robot 3 bac tu do")
    sub = ap.add_subparsers(dest="cmd", required=True)

    p_fk = sub.add_parser("fk", help="Dong hoc thuan: goc servo -> toa do")
    p_fk.add_argument("servo", type=float, nargs=3, metavar=("DE", "VAI", "KHUYU"))
    p_fk.add_argument("--plot", action="store_true")

    p_ik = sub.add_parser("ik", help="Dong hoc nguoc: toa do -> goc servo")
    p_ik.add_argument("xyz", type=float, nargs=3, metavar=("X", "Y", "Z"))
    p_ik.add_argument("--plot", action="store_true")
    p_ik.add_argument("--send", metavar="COM", help="Gui goc toi ESP32, vd COM5")

    sub.add_parser("test", help="Kiem tra FK/IK")
    sub.add_parser("workspace", help="Ve vung lam viec")

    a = ap.parse_args()
    print("Thong so: D1=%.2f  L1=%.2f  L2=%.2f  A=%.2f cm" % (D1, L1, L2, A))

    if a.cmd == "fk":
        joint = servo_to_joint(a.servo)
        tip, pts = forward(joint)
        print("Goc servo  :", fmt3(a.servo, 1), "do")
        print("Goc khop   :", fmt3(joint, 1), "do")
        print("Diem kep   : x=%.2f  y=%.2f  z=%.2f cm" % tip)
        if not servo_in_range(a.servo):
            print("CANH BAO: goc servo vuot gioi han SERVO_MIN/MAX")
        if a.plot:
            plot_arm([pts], "FK servo " + fmt3(a.servo, 0))

    elif a.cmd == "ik":
        try:
            sols = inverse(*a.xyz)
        except ValueError as e:
            print("KHONG GIAI DUOC:", e)
            sys.exit(1)
        print("Diem dich  : x=%.2f  y=%.2f  z=%.2f cm" % tuple(a.xyz))
        for k, s in enumerate(sols):
            tip, _ = forward(s["joint"])
            print("Nghiem %d (khuyu %s):" % (k + 1, "TREN" if s["elbow"] == "up" else "DUOI"))
            print("   goc khop  :", fmt3(s["joint"], 1))
            print("   goc servo :", fmt3(s["servo"], 1),
                  "-> lam tron", [round(v) for v in s["servo"]])
            print("   kiem tra FK:", fmt3(tip))
        best = sols[0]["servo"]
        print("Lenh ESP32 (nghiem 1): " +
              "; ".join("SERVO %d %d" % (i, round(best[i])) for i in range(3)))
        if a.send:
            send_to_esp32(a.send, best)
        if a.plot:
            plot_arm([forward(s["joint"])[1] for s in sols],
                     "IK toi " + fmt3(a.xyz, 1), target=a.xyz)

    elif a.cmd == "test":
        sys.exit(0 if self_test() else 1)

    elif a.cmd == "workspace":
        plot_workspace()


if __name__ == "__main__":
    main()
