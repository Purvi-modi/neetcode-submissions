public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        
        // find the possible arrary in which target is using binary search for arrays
        // perform binary search in that array/

        // we can find smaal and large for all rows
        // whicever fit conditions is the array

        for(int i =0 ; i<matrix.Length;i++){

            int[] row = matrix[i];
            int min = row[0];
            int max = row[row.Length-1];
            if(target==min || target == max){
                return true;
            }
            else if(target > min && target < max){
                return binarySearch(row,target);
            }
        }
        return false;
    }

    public bool binarySearch(int[] nums, int target){
        int l =0;
        int h = nums.Length-1;
        int mid=0;
        while(l<=h){
            mid = (l+h)/2;

            if(target == nums[mid]){
                return true;
            }
            else if(target < nums[mid]){
                h=mid-1;
            }
            else if(target>nums[mid]){
                l=mid+1;
            }
        }
        return false;
    }
}
