using System;
using TP_MOD4;

namespace TP_MODUL4_NIM
{
    class Program
    {
        static void Main(string[] args)
        { 
            KodePos kodePos = new KodePos();
            Console.WriteLine("Kode Pos Batununggal: " + kodePos.getKodePos("Batununggal"));
            Console.WriteLine("Kode Pos Kujangsari: " + kodePos.getKodePos("Kujangsari"));
            Console.WriteLine("Kode Pos Maleer: " + kodePos.getKodePos("Maleer"));

            Console.WriteLine();
            DoorMachine pintu = new DoorMachine();
            pintu.UbahState();
            pintu.UbahState();
        }
    }
}