namespace DreamLedger.Models
{
    public class SummonBeast
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;   // 召唤兽名字

        public int? Level { get; set; } = 180;                        // 等级
        public double? Growth { get; set; }                           // 成长
        public double? AttackAptitude { get; set; }                   // 攻击资质
        public double? SpeedAptitude { get; set; }                    // 速度资质
        public double? HpAptitude { get; set; }                       // 气血资质

        public double? Bracer { get; set; } = 100;                    // 护腕
        public double? NecklaceDamage { get; set; } = 50;             // 项圈-伤害
        public double? NecklaceSpeed { get; set; } = 68;              // 项圈-速度
        public double? ArmorDamage { get; set; } = 50;                // 铠甲-伤害
        public double? ArmorHp { get; set; }                          // 铠甲-气血

        public double? Strength { get; set; }                         // 力量
        public double? Agility { get; set; }                          // 敏捷
        public double? Stamina { get; set; }                          // 体力
        public double? Attack { get; set; }                           // 攻击
        public double? Speed { get; set; }                            // 速度
        public double? Hp { get; set; }                               // 气血

        public double? Swift { get; set; } = 44;                      // 迅捷
        public double? Robust { get; set; } = 18;                     // 矫健
        public double? MountDamage { get; set; } = 12;                // 坐骑统御-伤害
        public double? MountSpeed { get; set; } = 12;                 // 坐骑统御-速度
        public double? MountHp { get; set; }                          // 坐骑统御-气血
        public double? Jingyue { get; set; }                          // 静岳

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

        // 保存前把空值按 0 处理，兼容旧库中 NOT NULL 的列
        public void NormalizeNullsToZero()
        {
            Level ??= 0;
            Growth ??= 0;
            AttackAptitude ??= 0;
            SpeedAptitude ??= 0;
            HpAptitude ??= 0;
            Bracer ??= 0;
            NecklaceDamage ??= 0;
            NecklaceSpeed ??= 0;
            ArmorDamage ??= 0;
            ArmorHp ??= 0;
            Strength ??= 0;
            Agility ??= 0;
            Stamina ??= 0;
            Attack ??= 0;
            Speed ??= 0;
            Hp ??= 0;
            Swift ??= 0;
            Robust ??= 0;
            MountDamage ??= 0;
            MountSpeed ??= 0;
            MountHp ??= 0;
            Jingyue ??= 0;
        }

        /// <summary>
        /// 根据 Excel 公式自动计算攻击、速度、气血
        /// </summary>
        public void CalculateStats()
        {
            double level = Level ?? 0;
            double growth = Growth ?? 0;
            double attackAptitude = AttackAptitude ?? 0;
            double speedAptitude = SpeedAptitude ?? 0;
            double hpAptitude = HpAptitude ?? 0;
            double bracer = Bracer ?? 0;
            double necklaceDamage = NecklaceDamage ?? 0;
            double necklaceSpeed = NecklaceSpeed ?? 0;
            double armorDamage = ArmorDamage ?? 0;
            double armorHp = ArmorHp ?? 0;
            double strength = Strength ?? 0;
            double agility = Agility ?? 0;
            double stamina = Stamina ?? 0;
            double swift = Swift ?? 0;
            double robust = Robust ?? 0;
            double mountDamage = MountDamage ?? 0;
            double mountSpeed = MountSpeed ?? 0;
            double mountHp = MountHp ?? 0;
            double jingyue = Jingyue ?? 0;

            // 1. 计算攻击
            double atkBase = Math.Truncate(level * attackAptitude * (14 + 10 * growth) / 7550.0);
            double atkStrength = Math.Truncate(strength * growth);
            double atkEquip = Math.Truncate((bracer + necklaceDamage + armorDamage) * 4.0 / 3.0);
            Attack = atkBase + atkStrength + atkEquip + swift + mountDamage;

            // 2. 计算速度
            double spdBase = Math.Truncate(agility * speedAptitude / 1000.0);
            Speed = spdBase + necklaceSpeed + (robust * 2) + mountSpeed;

            // 3. 计算气血
            double hpBase = level * hpAptitude / 1000.0;
            double hpStamina = stamina * growth * 6;
            Hp = hpBase + hpStamina + armorHp + mountHp + jingyue;
        }
    }
}
