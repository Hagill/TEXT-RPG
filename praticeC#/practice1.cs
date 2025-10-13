using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Activation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.IO;
using Newtonsoft.Json;

namespace praticeC_
{
    internal class practice1
    {
        static string saveFilePath = "./Save/SaveFile.json";

        /*class Player
        {
            public string name;
            public int hp;

            public Player(string name, int hp)
            {
                this.name = name;
                this.hp = hp;
            }

            public void Attack()
            {
                Console.WriteLine($"{name}이(가) 공격합니다!");
            }
            public void TakeDamage(int damage)
            {
                hp -= damage;
                Console.WriteLine($"{name}이(가) {damage} 데미지를 입음. 남은 HP: {hp}");
            }
        }

        class Monster
        {
            public string name;
            public int level;
            public int hp;

            public Monster(string name, int level)
            {
                this.name = name;
                this.level = level;
                this.hp = level * 50;
            }

            public void DisplayInfo()
            {
                Console.WriteLine("이름: " + name + ", 레벨: " + level + ", HP: " + hp);
            }
        }

        class Skill
        {
            public string name;
            public int damage;
            public int mpCost;

            public Skill(string name, int damage, int mpCost)
            {
                this.name = name;
                this.damage = damage;
                this.mpCost = mpCost;
            }

            public void Activate()
            {
                Console.WriteLine("스킬: " + name + "발동! 데미지: " + damage + ", MP 소모: " + mpCost);
            }
        }*/

        class Character
        {
            private int BaseHp = 100;
            private int BaseStamina = 80;
            public int Level { get; private set; } = 1;
            public string Name { get; set; }
            public string Job { get; set; }
            public int BaseAttackPoint { get; set; } = 2;
            public int BaseDefencePoint { get; set; } = 3;
            public int CurrentHp { get; private set; }
            public int Gold { get; private set; } = 1000;
            public int Exp { get; private set; } = 0;
            public int CurrentStamina { get; private set; }


            public int CurrentAttackPoint
            {
                get
                {
                    return BaseAttackPoint + (Level * 1) + (int)SumEquipWeaponAp;
                }
            }

            public int CurrentDefencePoint
            {
                get
                {
                    return BaseDefencePoint + (Level * 2) + (int)SumEquipArmorGp;
                }
            }

            public int MaxHp
            {
                get
                {
                    return BaseHp + (Level * 50);
                }
            }

            
            public int MaxExp
            {
                get
                {
                    return Level * 100;
                }
            }

            public int MaxStamina
            {
                get
                {
                    return BaseStamina + (Level * 20);
                }
            }

            public Character(string name, string job)
            {
                Name = name;
                Job = job;
                CurrentHp = MaxHp;
                CurrentStamina = MaxStamina;
            }
            public int DamagedHp(int damage)
            {
                CurrentHp -= damage;
                if(CurrentHp > MaxHp)
                {
                    CurrentHp = MaxHp;
                    return CurrentHp;
                }
                return CurrentHp;
            }

            public int AddGold(int gold)
            {
                Gold += gold;
                return Gold;
            }

            public int SubGold(int gold)
            {
                Gold -= gold;
                return Gold;
            }

            public int UseStamina(int stamina)
            {
                CurrentStamina -= stamina;
                return CurrentStamina;
            }

            public int HealStamina(int stamina)
            {
                CurrentStamina += stamina;
                if( CurrentStamina > MaxStamina)
                {
                    CurrentStamina = MaxStamina;
                }
                return CurrentStamina;
            }

            public void AddExp(int getExp)
            {
                Exp += getExp;
                CheckLevelUp();
            }

            private bool CheckLevelUp()
            {
                bool levelUp = false;
                while (Exp >= MaxExp)
                {
                    Exp -= MaxExp;
                    LevelUp();
                    levelUp = true;
                }
                return levelUp;
            }

            private void LevelUp()
            {
                Level++;
                CurrentHp = MaxHp;
                CurrentStamina = MaxStamina;
            }

            public List<Item> Inventory { get; private set; } = new List<Item>();

            public float SumEquipWeaponAp
            {
                get
                {
                    float sum = 0f;
                    for (int i = 0; i < Inventory.Count; i++)
                    {
                        if (Inventory[i].IsEquipped && Inventory[i].Type == "Weapon")
                        {
                            sum += Inventory[i].Value;
                        }
                    }
                    return sum;
                }
            }

            public float SumEquipArmorGp
            {
                get
                {
                    float sum = 0f;
                    for (int i = 0; i < Inventory.Count; i++)
                    {
                        if (Inventory[i].IsEquipped && Inventory[i].Type == "Armor")
                        {
                            sum += Inventory[i].Value;
                        }
                    }
                    return sum;
                }
            }
        }

        class Item
        {
            public string Name { get; set; }
            public string Type { get; set; }  // "Armor" 또는 "Weapon"
            public float Value { get; set; }  // 방어력 또는 공격력 수치
            public string Info { get; set; }
            public bool IsEquipped { get; set; }
            public int Price { get; set; }


            public Item(string name, string type, float value, string info, int price)
            {
                Name = name;
                Type = type;
                Value = value;
                Info = info;
                IsEquipped = false;
                Price = price;
            }

            public static int ItemTypeOrder(string itemType)
            {
                switch (itemType)
                {
                    case "Weapon": return 1;
                    case "Armor": return 2;
                    default: return 999;
                }
            }
        }

