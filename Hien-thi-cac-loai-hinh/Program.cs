using System;

namespace HienThiCacLoaiHinh
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice = -1;
            while (choice != 4)
            {
                Console.WriteLine("Menu:");
                Console.WriteLine("1. In Ra Hinh Vuong");
                Console.WriteLine("2. In Ra Tam Giac Vuong");
                Console.WriteLine("3. In Ra Tam Giac Can");
                Console.WriteLine("4. Exit");
                Console.Write("Nhap lua chon cua ban: ");
                
                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("In Ra Hinh Vuong:");
                            for (int i = 1; i <= 5; i++)
                            {
                                for (int j = 1; j <= 7; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }
                            break;
                        case 2:
                            Console.WriteLine("In Ra Tam Giac Vuong");
                            
                            Console.WriteLine("\nGoc Vuong o duoi ben trai:");
                            for (int i = 1; i <= 5; i++)
                            {
                                for (int j = 1; j <= i; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }

                            Console.WriteLine("\nGoc Vuong o tren ben trai:");
                            for (int i = 5; i >= 1; i--)
                            {
                                for (int j = 1; j <= i; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }

                            Console.WriteLine("\nGoc Vuong o duoi ben phai:");
                            for (int i = 1; i <= 5; i++)
                            {
                                for (int j = 1; j <= 5 - i; j++)
                                {
                                    Console.Write("  ");
                                }
                                for (int j = 1; j <= i; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }

                            Console.WriteLine("\nGoc Vuong o tren ben phai:");
                            for (int i = 5; i >= 1; i--)
                            {
                                for (int j = 1; j <= 5 - i; j++)
                                {
                                    Console.Write("  ");
                                }
                                for (int j = 1; j <= i; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }
                            break;
                        case 3:
                            Console.WriteLine("In Ra Tam Giac Can");
                            for (int i = 1; i <= 5; i++)
                            {
                                for (int j = 1; j <= 5 - i; j++)
                                {
                                    Console.Write(" ");
                                }
                                for (int j = 1; j <= 2 * i - 1; j++)
                                {
                                    Console.Write("*");
                                }
                                Console.WriteLine();
                            }
                            break;
                        case 4:
                            Console.WriteLine("Ket Thuc Chuong Trinh");
                            return;
                        default:
                            Console.WriteLine("Khong Co lua chon nay!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Nhap sai! Vui long nhap lai!");
                }
                Console.WriteLine();
            }
        }
    }
}