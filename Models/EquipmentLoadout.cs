using System.ComponentModel.DataAnnotations.Schema;

namespace DreamLedger.Models
{
    public class EquipmentLoadout
    {
        public int Id { get; set; }
        public string Name { get; set; } = "默认配装"; // 方案名称，比如“8+5日常装”、“10+6比武装”
        public string Race { get; set; } = "人族";     // 种族：人族/魔族/仙族

        // ====== 人物基础属性 ======
        public double BaseDamage { get; set; }        // 伤害
        public double BaseMagicDamage { get; set; }   // 法伤
        public double BaseSpeed { get; set; }         // 速度
        public double BaseDefense { get; set; }       // 防御
        public double BaseHp { get; set; }            // 血气
        public double BaseMagicDefense { get; set; }  // 法防

        // ====== 头盔 ======
        public double Helmet_Defense { get; set; }     // 防御
        public double Helmet_Hit { get; set; }         // 命中
        public double Helmet_Price { get; set; }       // 装备价格

        // ====== 腰带 ======
        public double Belt_Defense { get; set; }       // 防御
        public double Belt_Hp { get; set; }            // 气血
        public double Belt_Speed { get; set; }         // 速度
        public double Belt_Price { get; set; }         // 装备价格

        // ====== 鞋子 ======
        public double Shoes_Agility { get; set; }      // 敏捷
        public double Shoes_Defense { get; set; }      // 防御
        public double Shoes_Speed { get; set; }        // 速度
        public double Shoes_Price { get; set; }        // 装备价格

        // ====== 衣服 ======
        public double Clothes_Defense { get; set; }    // 防御
        public double Clothes_Strength { get; set; }   // 力量
        public double Clothes_Agility { get; set; }    // 敏捷
        public double Clothes_Magic { get; set; }      // 魔力
        public double Clothes_Price { get; set; }      // 装备价格

        // ====== 武器 ======
        public double Weapon_Damage { get; set; }      // 伤害
        public double Weapon_Hit { get; set; }         // 命中
        public double Weapon_Agility { get; set; }     // 敏捷
        public double Weapon_Strength { get; set; }    // 力量
        public double Weapon_Magic { get; set; }       // 魔力
        public double Weapon_Endurance { get; set; }   // 耐力
        public double Weapon_Constitution { get; set; }// 体质
        public double Weapon_Price { get; set; }       // 装备价格

        // ====== 项链 ======
        public double Necklace_Spirit { get; set; }    // 灵力
        public double Necklace_Price { get; set; }     // 装备价格

        // ====== 灵饰 ======
        public double Earring_MagDmg { get; set; }     // 耳饰-法伤
        public double Earring_Speed { get; set; }      // 耳饰-速度
        public double Earring_PhyDmg { get; set; }     // 耳饰-物伤
        public double Earring_Price { get; set; }      // 耳饰-价格

        public double Ring_MagDmg { get; set; }        // 戒子-法伤
        public double Ring_Speed { get; set; }         // 戒子-速度
        public double Ring_PhyDmg { get; set; }        // 戒子-物伤
        public double Ring_Price { get; set; }         // 戒子-价格

        public double Accessory_Hp { get; set; }       // 配饰-气血
        public double Accessory_MagDef { get; set; }   // 配饰-法防
        public double Accessory_Speed { get; set; }    // 配饰-速度
        public double Accessory_Defense { get; set; }  // 配饰-防御
        public double Accessory_Price { get; set; }    // 配饰-价格

        public double Bracelet_Hp { get; set; }        // 手镯-气血
        public double Bracelet_MagDef { get; set; }    // 手镯-法防
        public double Bracelet_Defense { get; set; }   // 手镯-防御
        public double Bracelet_Price { get; set; }     // 手镯-价格

        public double YangPo_Speed { get; set; }       // 阳魄-速度
        public double YangPo_MagDmg { get; set; }      // 阳魄-法伤
        public double YangPo_PhyDmg { get; set; }      // 阳魄-物伤
        public double YangPo_Price { get; set; }       // 阳魄-价格

        public double YinPo_Hp { get; set; }           // 阴魄-气血
        public double YinPo_Defense { get; set; }      // 阴魄-防御
        public double YinPo_MagDef { get; set; }       // 阴魄-法防
        public double YinPo_Price { get; set; }        // 阴魄-价格

        // ====== 汇总数据（不存入数据库，仅在界面展示） ======
        [NotMapped]
        public double TotalPrice =>
            Helmet_Price + Belt_Price + Shoes_Price + Clothes_Price +
            Weapon_Price + Necklace_Price + Earring_Price + Ring_Price +
            Accessory_Price + Bracelet_Price + YangPo_Price + YinPo_Price;

