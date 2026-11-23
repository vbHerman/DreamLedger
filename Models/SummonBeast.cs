namespace DreamLedger.Models
{
    public class SummonBeast
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;   // 召唤兽名字

        public int Level { get; set; }                     // 等级
        public double Growth { get; set; }                 // 成长
        public double AttackAptitude { get; set; }         // 攻击资质
        public double SpeedAptitude { get; set; }          // 速度资质
        public double HpAptitude { get; set; }             // 气血资质

        public double Bracer { get; set; }                 // 护腕
        public double NecklaceDamage { get; set; }         // 项圈-伤害
        public double NecklaceSpeed { get; set; }          // 项圈-速度
        public double ArmorDamage { get; set; }            // 铠甲-伤害
        public double ArmorHp { get; set; }                // 铠甲-气血

        public double Strength { get; set; }               // 力量
        public double Agility { get; set; }                // 敏捷
        public double Stamina { get; set; }                 // 体力
        public double Attack { get; set; }                  // 攻击
        public double Speed { get; set; }                   // 速度
        public double Hp { get; set; }                      // 气血

        public double Swift { get; set; }                   // 迅捷
        public double Robust { get; set; }                  // 矫健
        public double MountDamage { get; set; }             // 坐骑统御-伤害
        public double MountSpeed { get; set; }              // 坐骑统御-速度
        public double MountHp { get; set; }              // 坐骑统御-气血
        public double Jingyue { get; set; }                 // 静岳

        public SummonBeast Clone() => (SummonBeast)MemberwiseClone();

        public void CopyFrom(SummonBeast other)
        {
            Name = other.Name;
            Level = other.Level;
            Growth = other.Growth;
            AttackAptitude = other.AttackAptitude;
            SpeedAptitude = other.SpeedAptitude;
            HpAptitude = other.HpAptitude;
            Bracer = other.Bracer;
            NecklaceDamage = other.NecklaceDamage;
            NecklaceSpeed = other.NecklaceSpeed;
            ArmorDamage = other.ArmorDamage;
            ArmorHp = other.ArmorHp;
            Strength = other.Strength;
            Agility = other.Agility;
            Stamina = other.Stamina;
            Attack = other.Attack;
            Speed = other.Speed;
            Hp = other.Hp;
            Swift = other.Swift;
            Robust = other.Robust;
            MountDamage = other.MountDamage;
            MountSpeed = other.MountSpeed;
            MountHp = other.MountHp;
            Jingyue = other.Jingyue;
        }

        /// <summary>
        /// 根据 Excel 公式自动计算攻击、速度、气血
        /// </summary>
        public void CalculateStats()
        {
            // 1. 计算攻击
            // 公式：TRUNC(A2*C2*(14+10*B2)/7550) + TRUNC(I2*B2) + TRUNC((F2+G2+H2)*4/3)
            double atkBase = Math.Truncate(Level * AttackAptitude * (14 + 10 * Growth) / 7550.0);
            double atkStrength = Math.Truncate(Strength * Growth);
            double atkEquip = Math.Truncate((Bracer + NecklaceDamage + ArmorDamage) * 4.0 / 3.0);

            Attack = atkBase + atkStrength + atkEquip + Swift + MountDamage;

            // 2. 计算速度
            // 公式：TRUNC(J2*D2/1000) + G3
            // 推测 G3 对应项圈的速度加成
            double spdBase = Math.Truncate(Agility * SpeedAptitude / 1000.0);
            Speed = spdBase + NecklaceSpeed + (Robust * 2) + MountSpeed;

            // 3. 计算气血
            // 公式：A2*E2/1000 + K2*B2*6 + H4 + K10 + J8
            // 推测 H4=ArmorHp, K10=Robust, J8=Jingyue (具体请根据你的实际数据源调整)
            double hpBase = Level * HpAptitude / 1000.0;
            double hpStamina = Stamina * Growth * 6;
            double hpEquip = ArmorHp;
            double hpExtra1 = MountHp;  // 暂定为矫健
            double hpExtra2 = Jingyue; // 暂定为静岳
            Hp = hpBase + hpStamina + hpEquip + hpExtra1 + hpExtra2;
        }
    }
}