        class Shop
        {
            public List<Item> ShopList { get; private set; } = new List<Item>();
        }
        static void Main(string[] args)
        {
            Character player = new Character("김하늘", "검사");
            Shop shop = new Shop();

            // 아이템 생성
            Item ironArmor = new Item("무쇠 갑옷", "Armor", 5, "무쇠로 만들어져 튼튼한 갑옷입니다.", 1000);
            Item oldSword = new Item("낡은 검", "Weapon", 2, "쉽게 볼 수 있는 낡은 검 입니다.", 600);
            Item oldSpear = new Item("연습용 창", "Weapon", 3, "검보다는 그래도 창이 다루기 쉽죠.", 1000);
            Item veryStrongSword = new Item("짱쌘 검", "Weapon", 999, "크아앙. 짱쌘 검이 울부지저따. 짱쌘 검은 짱쌧따.", 99999);
            Item asparagusSword = new Item("성검 아스파라거스", "Weapon", 200, "전설의 초록용사가 사용했다던 성검.", 9999);
            Item ironGuntlet = new Item("철 건틀릿", "Armor", 10, "철로 만들어진 팔 보호구 입니다.", 2000);
            Item devilsCape = new Item("마왕의 망토", "Armor", 30, "전설의 초록용사가 마왕을 물리치고 얻은 망토.", 5000);

            // 인벤토리에 아이템 추가
            player.Inventory.Add(ironArmor);
            player.Inventory.Add(oldSword);
            player.Inventory.Add(oldSpear);
            player.Inventory.Add(veryStrongSword);

            // 상점에 아이템 추가
            shop.ShopList.Add(ironArmor);
            shop.ShopList.Add(oldSword);
            shop.ShopList.Add(oldSpear);
            shop.ShopList.Add(veryStrongSword);
            shop.ShopList.Add(asparagusSword);
            shop.ShopList.Add(ironGuntlet);
            shop.ShopList.Add(devilsCape);

            while (true)
            {
                Console.Clear();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("||                               스파르타 마을에 오신 여러분 환영합니다.                                  ||");
                Console.WriteLine("||                          이곳에서 던전으로 들어가기 전 활동을 할 수 있습니다.                          ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 상태 보기                                                                                           ||");
                Console.WriteLine("|| 2. 인벤토리                                                                                            ||");
                Console.WriteLine("|| 3. 랜덤 모험                                                                                           ||");
                Console.WriteLine("|| 4. 마을 순찰하기                                                                                       ||");
                Console.WriteLine("|| 5. 훈련하기                                                                                            ||");
                Console.WriteLine("|| 6. 상점                                                                                                ||");
                Console.WriteLine("|| 7. 던전입장                                                                                            ||");
                Console.WriteLine("|| 8. 휴식하기                                                                                            ||");
                Console.WriteLine("|| 9. 저장                                                                                                ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerSelect = ScanInput();

                if (playerSelect == 1)
                {
                    PrintInfo(player);
                }
                else if (playerSelect == 2)
                {
                    PrintInv(player);
                }
                else if (playerSelect == 3)
                {
                    RandomAdventure(player);
                }
                else if (playerSelect == 4)
                {
                    PatrolVilage(player);
                }
                else if (playerSelect == 5)
                {
                    Training(player);
                }
                else if (playerSelect == 6)
                {
                    PrintShop(shop, player);
                }
                else if (playerSelect == 7)
                {
                    EnterDungeon(player);
                }
                else if (playerSelect == 8)
                {
                    Rest(player);
                }
                else if (playerSelect == 9)
                {
                    Console.WriteLine("저장을 선택하셨습니다.");
                    Console.ReadKey();
                    //Save?
                }
                else if (playerSelect == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }




            /*Player player1 = new Player("전사", 100);
            player1.Attack();
            player1.TakeDamage(30);

            Monster slime = new Monster("슬라임", 1);
            Monster goblin = new Monster("고블린", 3);
            slime.DisplayInfo();
            goblin.DisplayInfo();

            goblin.hp = 10;
            goblin.DisplayInfo();

            Item potion = new Item("Hp포션", 50);
            Item sword = new Item("철검", 150);

            potion.DisplayInfo();
            sword.DisplayInfo();

            sword.price = 200;
            sword.DisplayInfo();

            Skill fireball = new Skill("파이어볼", 50, 20);
            Skill heal = new Skill("힐", -30, 15);

            fireball.Activate();
            heal.Activate();

            fireball.damage = 60;
            fireball.Activate();

            Shop shop = new Shop();
            shop.AddItem(new Item("HP포션", 50));
            shop.AddItem(new Item("MP포션", 70));
            shop.AddItem(new Item("철검", 150));

            shop.DisplayItems();

            shop.items[0].price = 60;

            shop.DisplayItems();*/


            /*int playerHp = 100;

            string playerName = "김하늘";

            bool isPlayerAlive = true;

            float moveSpeed = 3.5f;

            long worldPopulation = 7000000000L;

            byte potionCount = 20;

            double pi = 3.1415926535;

            string monsterName = "슬라임";
            Console.WriteLine("monsterName = " + monsterName);

            int i = 500;
            Console.WriteLine("i = " + i);

            string itemName = "낡은 검";


            byte playerLevel = 1;   // 1. 1 ~ 99 까지 설정하는 데에는 byte를 사용할 수 있으며 int보다 byte의 메모리 사용값이 더 적기 때문에 byte를 사용
                                    // 2. byte에 할당 할 수 있는 값의 범위는 -128 ~ 127 이다. 따라서 50,000의 값은 범위를 초과하므로 byte 자료형에 저장할 수 없다.
                                    // 3. int에 할당 할 수 있는 값의 범위는 -2,147,483,648 ~ 2,147,483,647 이다. 따라서 30억의 값은 범위를 초과하므로 int 자료형에 저장할 수 없다.
                                    // 4. 1.5의 값을 int 자료형에 사용 하면 정수인 1이 저장되고 소숫점 밑의 0.5의 값이 손실 된다. 이를 피하기 위해선 float를 사용해야한다.
                                    // 5. '몬스터가 보스인지 아닌지'의 여부는 보스가 아닐 때 0, 보스일 때 1 두 가지의 상태로 저장할 수 있다. 따라서 이를 이용한 bool의 값 false/true 를 이용하는 것이 좋다.

            byte level = 50;
            int levelInt = level;
            Console.WriteLine("levelInt = " + levelInt);    // 1. byte에서 int로의 변환은 데이터 손실의 위험이 없기 때문에 컴파일러에서 자동으로 변환해준다.

            int gold = 200000;
            long goldLong = gold;
            Console.WriteLine("goldLong = " + goldLong);    // 2. int에서 long으로의 변환은 데이터 손실의 위험이 없기 때문에 컴파일러에서 자동으로 변환해준다.

            int hp = 10;
            float hpFloat = hp;
            Console.WriteLine("hpFloat = " + hpFloat);      // 3. int에서 float로의 변환은 데이터 손실의 위험이 없기 때문에 컴파일러에서 자동으로 변환해준다.

            float speed = 5.25f;
            double speedDouble = speed;
            Console.WriteLine("speedDouble = " + speedDouble);

            float averageDamage = 20.7f;
            int damageInt = (int)averageDamage;
            Console.WriteLine("damageInt = " + damageInt);

            double preciseExp = 123.456;
            int expInt = (int)preciseExp;
            Console.WriteLine("expInt = " + expInt);

            int itemCount = 150;
            byte countByte = (byte)itemCount;
            Console.WriteLine("countByte = " + countByte);

            var myLevel = 10;

            var myJob = "전사";

            var isPlayerTurn = true;

            int overflowValue = 300;
            byte byteValue = (byte)overflowValue;
            Console.WriteLine("byteValue = " + byteValue);

            long hugeGold = 3000000000L;
            int goldInt = (int)hugeGold;
            Console.WriteLine("goldInt = " + goldInt); *//* int는 32비트를 사용하는데 30억이라는 정수를 이진수로 int에 넣으면 제일 앞의 비트가 0에서 1로 바뀐다.
                                           하지만 int에서는 제일 앞의 비트를 부호비트로 사용하고 있으므로 0 = 양수 1 = 음수 이므로 바뀐 비트를 음수로 인식하여 음수로 출력된다.*//*

            double preciseLocation = 123.456789123;
            float simpleLocation = (float)preciseLocation;
            Console.WriteLine("simpleLocation = " + simpleLocation);    // double보다 float 자료형이 표현 가능한 소숫점의 자릿수가 적기 때문에 반올림하여 저장한다.

            *//*int 1stPlayerLevel;   변수명으로 첫 글자에 숫자를 사용하지않음.
            string player Name;     변수명에 띄어쓰기는 하지않음.
            bool IsMonsterDead;     변수명의 첫 글자는 camelCase표기법에 따라 소문자로 시작함.
            int long;               변수명으로 예약어는 사용할 수 없음. */




            // 2. 연산자와 조건문

            /*int playerGold = 1000;
            int itemPrice = 300;
            int remainingGold = playerGold - itemPrice;
            Console.WriteLine(remainingGold);

            int damage = 30;
            int totalDamage = damage * 3;
            Console.WriteLine(totalDamage);

            int totalScore = 100;
            int subjectCount = 3;
            float averageScore = (float)totalScore / subjectCount;
            Console.WriteLine(averageScore);

            int number = 10;
            int remainder = number % 3;
            Console.WriteLine(remainder);

            int playerLevel = 10;
            int monsterLevel = 5;
            bool isPlayerStronger = playerLevel > monsterLevel;
            Console.WriteLine(isPlayerStronger);

            string playerName = "Chad";
            bool isGm = playerName == "Gm";
            Console.WriteLine(isGm);

            bool hasKey = true;
            bool canEnterDungeon = playerLevel >= 10 && hasKey;
            Console.WriteLine(canEnterDungeon);

            bool hasSword = false;
            bool hasMagic = true;
            bool canAttack = hasSword || hasMagic;
            Console.WriteLine(canAttack);

            int score = 100;
            score += 50;
            Console.WriteLine(score);

            int potionCount = 5;
            potionCount++;
            Console.WriteLine(potionCount);

            int result = 10 + 5 * 2;
            Console.WriteLine(result);


            playerGold = 500;
            itemPrice = 400;

            if(playerGold >= itemPrice)
            {
                Console.WriteLine("구매 가능!");
            }


            int playerHp = 0;
            
            if(playerHp > 0)
            {
                Console.WriteLine("생존");
            }
            else{
                Console.WriteLine("사망");
            }

            if (number % 2 == 0)
            {
                Console.WriteLine("짝수입니다.");
            }
            else
            {
                Console.WriteLine("홀수입니다.");
            }

            Console.Write("점수를 입력하세요(0~100): ");
            String input = Console.ReadLine();
            score = int.Parse(input);
            if(score >= 90)
            {
                Console.WriteLine("A등급");
            }
            else if(score >= 80)
            {
                Console.WriteLine("B등급");
            }
            else if(score >= 70)
            {
                Console.WriteLine("C등급");
            }



            string id = "myid";
            string password = "mypassword";

            Console.Write("아이디: ");
            string inputId = Console.ReadLine();
            Console.Write("비밀번호: ");
            string inputPassword = Console.ReadLine();

            if(id == inputId && password == inputPassword)
            {
                Console.WriteLine("로그인 성공!");
            }
            else
            {
                Console.WriteLine("로그인 실패");
            }


            playerLevel = 5;
            bool isVIP = true;

            if(playerLevel >= 10 || isVIP)
            {
                Console.WriteLine("특수 상점에 입장할 수 있습니다.");
            }


            int attack = 100;
            int accuracy = 95;

            if (attack >= 100 && accuracy >= 90)
            {
                Console.WriteLine("특수 스킬 '명중'을 사용할 수 있습니다.");
            }


            Console.WriteLine("1: 전사, 2: 마법사, 3: 궁수");
            Console.Write("직업을 선택하세요: ");
            string jobChoice = Console.ReadLine();

            switch (jobChoice)
            {
                case "1":
                    Console.WriteLine("전사 선택");
                    break;
                case "2":
                    Console.WriteLine("마법사 선택");
                    break;
                case "3":
                    Console.WriteLine("궁수 선택");
                    break;
                default:
                    Console.WriteLine("잘못된 입력");
                    break;
            }


            int monsterType = 1;

            switch (monsterType)
            {
                case 1:
                    Console.WriteLine("슬라임 등장!");
                    break;
                case 2:
                    Console.WriteLine("고블린 등장!");
                    break;
                case 3:
                    Console.WriteLine("오크 등장!");
                    break;
            }


            playerHp = 100;
            string status = playerHp > 0 ? ("생존") : ("사망"); ;
            Console.WriteLine(status);


            number = 11;
            string results = number % 2 == 0 ? ("짝수") : ("홀수");
            Console.WriteLine(results);


            string itemType = "Weapon";
            int itemLevel = 5;

            if(itemType == "Weapon")
            {
                if(itemLevel >= 5)
                {
                    Console.WriteLine("강화된 무기");
                }
                else
                {
                    Console.WriteLine("일반 무기");
                }
            }
            else if(itemType == "Armor")
            {
                if (itemLevel >= 5)
                {
                    Console.WriteLine("강화된 방어구");
                }
                else
                {
                    Console.WriteLine("일반 방어구");
                }
            }


            playerLevel = 10;
            bool isQuestCompleted = true;
            if(playerLevel >= 10)
            {
                if (isQuestCompleted)
                {
                    Console.WriteLine("보상을 지급합니다!");
                }
                else
                {
                    Console.WriteLine("퀘스트를 완료하세요.");
                }
            }
            else
            {
                Console.WriteLine("레벨이 부족합니다.");
            }


            Console.Write("레벨을 입력하세요(정수값만 입력하세요.): ");
            int level = int.Parse(Console.ReadLine());

            Console.Write("직업을 입력하세요(전사/마법사): ");
            string job = Console.ReadLine();

            if((job=="전사" && level >=10) || (job == "마법사" && level >=12))
            {
                Console.WriteLine("특수 던전 입장이 가능합니다.");
            }


            bool hasRedKey = true;
            bool hasBlueKey = false;
            playerLevel = 15;

            if((hasRedKey && hasBlueKey) || (playerLevel >= 20))
            {
                Console.WriteLine("보스 방에 입장할 수 있습니다.");
            }

            int x = 3;
            int y = 2 + ++x;    // x 는 4가되고 y는 6이 된다.
            Console.WriteLine("x = " + x + " y = " + y);


            id = "myid";
            password = "mypassword";
            Console.Write("아이디: ");
            inputId = Console.ReadLine();

            Console.Write("비밀번호: ");
            inputPassword = Console.ReadLine();

            if(id == inputId)
            {
                if(password == inputPassword)
                {
                    Console.WriteLine("로그인 성공");
                }
                else
                {
                    Console.WriteLine("비밀번호 오류!");
                }
            }
            else
            {
                Console.WriteLine("아이디 존재하지 않음!");
            }


            int a = 12;
            int b = 10;

            result = a & b;

            Console.WriteLine(result);


            result = a | b;
            Console.WriteLine(result);

            result = a ^ b;
            Console.WriteLine(result);

            int c = 11;
            result = c << 2;
            Console.WriteLine(result);

            c = 11;
            result = c >> 1;
            Console.WriteLine(result);

            int d = 12;
            bool isThirdBitOn = ((d >> 2) & 1) == 1;
            Console.WriteLine(isThirdBitOn);

            int playerStatus = 0;
            playerStatus |= 0b0100;
            Console.WriteLine(playerStatus);

            playerStatus = 5;
            playerStatus ^= 0b0001;
            Console.WriteLine(playerStatus);

            playerStatus = 5;
            if ((playerStatus & 0b0100) != 0)
            {
                Console.WriteLine("플레이어가 독 상태입니다.");
            }

            playerStatus = 7;
            playerStatus &= ~0b0100;
            Console.WriteLine(playerStatus);*/



            // 3. 메서드

            /*Sayhello();
            StartGame();
            PrintLine();
            PrintLine();
            PrintLine();
            DisplayMenu();
            GreetPerson("김하늘");
            PrintLevel(5);
            PrintHp(80);
            MonsterAttack("고블린");
            TakeDamage(10);
            PrintItemPrice("HP 포션", 50);
            Add(10, 20);
            Subtract(100, 30);
            Multiply(5, 10);
            Divide(10.0f, 4.0f);
            GetWelcomeMessage("스파르타");

            Add(1, 2);
            Add(5, 5);
            Add(100, 200);

            PrintItemPrice("철검", 1000);
            PrintItemPrice("가죽갑옷", 500);

            int result1 = Add(10, 20);
            int result2 = Add(result1, 50); // 80
            Console.WriteLine("result1 = " + result1);
            Console.WriteLine("result2 = " + result2);

            int damage = Multiply(10, 5);
            TakeDamage(damage);

            GetFullName("John", "Doe");

            GetAverage(10, 20);
            GetAverage(5, 10);

            int currentHp = 100;
            currentHp = CalculateRemainingHp(currentHp, 30);
            Console.WriteLine(currentHp);

            IsEven(10);
            IsEven(7);

            bool isAdult1 = IsAdult(20);
            Console.WriteLine(isAdult1);
            bool isAdult2 = IsAdult(15);
            Console.WriteLine(isAdult2);

            CheckHp(50);
            CheckHp(0);*/


            // 4. 반복문
            /*Console.WriteLine("------------------------1번------------------------");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------------2번------------------------");
            for (int i = 0; i < 5; i++)
            {
                PrintLine();
            }

            Console.WriteLine("------------------------3번------------------------");
            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------------4번------------------------");
            for (int i = 0; i <= 10; i+=2)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------------5번------------------------");
            int sum = 0;

            for(int i = 0;i <= 10; i++)
            {
                sum += i;
            }
            Console.WriteLine(sum);

            Console.WriteLine("------------------------6번------------------------");
            GreetRepeat(3);

            Console.WriteLine("------------------------7번------------------------");
            for (int i = 1; i <=20; i++)
            {
                if(i%3==0)
                {
                    Console.WriteLine(i);
                }
            }

            Console.WriteLine("------------------------8번------------------------");
            int j = 1;

            while (j <= 10)
            {
                Console.WriteLine(j);
                j++;
            }

            Console.WriteLine("------------------------9번------------------------");
            int k = 10;
            while(k >= 1)
            {
                Console.WriteLine(k);
                k--;
            }

            Console.WriteLine("------------------------10번------------------------");
            sum = 0;
            int l = 1;

            while(l <=10)
            {
                sum += l;
                l++;
            }

            Console.WriteLine(sum);

            Console.WriteLine("------------------------11번------------------------");
            int m = 1;
            while(m <= 20)
            {
                if(m%2==0)
                {
                    Console.WriteLine(m);
                }
                m++;
            }

            Console.WriteLine("------------------------12번------------------------");
            string password = "1234";
            string input = "";

            while (input != password)
            {
                Console.Write("비밀번호를 입력하세요: ");
                input = Console.ReadLine();
            }
            Console.WriteLine("로그인 성공!");

            Console.WriteLine("------------------------13번------------------------");
            while (true)
            {
                Console.Write("숫자를 입력하세요 (0 = 종료): ");
                int number = int.Parse(Console.ReadLine());

                if(number == 0)
                {
                    Console.WriteLine("종료합니다.");
                    break;
                }

                if(number % 2 == 0)
                {
                    Console.WriteLine("짝수");
                }
                else
                {
                    Console.WriteLine("홀수");
                }
            }

            Console.WriteLine("------------------------14번------------------------");
            for(int i = 1; i <= 100; i++)
            {
                if (i == 5)
                {
                    break;
                }
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------------15번------------------------");
            for(int i = 1; i <= 10; i++)
            {
                if (i % 2 != 0)
                {
                    continue;
                }
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------------16번------------------------");
            int n = 1;
            while (true)
            {
                Console.WriteLine(n);
                n++;

                if (n > 5)
                {
                    break;
                }
            }

            Console.WriteLine("------------------------17번------------------------");
            while (true)
            {
                Console.Write("명령어 입력 ('exit' 입력 시 종료): ");
                input = Console.ReadLine();

                if(input == "exit")
                {
                    break;
                }
            }

            Console.WriteLine("------------------------18번------------------------");
            int o = 0;
            while(o < 20)
            {
                o++;
                if (o % 3 != 0)
                {
                    continue;
                }
                Console.WriteLine(o);
            }

            Console.WriteLine("------------------------19번------------------------");
            for(int i = 1; i <= 100; i++)
            {
                if(i % 7 == 0)
                {
                    Console.WriteLine(i);
                    break;
                }
            }

            Console.WriteLine("------------------------20번------------------------");
            while (true)
            {
                Console.Write("비밀번호 (1234): ");
                input = Console.ReadLine();

                if(input == "1234")
                {
                    Console.WriteLine("로그인 성공!");
                    break;
                }
                else
                {
                    Console.WriteLine("비밀번호 오류!");
                }
            }

            Console.WriteLine("------------------------21번------------------------");
            bool isGameRunning = true;

            while(isGameRunning)
            {
                Console.WriteLine("1.공격 2.방어 0.종료");
                Console.Write("입력: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("공격!");
                        break;
                    case "2":
                        Console.WriteLine("방어!");
                        break;
                    case "0":
                        isGameRunning = false;
                        break;
                    default:
                        Console.WriteLine("잘못된 입력");
                        break;
                }
            }

            Console.WriteLine("------------------------22번------------------------");
            string id = "myid";
            string pw = "1234";

            while(true)
            {
                Console.Write("아이디: ");
                string inputId = Console.ReadLine();

                Console.Write("비밀번호: ");
                string inputPw = Console.ReadLine();

                if(inputId == id && inputPw == pw)
                {
                    Console.WriteLine("로그인 성공!");
                    break;
                }
                else
                {
                    Console.WriteLine("아이디/비밀번호 오류. 재시도. ");
                }
            }

            Console.WriteLine("------------------------23번------------------------");
            sum = 0;
            while (true)
            {
                Console.Write("더할 숫자 입력(0 = 종료): ");
                int.TryParse(Console.ReadLine(), out int num);

                if(num > 0)
                {
                    sum += num;
                }
                else if(num < 0)
                {
                    Console.WriteLine("음수는 계산하지 않습니다.");
                }
                else
                {
                    Console.WriteLine("입력하신 값의 총 합은 " + sum + "입니다.");
                    break;
                }
            }

            Console.WriteLine("------------------------24번------------------------");
            for(int i = 1; i <= 100; i++)
            {
                if (i % 3 == 0 || i % 5 == 0)
                {
                    sum += i;
                }
            }

            Console.WriteLine(sum);

            Console.WriteLine("------------------------25번------------------------");
            for(int i = 1; i <= 3; i++)                     // 바깥 for문이 1번 실행될 동안 안쪽 for문이 2번 실행된다. 바깥 for문은 3번, 안쪽 for문은 2번이므로 전체 총 6번 실행된다.
            {
                for(int i2 = 1; i2 <= 2; i2++)
                {
                    Console.WriteLine("i: " + i + "i2: " + i2);
                }
            }

            Console.WriteLine("------------------------26번------------------------");
            for(int i = 0; i < 5; i++)
            {
                for (int i2 = 0; i2 < 5; i2++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.WriteLine("------------------------27번------------------------");
            for(int i = 1; i <= 9; i++)
            {
                Console.WriteLine("2 * " + i + " = " + 2 * i);
            }

            Console.WriteLine("------------------------28번------------------------");
            for(int i = 2; i <= 9; i++)
            {
                for(int i2 = 1; i2 <= 9; i2++)
                {
                    Console.WriteLine(i + " * " + i2 + " = " + i * i2);
                }
                Console.WriteLine();
            }

            Console.WriteLine("------------------------29번------------------------");
            sum = 0;
            for (int i = 1; ; i++)
            {
                sum += i;

                if(sum >= 2000)
                {
                    Console.WriteLine("sum = " + sum + ", i = " + i);
                    break;
                }
            }

            Console.WriteLine("------------------------30번------------------------");
            int p = 1;
            do
            {
                Console.WriteLine(p);
                p++;
            }
            while (p <= 5);*/

            // 5. 문자열 처리

            /*Console.WriteLine("------------------------1번------------------------");
            string input = "1";
            int choice = int.Parse(input);

            Console.WriteLine(choice + 1);

            *//*Console.WriteLine("------------------------2번------------------------"); 
            input = "abc";//처리되지 않은 예외: System.FormatException: 입력 문자열의 형식이 잘못되었습니다.
            int.Parse(input);*//*

            Console.WriteLine("------------------------3번------------------------");
            input = "abc";
            if (!int.TryParse(input, out int choice2))
            {
                Console.WriteLine("숫자만 입력해야 합니다.");
            }

            Console.WriteLine("------------------------4번------------------------");
            input = "3";
            
            if(int.TryParse(input, out choice))
            {
                Console.WriteLine("입력한 숫자: " + choice);
            }

            Console.WriteLine("------------------------5번------------------------");
            string message = "You found a potion!";
            if (message.Contains("potion"))
            {
                Console.WriteLine("포션을 발견했다!");
            }

            Console.WriteLine("------------------------6번------------------------");
            string description = "매우 [낡은] 검입니다.";
            string newDescription = description.Replace("[낡은]", "[강화된]1");
            Console.WriteLine(newDescription);*/



            // 6. 배열과 리스트

            /*Console.WriteLine("------------------------1번------------------------");
            int[] scores = new int[5];
            scores[0] = 100;
            scores[2] = 80;

            Console.WriteLine(scores[0] + scores[2]);

            if (scores[0] == 100)
            {
                Console.WriteLine("만점입니다!");
            }

            Console.WriteLine("------------------------2번------------------------");
            string[] items = {"철검", "가죽갑옷", "Hp포션" };
            string item = items[2];
            Console.WriteLine(item);

            int count = items.Length;
            Console.WriteLine(count);

            for(int i = 0; i < items.Length; i++)
            {
                Console.WriteLine(items[i]);
            }

            Console.WriteLine("------------------------3번------------------------");
            string[] monsterNames = new string[3];
            monsterNames[0] = "고블린";
            monsterNames[1] = "슬라임";
            monsterNames[2] = "오크";
            for (int i = 0; i < monsterNames.Length;i++)
            {
                Console.WriteLine(i + "번 몬스터: " + monsterNames[i]);
            }

            for(int i = 0; i < monsterNames.Length;i++)
            {
                Console.WriteLine(monsterNames[i].Length);
            }

            foreach (string name in monsterNames)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("------------------------4번------------------------");
            int[] data = { 5, 12, 3, 8, 10 };

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > 10)
                {
                    Console.WriteLine(data[i]);
                }
            }

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    Console.WriteLine(data[i]);
                }
            }

            foreach (var item1 in data)
            {
                if(item1 > 5)
                {
                    Console.WriteLine(item1);
                }
            }

            Console.WriteLine("------------------------5번------------------------");
            List<string> inventory = new List<String>();
            inventory.Add("검");
            inventory.Add("방패");
            inventory.Add("포션");

            count = inventory.Count();      //length는 배열의 크기를, count는 리스트의 현재 요소의 개수를 확인한다.
            Console.WriteLine(count);

            item = inventory[0];
            Console.WriteLine(item);

            inventory[1] = "강철 방패";
            inventory.Remove("포션");

            inventory.RemoveAt(0);
            Console.WriteLine(inventory.Count);

            bool hasShield = inventory.Contains("강철 방패");
            Console.WriteLine(hasShield);
            bool hasSword = inventory.Contains("검");
            Console.WriteLine(hasSword);

            inventory.Clear();
            Console.WriteLine(inventory.Count);

            inventory.Add("검");
            inventory.Add("방패");
            inventory.Add("포션");

            PrintInventory(inventory);*/
        }

        static int GetPrintableLength(string str)
        {
            int length = 0;
            foreach (char c in str)
            {
                // 유니코드 카테고리가 'OtherLetter'(주로 한글 등 전각 문자)이면 2칸으로 간주
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    length += 2;
                }
                else
                {
                    length += 1; // 그 외(영문, 숫자, 기호 등)는 1칸
                }
            }
            return length;
        }

        static int ScanInput()
        {
            Console.WriteLine();
            Console.WriteLine("원하시는 행동을 입력해주세요.");
            Console.Write(">>");
            string input = Console.ReadLine();
            string cleanInput = Regex.Replace(input, @"\s+", "");   // 입력받은 문자열에서 공백 제거

            int parsedInput;
            bool parsedSuccess = int.TryParse(cleanInput, out parsedInput);

            if (parsedSuccess)
            {
                return parsedInput;
            }
            else
            {
                return int.MaxValue;
            }
        }
        static void PrintInfo(Character player)
        {
            while (true)
            {
                Console.Clear();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                상태보기                                                ||");
                Console.WriteLine("||                                       캐릭터의 정보가 표시됩니다.                                      ||");
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine($"||                                                Lv. {player.Level,3}                                                 ||");
                Console.WriteLine($"||                                         {player.Name,6} ( {player.Job} )                                             ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine($"||                                       공격력  : {player.CurrentAttackPoint,-5} ( +{player.SumEquipWeaponAp, 4} )                                        ||");
                Console.WriteLine($"||                                       방어력  : {player.CurrentDefencePoint,-5} ( +{player.SumEquipArmorGp, 4} )                                        ||");
                Console.WriteLine($"||                                       체  력  : {player.CurrentHp,-5} / {player.MaxHp, 5}                                          ||");
                Console.WriteLine($"||                                       E x p   : {player.Exp, -5} / {player.MaxExp, 5}                                          ||");
                Console.WriteLine($"||                                       스태미나: {player.CurrentStamina,-5} / {player.MaxStamina,5}                                          ||");
                Console.Write("||                                       ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"Gold    : {player.Gold,-8}");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("                                               ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("============================================================================================================");
                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }
        static void PrintEquipInfo(Character player)
        {
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                                인벤토리                                                ||");
            Console.WriteLine("||                                 보유 중인 아이템을 관리할 수 있습니다.                                 ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                             [아이템 목록]                                              ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            const int IDX_WIDTH = 4;
            const int NAME_WIDTH = 20;
            const int STAT_WIDTH = 15;
            const int INFO_WIDTH = 60;
            const int EQUIP_FLAG_WIDTH = 4;

            for (int i = 0; i < player.Inventory.Count; i++)
            {
                var item = player.Inventory[i];
                string equipType = "";

                if (item.Type == "Armor")
                {
                    equipType = "방어력";
                }
                else if (item.Type == "Weapon")
                {
                    equipType = "공격력";
                }
                else
                {
                    equipType = "기타";
                }

                string equippedStatus = item.IsEquipped ? "[E]" : "";

                // --- 번호 부분 (- {i+1}) ---
                string idxStr = $"- {i + 1}";
                Console.Write("|| ");
                Console.Write(idxStr);
                Console.Write(new string(' ', IDX_WIDTH - GetPrintableLength(idxStr)));

                // --- 아이템 이름 부분 ---
                Console.Write(item.Name);
                Console.Write(new string(' ', NAME_WIDTH - GetPrintableLength(item.Name)));

                // --- 능력치 부분 (| {타입} +{수치}) ---
                string statStr = $"| {equipType} +{item.Value}";
                Console.Write(statStr);
                Console.Write(new string(' ', STAT_WIDTH - GetPrintableLength(statStr)));

                // --- 설명 부분 (| {정보}) ---
                string infoStr = $"| {item.Info}";
                Console.Write(infoStr);
                Console.Write(new string(' ', INFO_WIDTH - GetPrintableLength(infoStr)));

                // --- 장착 여부 부분 ([E]) ---
                Console.Write(equippedStatus);
                Console.Write(new string(' ', EQUIP_FLAG_WIDTH - GetPrintableLength(equippedStatus)));
                Console.WriteLine("||");
            }
            // 아이템이 없는 경우를 위한 처리
            if (player.Inventory.Count == 0)
            {
                Console.WriteLine("||                                    현재 인벤토리가 비어 있습니다.                                      ||");
            }
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");

        }

        static void PrintInv(Character player)
        {
            while (true)
            {
                PrintEquipInfo(player);
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 장착 관리                                                                                           ||");
                Console.WriteLine("|| 2. 아이템 정렬                                                                                         ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");
                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else if (playerInput == 1)
                {
                    Equipment(player);
                }

                else if (playerInput == 2)
                {
                    SortItem(player);
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }


        static void Equipment(Character player)
        {
            while (true)
            {
                PrintEquipInfo(player);
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 장착하려는 장비의 번호를 입력해주세요.                                                                 ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else if (playerInput <= player.Inventory.Count)
                {
                    int index = playerInput - 1;
                    var selectedItem = player.Inventory[index]; // 선택된 아이템

                    if (!selectedItem.IsEquipped) // 선택된 아이템이 장착되지 않은 상태라면 (-> 장착 시도)
                    {
                        // 같은 타입의 다른 장비가 이미 장착되어 있는지 확인하고 해제.
                        foreach (var itemInInventory in player.Inventory)
                        {
                            // 현재 선택된 아이템이 아니면서, 타입이 같고, 장착되어 있다면
                            if (itemInInventory != selectedItem && itemInInventory.Type == selectedItem.Type && itemInInventory.IsEquipped)
                            {
                                itemInInventory.IsEquipped = false; // 기존 장비 해제
                                break;
                            }
                        }
                        selectedItem.IsEquipped = true; // 선택된 아이템 장착
                        Console.WriteLine($"{selectedItem.Name}을(를) 장착했습니다.");
                    }
                    else // 선택된 아이템이 이미 장착된 상태라면 (-> 해제 시도)
                    {
                        selectedItem.IsEquipped = false; // 선택된 아이템 해제
                        Console.WriteLine($"{selectedItem.Name}을(를) 해제했습니다.");
                    }
                    Console.ReadKey(); // 사용자에게 메시지를 보여주기 위해 잠시 대기
                }
                else
                {
                    Console.WriteLine("선택하신 장비가 존재하지 않습니다.");
                    Console.ReadKey();
                }
            }
        }

        static void SortItem(Character player)
        {
            while (true)
            {
                PrintEquipInfo(player);
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 이름순                                                                                              ||");
                Console.WriteLine("|| 2. 장착순                                                                                              ||");
                Console.WriteLine("|| 3. 공격력순                                                                                            ||");
                Console.WriteLine("|| 4. 방어력순                                                                                            ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else if (playerInput == 1)
                {
                    player.Inventory.Sort((item1, item2) =>
                    {
                        return item1.Name.CompareTo(item2.Name);
                    });
                }
                else if (playerInput == 2)
                {
                    player.Inventory.Sort((item1, item2) =>
                    {
                        return item2.IsEquipped.CompareTo(item1.IsEquipped);
                    });
                }
                else if (playerInput == 3)  // 4번의 정렬과 무엇이 다른지 비교해서 확인할 것
                {
                    player.Inventory.Sort((item1, item2) =>
                    {
                        int typeOrder1 = Item.ItemTypeOrder(item1.Type);
                        int typeOrder2 = Item.ItemTypeOrder(item2.Type);

                        int typeComparison = typeOrder1.CompareTo(typeOrder2);

                        if (typeComparison != 0)
                        {
                            return typeComparison;
                        }
                        else
                        {
                            return item1.Value.CompareTo(item2.Value);
                        }
                    });
                }
                else if (playerInput == 4)
                {
                    player.Inventory.Sort((item1, item2) =>
                    {
                        if (item1.Type == "Armor" && item2.Type == "Armor")
                        {
                            return item1.Value.CompareTo(item2.Value);
                        }
                        else if (item1.Type == "Armor")
                        {
                            return -1;
                        }
                        else if (item2.Type == "Armor")
                        {
                            return 1;
                        }
                        else
                        {
                            int defaultTypeComparison =
                            Item.ItemTypeOrder(item1.Type).CompareTo(Item.ItemTypeOrder(item2.Type));

                            if (defaultTypeComparison != 0)
                            {
                                return defaultTypeComparison;
                            }
                            return item1.Value.CompareTo(item2.Value);
                        }
                    });
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }

        static void RandomAdventure(Character player)
        {
            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");

            if (player.CurrentStamina >= 10)
            {
                Random rand = new Random();
                int i = rand.Next(1, 3);

                int usedStamina = 0;
                int getGold = 0;

                if (i == 1)
                {
                    usedStamina += 10;
                    getGold += 500;
                    Console.Write("||                                         몬스터 조우! ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("500G ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("획득                                         ||");
                }
                else
                {
                    usedStamina += 10;
                    Console.WriteLine("||                                       아무 일도 일어나지 않았다                                        ||");
                }

                player.AddGold(getGold);
                player.UseStamina(usedStamina);
            }
            else
            {
                Console.WriteLine("||                                         스태미나가 부족합니다.                                         ||");
            }

            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("이전 화면으로 돌아가려면 아무키나 입력하세요.");
            Console.ReadKey();
        }

        static void PatrolVilage(Character player)
        {
            Console.Clear();

            if (player.CurrentStamina >= 5)
            {
                Random rand = new Random();
                int i = rand.Next(1, 11);

                int usedStamina = 0;
                int getGold = 0;
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                if (i == 1)
                {
                    usedStamina += 5;
                    getGold -= 500;
                    Console.Write("||                            마을 아이들이 모여있다. 간식을 사줘볼까? ");
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.Write("- 500G");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                             ||");
                }
                else if (i == 2)
                {
                    usedStamina += 5;
                    getGold += 2000;
                    Console.Write("||                                   촌장님을 만나서 심부름을 했다. + ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("2000G");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                               ||");
                }
                else if (i <= 4)
                {
                    usedStamina += 5;
                    getGold += 1000;
                    Console.Write("||                                  길 읽은 사람을 안내해주었다. + ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("1000G");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                                  ||");
                }
                else if (i <= 7)
                {
                    usedStamina += 5;
                    getGold += 500;
                    Console.Write("||                            마을 주민과 인사를 나눴다. 선물을 받았다. + ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("500G");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                            ||");
                }
                else
                {
                    usedStamina += 5;
                    Console.WriteLine("||                                       아무 일도 일어나지 않았다                                        ||");
                }

                player.AddGold(getGold);
                player.UseStamina(usedStamina);

            }
            else
            {
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("||                                         스태미나가 부족합니다.                                         ||");
            }
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("이전 화면으로 돌아가려면 아무키나 입력하세요.");
            Console.ReadKey();

        }

        static void Training(Character player)
        {

            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            if (player.CurrentStamina >= 15)
            {
                Random rand = new Random();
                int i = rand.Next(1, 101);

                int usedStamina = 0;
                int getExp = 0;

                if (i <= 15)
                {
                    usedStamina += 15;
                    getExp += 60;
                    Console.WriteLine("||                                      훈련이 잘 되었습니다! + 60Exp                                     ||");
                }
                else if (i <= 75)
                {
                    usedStamina += 15;
                    getExp += 40;
                    Console.WriteLine("||                                  오늘하루 열심히 훈련했습니다. + 40Exp                                 ||");
                }
                else if (i <= 100)
                {
                    usedStamina += 15;
                    getExp += 30;
                    Console.WriteLine("||                                      하기 싫다... 훈련이... + 30Exp                                    ||");
                }
                player.AddExp(getExp);
                player.UseStamina(usedStamina);
            }
            else
            {
                Console.WriteLine("||                                         스태미나가 부족합니다.                                         ||");
            }
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("이전 화면으로 돌아가려면 아무키나 입력하세요.");
            Console.ReadKey();

        }

        static void PrintShopInfo(Shop shop, Character player)
        {
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                                  상점                                                  ||");
            Console.WriteLine("||                                 필요한 아이템을 구매할 수 있는 상점입니다.                             ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("|| [보유 골드]                                                                                            ||");
            Console.Write("|| ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"{player.Gold,9} G");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                                                                            ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                             [아이템 목록]                                              ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            const int IDX_WIDTH = 4;
            const int NAME_WIDTH = 20;
            const int STAT_WIDTH = 15;
            const int INFO_WIDTH = 54;
            const int PRICE_DISPLAY_WIDTH = 10;

            for (int i = 0; i < shop.ShopList.Count; i++)
            {
                var item = shop.ShopList[i];
                string equipType = "";

                if (item.Type == "Armor")
                {
                    equipType = "방어력";
                }
                else if (item.Type == "Weapon")
                {
                    equipType = "공격력";
                }
                else
                {
                    equipType = "기타";
                }

                bool hasItemAlready = false;
                foreach (Item itemInInventory in player.Inventory)
                {
                    if (item.Name == itemInInventory.Name)
                    {
                        hasItemAlready = true;
                        break;
                    }
                }

                // --- 번호 부분 (- {i+1}) ---
                string idxStr = $"- {i + 1}";
                Console.Write("|| ");
                Console.Write(idxStr);
                Console.Write(new string(' ', IDX_WIDTH - GetPrintableLength(idxStr)));

                // --- 아이템 이름 부분 ---
                Console.Write(item.Name);
                Console.Write(new string(' ', NAME_WIDTH - GetPrintableLength(item.Name)));

                // --- 능력치 부분 (| {타입} +{수치}) ---
                string statStr = $"| {equipType} +{item.Value}";
                Console.Write(statStr);
                Console.Write(new string(' ', STAT_WIDTH - GetPrintableLength(statStr)));

                // --- 설명 부분 (| {정보}) ---
                string infoStr = $"| {item.Info}";
                Console.Write(infoStr);
                Console.Write(new string(' ', INFO_WIDTH - GetPrintableLength(infoStr)));

                if (hasItemAlready)
                {
                    string boughtText = "구매완료";
                    Console.Write(boughtText);
                    Console.Write(new string(' ', PRICE_DISPLAY_WIDTH - GetPrintableLength(boughtText)));
                    Console.WriteLine("||");
                }
                else
                {
                    string priceText = $"{item.Price} G";
                    Console.Write(priceText);
                    Console.Write(new string(' ', PRICE_DISPLAY_WIDTH - GetPrintableLength(priceText)));
                    Console.WriteLine("||");
                }
            }
            // 아이템이 없는 경우를 위한 처리
            if (shop.ShopList.Count == 0)
            {
                Console.WriteLine("||                                    현재 상점이 비어 있습니다.                                      ||");
            }
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("============================================================================================================");
        }

        static void PrintShop(Shop shop, Character player)
        {
            while (true)
            {
                PrintShopInfo(shop, player);
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 아이템 구매                                                                                         ||");
                Console.WriteLine("|| 2. 아이템 판매                                                                                         ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 1)
                {
                    ItemBuy(shop, player);
                }
                else if (playerInput == 2)
                {
                    ItemSell(shop, player);
                }
                else if (playerInput == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }

        static void ItemBuy(Shop shop, Character player)
        {
            while (true)
            {
                PrintShopInfo(shop, player);
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 구매하려는 아이템의 번호를 입력해주세요.                                                               ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else if (playerInput <= shop.ShopList.Count)
                {
                    int index = playerInput - 1;
                    var selectedItem = shop.ShopList[index]; // 선택된 아이템

                    bool hasItemAlready = false;


                    foreach (Item itemInInventory in player.Inventory)
                    {
                        if (selectedItem.Name == itemInInventory.Name)
                        {
                            hasItemAlready = true;
                            break;
                        }
                    }

                    if (hasItemAlready)
                    {
                        Console.WriteLine("선택하신 아이템이 이미 인벤토리에 존재합니다.");
                        Console.ReadKey();
                    }
                    else
                    {
                        if (selectedItem.Price <= player.Gold)
                        {
                            Console.WriteLine($"정말 '{selectedItem.Name}' 아이템을 {selectedItem.Price} Gold에 구매하시겠습니까? (Y/N)");
                            string confirmInput = Console.ReadLine();
                            int usedGold = 0;

                            if (confirmInput == "Y" || confirmInput == "y") // Y/y 입력 시 구매
                            {
                                usedGold += selectedItem.Price;
                                player.Inventory.Add(selectedItem);
                                player.SubGold(usedGold);
                                Console.WriteLine($"'{selectedItem.Name}' 아이템을 구매했습니다! 현재 Gold: {player.Gold}");
                                Console.WriteLine("아무 키나 입력해 뒤로가기");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("구매를 취소했습니다.");
                                Console.WriteLine("아무 키나 입력해 뒤로가기");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("소지하신 Gold가 부족합니다.");
                            Console.WriteLine("아무 키나 입력해 뒤로가기");
                            Console.ReadKey();
                        }
                    }

                }
            }
        }

        static void ItemSell(Shop shop, Character player)
        {
            while (true)
            {
                Console.Clear();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("||                                           상점 - 아이템 판매                                           ||");
                Console.WriteLine("||                                 필요한 아이템을 구매할 수 있는 상점입니다.                             ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| [보유 골드]                                                                                            ||");
                Console.Write("|| ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"{player.Gold,9} G");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("                                                                                            ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("||                                             [아이템 목록]                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                const int IDX_WIDTH = 4;
                const int NAME_WIDTH = 20;
                const int STAT_WIDTH = 15;
                const int INFO_WIDTH = 54;
                const int PRICE_DISPLAY_WIDTH = 10;

                for (int i = 0; i < player.Inventory.Count; i++)
                {
                    var item = player.Inventory[i];
                    string equipType = "";

                    if (item.Type == "Armor")
                    {
                        equipType = "방어력";
                    }
                    else if (item.Type == "Weapon")
                    {
                        equipType = "공격력";
                    }
                    else
                    {
                        equipType = "기타";
                    }

                    // --- 번호 부분 (- {i+1}) ---
                    string idxStr = $"- {i + 1}";
                    Console.Write("|| ");
                    Console.Write(idxStr);
                    Console.Write(new string(' ', IDX_WIDTH - GetPrintableLength(idxStr)));

                    // --- 아이템 이름 부분 ---
                    Console.Write(item.Name);
                    Console.Write(new string(' ', NAME_WIDTH - GetPrintableLength(item.Name)));

                    // --- 능력치 부분 (| {타입} +{수치}) ---
                    string statStr = $"| {equipType} +{item.Value}";
                    Console.Write(statStr);
                    Console.Write(new string(' ', STAT_WIDTH - GetPrintableLength(statStr)));

                    // --- 설명 부분 (| {정보}) ---
                    string infoStr = $"| {item.Info}";
                    Console.Write(infoStr);
                    Console.Write(new string(' ', INFO_WIDTH - GetPrintableLength(infoStr)));

                    string priceText = $"{item.Price * 85 / 100} G";
                    Console.Write(priceText);
                    Console.Write(new string(' ', PRICE_DISPLAY_WIDTH - GetPrintableLength(priceText)));
                    Console.WriteLine("||");
                }
                // 아이템이 없는 경우를 위한 처리
                if (player.Inventory.Count == 0)
                {
                    Console.WriteLine("||                                     현재 인벤토리가 비어 있습니다.                                     ||");
                }
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 판매하려는 아이템의 번호를 입력해주세요.                                                               ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 0)
                {
                    break;
                }
                else if (playerInput <= player.Inventory.Count)
                {
                    int index = playerInput - 1;
                    var selectedItem = player.Inventory[index]; // 선택된 아이템
                    if (selectedItem.IsEquipped == true)
                    {
                        Console.WriteLine($"해당 장비는 장착중입니다. 아이템을 해제하시겠습니까? (Y/N)");
                        string confirmInput1 = Console.ReadLine();

                        if (confirmInput1 == "Y" || confirmInput1 == "y")
                        {
                            selectedItem.IsEquipped = false;

                            int sellingPrice = (int)(selectedItem.Price * 0.85);
                            Console.WriteLine($"정말 '{selectedItem.Name}' 아이템을 {sellingPrice} Gold에  판매하시겠습니까? (Y/N)");
                            string confirmInput2 = Console.ReadLine();

                            if (confirmInput2 == "Y" || confirmInput2 == "y")
                            {
                                int getGold = 0;
                                getGold += sellingPrice;
                                player.AddGold(getGold);
                                player.Inventory.Remove(selectedItem);
                                Console.WriteLine($"'{selectedItem.Name}' 아이템을 판매했습니다! 현재 Gold: {player.Gold}");
                                Console.WriteLine("아무 키나 입력해 뒤로가기");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("판매를 취소했습니다.");
                                Console.WriteLine("아무 키나 입력해 뒤로가기");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("장착해제를 취소하셨습니다.");
                            Console.WriteLine("아무 키나 입력해 뒤로가기");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        int sellingPrice = (int)(selectedItem.Price * 0.85);
                        Console.WriteLine($"정말 '{selectedItem.Name}' 아이템을 {sellingPrice} Gold에  판매하시겠습니까? (Y/N)");
                        string confirmInput = Console.ReadLine();

                        if (confirmInput == "Y" || confirmInput == "y")
                        {
                            int getGold = 0;
                            getGold += sellingPrice;
                            player.AddGold(getGold);
                            player.Inventory.Remove(selectedItem);
                            Console.WriteLine($"'{selectedItem.Name}' 아이템을 판매했습니다! 현재 Gold: {player.Gold}");
                            Console.WriteLine("아무 키나 입력해 뒤로가기");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("판매를 취소했습니다.");
                            Console.WriteLine("아무 키나 입력해 뒤로가기");
                            Console.ReadKey();
                        }
                    }
                }
            }
        }

        static void EnterDungeon(Character player)
        {
            while(true)
            {
                Console.Clear();
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.Write("|| ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("던전입장");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("                                                                                               ||");
                Console.WriteLine("||                           이곳에서 던전으로 들어가기전 활동을 할 수 있습니다.                          ||");
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 쉬운 던전      |  방어력 5 이상 권장                                                                ||");
                Console.WriteLine("|| 2. 일반 던전      |  방어력 11 이상 권장                                                               ||");
                Console.WriteLine("|| 3. 어려운 던전    |  방어력 17 이상 권장                                                               ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if (playerInput == 1)
                {
                    if (player.CurrentHp >= 20)
                    {
                        if (player.CurrentDefencePoint >= 5)
                        {
                            SuccessEasyDungeon(player);
                        }
                        else
                        {
                            Random randToFail = new Random();
                            int fail = randToFail.Next(1, 11);

                            if(fail <= 4)
                            {
                                FailDungeon(player);
                            }
                            else
                            {
                                SuccessEasyDungeon(player);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("현재 체력이 매우 부족합니다!");
                        Console.ReadKey();
                    }
                }
                else if (playerInput == 2)
                {
                    if (player.CurrentHp >= 20)
                    {
                        if (player.CurrentDefencePoint >= 11)
                        {
                            SuccessNormalDungeon(player);
                        }
                        else
                        {
                            Random randToFail = new Random();
                            int fail = randToFail.Next(1, 11);

                            if (fail <= 4)
                            {
                                FailDungeon(player);
                            }
                            else
                            {
                                SuccessNormalDungeon(player);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("현재 체력이 매우 부족합니다!");
                        Console.ReadKey();
                    }
                }
                else if (playerInput == 3)
                {
                    if (player.CurrentHp >= 20)
                    {
                        if (player.CurrentDefencePoint >= 17)
                        {
                            SuccessHardDungeon(player);
                        }
                        else
                        {
                            Random randToFail = new Random();
                            int fail = randToFail.Next(1, 11);

                            if (fail <= 4)
                            {
                                FailDungeon(player);
                            }
                            else
                            {
                                SuccessHardDungeon(player);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("현재 체력이 매우 부족합니다!");
                        Console.ReadKey();
                    }
                }
                else if (playerInput == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }

        static void SuccessEasyDungeon(Character player)
        {
            Random randToClear = new Random();
            int randDamage = randToClear.Next(20, 36);
            int damaged = Math.Abs(player.CurrentDefencePoint - randDamage - 5);    // 쉬운 던전 권장 방어력 고정 데미지 5
            int getExp = 50;

            int j = randToClear.Next(10, 21);
            int getGold = 1000 + (int)Math.Round(player.CurrentAttackPoint * j * 0.01);

            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write("|| ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("던전 클리어");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                                                                            ||");
            Console.WriteLine("||                                              축하합니다!!                                              ||");
            Console.WriteLine("||                                     쉬운 던전을 클리어 하였습니다.                                     ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                               탐험 결과                                                ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write($"|| 체력 {player.CurrentHp, 7} -> ");
            player.DamagedHp(damaged);
            Console.WriteLine($" {player.CurrentHp, -7}                                                                               ||");
            Console.Write($"|| Gold {player.Gold, 7} -> ");
            player.AddGold(getGold);
            Console.WriteLine($" {player.Gold, -7}                                                                               ||");
            Console.WriteLine("============================================================================================================");
            player.AddExp(getExp);
            Console.WriteLine("아무 키나 입력해 뒤로가기");
            Console.ReadKey();
        }

        static void SuccessNormalDungeon(Character player)
        {
            Random randToClear = new Random();
            int randDamage = randToClear.Next(20, 36);
            int damaged = Math.Abs(player.CurrentDefencePoint - randDamage - 11);
            int getExp = 100;

            int j = randToClear.Next(10, 21);
            int getGold = 1700 + (int)Math.Round(player.CurrentAttackPoint * j * 0.01);


            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write("|| ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("던전 클리어");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                                                                            ||");
            Console.WriteLine("||                                              축하합니다!!                                              ||");
            Console.WriteLine("||                                     일반 던전을 클리어 하였습니다.                                     ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                               탐험 결과                                                ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write($"|| 체력 {player.CurrentHp, 7} -> ");
            player.DamagedHp(damaged);
            Console.WriteLine($" {player.CurrentHp,-7}                                                                               ||");
            Console.Write($"|| Gold {player.Gold, 7} -> ");
            player.AddGold(getGold);
            Console.WriteLine($" {player.Gold,-7}                                                                               ||");
            Console.WriteLine("============================================================================================================");
            player.AddExp(getExp);
            Console.WriteLine("아무 키나 입력해 뒤로가기");
            Console.ReadKey();
        }

        static void SuccessHardDungeon(Character player)
        {
            Random randToClear = new Random();
            int randDamage = randToClear.Next(20, 36);
            int damaged = Math.Abs(player.CurrentDefencePoint - randDamage - 17);
            int getExp = 200;

            int j = randToClear.Next(10, 21);
            int getGold = 2500 + (int)Math.Round(player.CurrentAttackPoint * j * 0.01);

            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write("|| ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("던전 클리어");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                                                                            ||");
            Console.WriteLine("||                                              축하합니다!!                                              ||");
            Console.WriteLine("||                                    어려운 던전을 클리어 하였습니다.                                    ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.WriteLine("||                                               탐험 결과                                                ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write($"|| 체력 {player.CurrentHp, 7} -> ");
            player.DamagedHp(damaged);
            Console.WriteLine($" {player.CurrentHp,-7}                                                                               ||");
            Console.Write($"|| Gold {player.Gold, 7} -> ");
            player.AddGold(getGold);
            Console.WriteLine($" {player.Gold, -7}                                                                               ||");
            Console.WriteLine("============================================================================================================");
            player.AddExp(getExp);
            Console.WriteLine("아무 키나 입력해 뒤로가기");
            Console.ReadKey();
        }

        static void FailDungeon(Character player)
        {
            int damaged = player.CurrentHp/2;

            Console.Clear();
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write("|| ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write("클리어 실패");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                                                                            ||");
            Console.WriteLine("||                                      던전 클리어에 실패했습니다.                                       ||");
            Console.WriteLine("||                                               탐험 결과                                                ||");
            Console.WriteLine("||                                                                                                        ||");
            Console.Write($"|| 체력 {player.CurrentHp,7} -> ");
            player.DamagedHp(damaged);
            Console.WriteLine($" {player.CurrentHp,-7}                                                                               ||");
            Console.WriteLine("============================================================================================================");
            Console.WriteLine("아무 키나 입력해 뒤로가기");
            Console.ReadKey();
        }

        static void Rest(Character player)
        {
            while (true) 
            {
                Console.Clear();
                Console.WriteLine("============================================================================================================");
                Console.Write("|| ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("휴식하기");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("                                                                                               ||");
                Console.WriteLine($"|| 500 G 를 내면 체력을 회복할 수 있습니다. (보유 골드 : {player.Gold,7})                                         ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 휴식하기                                                                                            ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");
                int playerInput = ScanInput();

                if(playerInput == 1)
                {
                    if(player.Gold < 500)
                    {
                        Console.WriteLine("보유 Gold가 부족합니다.");
                        Console.WriteLine("아무 키나 입력해 뒤로가기");
                        Console.ReadKey();
                    }
                    else
                    {
                        int damage = -100;
                        int healStamina = 20;
                        int useGold = 500;

                        Console.WriteLine("휴식을 완료했습니다.");
                        player.DamagedHp(damage);
                        player.HealStamina(healStamina);
                        player.SubGold(useGold);
                        Console.ReadKey();
                    }
                }
                else if (playerInput == 0)
                {
                    break;
                }
                else 
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
            
        }

        static void SaveLoad(Character player)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("============================================================================================================");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("|| 1. 저장하기                                                                                            ||");
                Console.WriteLine("|| 2. 불러오기                                                                                            ||");
                Console.WriteLine("|| 0. 나가기                                                                                              ||");
                Console.WriteLine("||                                                                                                        ||");
                Console.WriteLine("============================================================================================================");

                int playerInput = ScanInput();

                if(playerInput == 1)
                {
                    Save(player);
                    Console.WriteLine("플레이 데이터가 저장되었습니다.");
                    Console.ReadKey();
                }
                else if(playerInput == 2)
                {
                    Console.WriteLine("불러오기를 선택하셨습니다.");
                    Console.ReadKey();
                }
                else if(playerInput == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.ReadKey();
                }
            }
        }
        static void Save(Character player)
        {
            string playerInvenJson = JsonConvert.SerializeObject(player.Inventory);

            JObject Save = new JObject();
            JArray playerInven = JArray.Parse(playerInvenJson);

            Save.Add("playerName", player.Name);
            Save.Add("plyaerJob", player.Job);
            Save.Add("playerLevel", player.Level);
            Save.Add("playerAP", player.CurrentAttackPoint);
            Save.Add("playerDP", player.CurrentDefencePoint);
            Save.Add("playerHp", player.CurrentHp);
            Save.Add("playerGold", player.Gold);
            Save.Add("playerExp", player.Exp);
            Save.Add("playerStamina", player.CurrentStamina);
            Save.Add("playerInven", playerInven);

            File.WriteAllText(saveFilePath, Save.ToString());
        }



        /*static void PrintInventory(List<string> inv)
        {
            foreach (string item in inv)
            {
                Console.WriteLine(item);
            }
        }

        static void Sayhello()
        {
            Console.WriteLine("안녕하세요!");
        }

        static void StartGame()
        {
            Console.WriteLine("게임을 시작합니다!");
        }

        static void PrintLine()
        {
            Console.WriteLine("====================");
        }

        static void DisplayMenu()
        {
            Console.WriteLine("메뉴: 1. 상태 보기 2. 인벤토리 3. 상점");
        }

        static void GreetPerson(string name)
        {
            Console.WriteLine(name);
        }

        static void PrintLevel(int level)
        {
            Console.WriteLine(level);
        }

        static void PrintHp(int hp)
        {
            Console.WriteLine(hp);
        }

        static void MonsterAttack(string monsterName)
        {
            Console.WriteLine(monsterName + "이(가) 공격합니다!");
        }

        static void TakeDamage(int damage)
        {
            Console.WriteLine("플레이어는 " + damage + "의 데미지를 입었습니다.");
        }

        static void PrintItemPrice(string itemName, int price)
        {
            Console.WriteLine(itemName + "의 가격은 " + price + "골드입니다.");
        }

        static int Add(int a, int b)
        {
            int result = a + b;
            Console.WriteLine(result);
            return result;
        }

        static int Subtract(int a, int b)
        {
            int remainingHp = a - b;
            Console.WriteLine(remainingHp);
            return remainingHp;
        }

        static int Multiply(int a, int b)
        {
            int totalDamage = a * b;
            Console.WriteLine(totalDamage);
            return totalDamage;
        }

        static float Divide(float a, float b)
        {
            float result = a / b;
            Console.WriteLine(result);
            return result;
        }

        static string GetWelcomeMessage(string name)
        {
            Console.WriteLine("환영합니다, " + name + "님");
            return name;
        }

        static string GetFullName(string firstName, string lastName)
        {
            string fullName = firstName + " " + lastName;
            Console.WriteLine(fullName);
            return fullName;
        }

        static float GetAverage(int a, int b)
        {
            float average = (float)(a + b) / 2;
            Console.WriteLine(average);
            return average;
        }

        static int CalculateRemainingHp(int hp, int damage)
        {
            int currentHp = hp - damage;
            return currentHp;
        }

        static bool IsEven(int number)
        {
            if (number % 2 == 0)
            {
                bool isEven = true;
                Console.WriteLine(isEven);
                return true;
            }
            else
            {
                bool isEven = false;
                Console.WriteLine(isEven);
                return false;
            }
        }

        static bool IsAdult(int age)
        {
            if (age >= 19)       //return할 때 체크하면 됨
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static bool IsAlive(int hp)
        {
            if (hp > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static void CheckHp(int hp)
        {
            bool alive = IsAlive(hp);
            if (alive)
            {
                Console.WriteLine("플레이어는 생존해 있습니다.");
            }
            else
            {
                Console.WriteLine("플레이어는 사망했습니다.");
            }
        }

        static void GreetRepeat(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("안녕하세요");
            }
        }*/
    }
}
