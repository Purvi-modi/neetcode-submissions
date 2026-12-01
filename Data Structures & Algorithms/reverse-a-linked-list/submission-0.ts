/**
 * Definition for singly-linked list.
 * class ListNode {
 *     constructor(val = 0, next = null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
class Solution {
    /**
     * @param {ListNode} head
     * @return {ListNode}
     */

    reverseList(head: ListNode | null): ListNode {
 
        /*
        prev = null
        curr = head
        next = curr-> next

        curr ->next =  prev 
        prev = curr
        curr = next
        
        */
        let prev = null
        let curr = head
        let next;

        while(curr != null){
            
            if(curr.next){
                next = curr.next 
            }
            curr.next=prev

            prev = curr
            curr = next
            next=null
        }
        return prev
    }

}
