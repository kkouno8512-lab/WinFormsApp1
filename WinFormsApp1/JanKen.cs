using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    enum Hand
    {
        Rock,
        Scissors,
        Paper,
    }

    enum Result
    {
        PlayerWin,
        PlayerLose,
        Draw,
    }
    internal class JanKen
    {
        public JanKen()
        {
        }

        public string RunJanken(Hand userHand)
        {
            Hand cpuHand = ChoiceCpuHand();
            Result result = Battle(userHand, cpuHand);
            return GetResultText(cpuHand, result);
        }

        private static string GetResultText(Hand cpuHand, Result result)
        {
            string retText = "CPUの手: " + cpuHand.ToString() + "\t";

            if (result == Result.PlayerWin)
            {
                retText = retText + "You Win";

            }
            else if (result == Result.PlayerLose)
            {
                retText = retText + "You Lose";

            }
            else
            {
                retText = retText + "Draw";
            }

            return retText;
        }

        private Hand ChoiceCpuHand()
        {
            int seed = DateTime.Now.Millisecond;
            if ((seed % 3) == 0)
            {
                return Hand.Scissors;
            }
            else if ((seed % 3) == 1)
            {
                return Hand.Paper;
            }
            return Hand.Rock;
        }

        private Result Battle(Hand userHand, Hand cpuHand)
        {
            if (userHand == cpuHand)
            { 
                return Result.Draw;
            }

            if (userHand == Hand.Rock)
            {
                if (cpuHand == Hand.Scissors)
                {
                    return Result.PlayerWin;
                }
                else
                {
                    return Result.PlayerLose;
                }
            }
            else if (userHand == Hand.Scissors)
            {
                if (cpuHand == Hand.Paper)
                {
                    return Result.PlayerWin;
                }
                else
                {
                    return Result.PlayerLose;
                }
            }
            else if (userHand == Hand.Paper)
            {
                if (cpuHand == Hand.Rock)
                {
                    return Result.PlayerWin;
                }
                else
                {
                    return Result.PlayerLose;
                }
            }

            throw new Exception();
        }
    }
}
