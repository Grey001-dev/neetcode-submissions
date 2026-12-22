/** 
 * Forward declaration of guess API.
 * @param  num   your guess
 * @return 	     -1 if num is higher than the picked number
 *			      1 if num is lower than the picked number
 *               otherwise return 0
 * int guess(int num);
 */

public class Solution : GuessGame {
    public int GuessNumber(int n) {
        long l=1;
        long r=n;
        long avg=0;
        while(true){
            avg=(l+r)/2;
            if(guess((int)avg)==-1){
                r=avg-1;
            }else if(guess((int)avg)==1){
                l=avg+1;
            }else{
                return (int)avg;
            }
        }
        
    }
}