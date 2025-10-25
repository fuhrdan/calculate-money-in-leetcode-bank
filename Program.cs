//*****************************************************************************
//** 1716. Calculate Money in Leetcode Bank                         leetcode **
//*****************************************************************************
//** Each Monday he starts with a coin in his hand,
//** And adds one more as the days expand.
//** Week by week, his savings climb high,
//** Till the sum meets the stars in Hercy’s sky.
//*****************************************************************************

int totalMoney(int n)
{
    int money = 0;
    int monday = 1;
    int day = 0;

    for (int i = 1; i <= n; i++)
    {
        money += monday + day;
        day++;

        if (day == 7)
        {
            day = 0;
            monday++;
        }
    }

    return money;
}