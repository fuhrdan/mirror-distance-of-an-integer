//*****************************************************************************
//** 3783. Mirror Distance of an Integer                            leetcode **
//*****************************************************************************
//** Digits march forward, then backward they glide,
//** A number meets its mirror, no place left to hide.
//** The gap between selves, both twisted and true,
//** Is the distance of difference in a reflected view.
//*****************************************************************************

int reverse(int n)
{
    int ans = 0;

    while (n > 0)
    {
        int x = n % 10;
        ans = ans * 10 + x;
        n /= 10;
    }

    return ans;
}

int mirrorDistance(int n)
{
    int rev = reverse(n);
    int diff = n - rev;

    if (diff < 0)
    {
        diff = -diff;
    }

    return diff;
}