        [NotMapped]
        public double TotalSpeed =>
            Belt_Speed + Shoes_Speed + Earring_Speed + Ring_Speed +
            Accessory_Speed + YangPo_Speed;

        [NotMapped]
        public double TotalDefense =>
            Helmet_Defense + Belt_Defense + Shoes_Defense + Clothes_Defense +
            Accessory_Defense + Bracelet_Defense + YinPo_Defense;

        // 力量转伤害系数：人族 0.67、魔族 0.77、仙族 0.57
        [NotMapped]
        public double StrengthToDamageRatio => Race switch
        {
            "魔族" => 0.77,
            "仙族" => 0.57,
            _ => 0.67
        };

        // 武器提供的法伤 = 伤害/4 + 魔力*0.7 + 力量*0.4 + 体质*0.3 + 耐力*0.2
        [NotMapped]
        public double WeaponMagicDamage =>
            Weapon_Damage / 4.0 +
            Weapon_Magic * 0.7 +
            Weapon_Strength * 0.4 +
            Weapon_Constitution * 0.3 +
            Weapon_Endurance * 0.2;

        // 武器总伤害 = 伤害 + 命中/3 + 力量*系数
        [NotMapped]
        public double WeaponTotalDamage =>
            Weapon_Damage +
            Weapon_Hit / 3.0 +
            Weapon_Strength * StrengthToDamageRatio;

        public EquipmentLoadout Clone() => (EquipmentLoadout)MemberwiseClone();

        public void CopyFrom(EquipmentLoadout other)
        {
            Name = other.Name;
            Race = other.Race;

            BaseDamage = other.BaseDamage;
            BaseMagicDamage = other.BaseMagicDamage;
            BaseSpeed = other.BaseSpeed;
            BaseDefense = other.BaseDefense;
            BaseHp = other.BaseHp;
            BaseMagicDefense = other.BaseMagicDefense;

            Helmet_Defense = other.Helmet_Defense;
            Helmet_Hit = other.Helmet_Hit;
            Helmet_Price = other.Helmet_Price;

            Belt_Defense = other.Belt_Defense;
            Belt_Hp = other.Belt_Hp;
            Belt_Speed = other.Belt_Speed;
            Belt_Price = other.Belt_Price;

            Shoes_Agility = other.Shoes_Agility;
            Shoes_Defense = other.Shoes_Defense;
            Shoes_Speed = other.Shoes_Speed;
            Shoes_Price = other.Shoes_Price;

            Clothes_Defense = other.Clothes_Defense;
            Clothes_Strength = other.Clothes_Strength;
            Clothes_Agility = other.Clothes_Agility;
            Clothes_Magic = other.Clothes_Magic;
            Clothes_Price = other.Clothes_Price;

            Weapon_Damage = other.Weapon_Damage;
            Weapon_Hit = other.Weapon_Hit;
            Weapon_Agility = other.Weapon_Agility;
            Weapon_Strength = other.Weapon_Strength;
            Weapon_Magic = other.Weapon_Magic;
            Weapon_Endurance = other.Weapon_Endurance;
            Weapon_Constitution = other.Weapon_Constitution;
            Weapon_Price = other.Weapon_Price;

            Necklace_Spirit = other.Necklace_Spirit;
            Necklace_Price = other.Necklace_Price;

            Earring_MagDmg = other.Earring_MagDmg;
            Earring_Speed = other.Earring_Speed;
            Earring_PhyDmg = other.Earring_PhyDmg;
            Earring_Price = other.Earring_Price;

            Ring_MagDmg = other.Ring_MagDmg;
            Ring_Speed = other.Ring_Speed;
            Ring_PhyDmg = other.Ring_PhyDmg;
            Ring_Price = other.Ring_Price;

            Accessory_Hp = other.Accessory_Hp;
            Accessory_MagDef = other.Accessory_MagDef;
            Accessory_Speed = other.Accessory_Speed;
            Accessory_Defense = other.Accessory_Defense;
            Accessory_Price = other.Accessory_Price;

            Bracelet_Hp = other.Bracelet_Hp;
            Bracelet_MagDef = other.Bracelet_MagDef;
            Bracelet_Defense = other.Bracelet_Defense;
            Bracelet_Price = other.Bracelet_Price;

            YangPo_Speed = other.YangPo_Speed;
            YangPo_MagDmg = other.YangPo_MagDmg;
            YangPo_PhyDmg = other.YangPo_PhyDmg;
            YangPo_Price = other.YangPo_Price;

            YinPo_Hp = other.YinPo_Hp;
            YinPo_Defense = other.YinPo_Defense;
            YinPo_MagDef = other.YinPo_MagDef;
            YinPo_Price = other.YinPo_Price;
        }
    }
}
