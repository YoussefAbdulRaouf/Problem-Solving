public class Solution {
    public bool CanAliceWin(int n) {
        int toRemove = 10;
        while(n >= toRemove) n-= toRemove--;
        return toRemove % 2 == 1;
    }
}