using System;
using System.Collections.Generic;
namespace dz3
{
    class Player
    {
        string name = "Воїн";
        int health = 200;
        int maxhealth = 200;
        int mana = 50;
        int maxmana = 100;
        public double money = 1000;
        int level = 12;
        int experience = 3;
        public void playerstatic()
        {

            Console.WriteLine($"Персонаж:{name},здоров'я{health}/{maxhealth},мана:{mana}/{maxmana},гроші:{money},рівень:{level},досвід:{experience}");
        }
        public void Power()
        {
            int strength = 100;
            int maxstrength = 200;
            int endurance = 110;
            int maxend = 200;
            int agility = 90;
            int intelligence = 130;
            Console.WriteLine($"сила:{strength}iз{maxstrength},Витривалість:{endurance}iз{maxend},Спритність :{agility},інтелект:{intelligence}");
        }
    }

    class WeaponArmor
    {
        string weapon = "меч";
        int weapondmg = 20;
        int weaponmoney = 3000;
        string armor = "Залізна броня";
        int armormoney = 2500;
        int armorshield = 500;
        public void weaponandarmor()
        {
            Console.WriteLine($"В  руках він тримає зброю:{weapon},ціна зброї {weaponmoney},сила атаки від зброї{weapondmg},на ньому броня:{armor},ціна:{armormoney},захист:{armorshield}");
        }

        class Fight : Player
        {
            public void fight()
            {
                int playerlevel = 12;
                int playerexperience = 3;
                int playerhp = 200;
                int playershield = 100;
                int playerdmg = 120;
                int weapondmg = 20;
                int enemyhp = 150;
                int enemyshield = 50;
                int enemydmg = 75;
                int enemybonusdmg = 5 * 10;
                if (playerhp > 0 && enemyhp > 0)
                    {
                        int playershield1 = playershield - enemydmg - enemybonusdmg;

                        if (playershield1 <= 0)
                        {
                            int playerhp1 = playershield1 + playerhp;
                            Console.WriteLine($"Ворог вас атакував першим з дротика з ядом і наніс додатковий урон{enemybonusdmg},ви втратили щит і ваше поточне здоров'я{playerhp1}");
                        }
                        else
                        {
                            Console.WriteLine($"Ворог вас атакував першим з дротика з ядом і наніс додатковий урон{enemybonusdmg}");
                        }
                        int enemyshield1 = enemyshield - playerdmg - weapondmg;
                        if (enemyshield1 <= 0)
                        {
                            int enemyhp1 = enemyshield1 + enemyhp;
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg},ворог втратив щит і його поточне здоров'я{enemyhp1}");
                        }

                        else
                        {
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg}");
                        }
                        int playershield2 = playershield1 - enemydmg - enemybonusdmg;

                        if (playershield2 <= 0)
                        {
                            int playerhp1 = playershield2 + playerhp;
                            Console.WriteLine($"Ворог вас атакував першим з дротика з ядом і наніс додатковий урон{enemybonusdmg},ви втратили щит і ваше поточне здоров'я{playerhp1}");
                        }
                        else
                        {
                            Console.WriteLine($"Ворог вас атакував першим з дротика з ядом і наніс додатковий урон{enemybonusdmg}");
                        }
                        int enemyshield2 = enemyshield - playerdmg - weapondmg;
                        if (enemyshield2 <= 0)
                        {
                            int enemyhp1 = enemyshield2 + enemyhp;
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg},ворог втратив щит і його поточне здоров'я{enemyhp1}");
                        }

                        else
                        {
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg}");
                        }
                        int enemyshield3 = enemyshield2 - playerdmg - weapondmg;
                        if (enemyshield3 <= 0)
                        {
                            int enemyhp1 = enemyshield2 + enemyhp;
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg},ворог втратив щит і його поточне здоров'я{enemyhp1}");
                        }

                        else
                        {
                            Console.WriteLine($"Ви атакували ворога зброєю і нанесли додатковий урон{weapondmg}");
                        }
                    }
                    else if (enemyhp < 0)
                    {
                        int newlevel = playerlevel + 1;
                        double newexperience = playerexperience * 1.1;
                        double money = 5000;
                        Console.WriteLine($"Ви виграли і отримали{money} монет , прокачали свій рівень до {newlevel} і отримали {newexperience} досвіду ");
                    }
                    else if (playerhp < 0)
                    {
                        Console.WriteLine("Ви програли");

                    }
                


                }
            }
            class Item
            {
                public string Name { get; set; }
                public int Price { get; set; }

                public Item(string name, int price)
                {
                    Name = name;
                    Price = price;
                }

                public override string ToString()
                {
                    return $"{Name} - {Price} монет";
                }
            }

            class Shop
            {
                public List<Item> Items { get; set; }

                public Shop()
                {
                    Items = new List<Item>();
                }

                public void GenerateItems()
                {
                    Items.Clear();
                    Items.Add(new Item("Sword", 100));
                    Items.Add(new Item("Shield", 75));
                    Items.Add(new Item("Potion", 25));
                    Items.Add(new Item("Helmet", 50));
                }
                
                public void BuyItem(Player player, Item item)
                {  
                    
                    if (player.money >= item.Price)
                    {
                        player.money -= item.Price;

                        Console.WriteLine($" куплено {item.Name} за {item.Price} монет.Залишок{player.money}");

                    }
                    else
                    {
                        Console.WriteLine("У вас не вистачає грошей");

                    }
                }
            }
        
        public class Enemy
        {
            string name = "гоблин";
            int damage = 75;
            int bonusattack = 5 * 10;
            int hp = 150;
            int level = 3;
            int shield = 50;
            int experience = 1;
            int winetown = 5000;
            public void enemy()
            {
                Console.WriteLine($"Ворог-{name},атакує ядовитими дротиками,урон від ворога{damage},додатковий урон від яда{bonusattack},його здоров'я{hp},його рівень{level},його досвід{experience}, його захист{shield},нагорода за перемогу над вогогом{winetown}");
            }
        }



        internal class Program
        {
            static void Main()
            {
                Player player = new Player();
                player.playerstatic();
                player.Power();

                WeaponArmor weaponArmor = new WeaponArmor();
                weaponArmor.weaponandarmor();

                Enemy enemy = new Enemy();
                enemy.enemy();

                Fight fight = new Fight();
                fight.fight();

                Shop shop = new Shop();
                shop.GenerateItems();

                
                Item itemToBuy = shop.Items[1]; 
                shop.BuyItem(player, itemToBuy);
            }
        }

    }
}


