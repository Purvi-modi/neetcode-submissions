/**
 * Definition for a binary tree node.
 * class TreeNode {
 *     constructor(val = 0, left = null, right = null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

class Solution {
    /**
     * @param {TreeNode} root
     * @return {number}
     */
    max: number;

    constructor(){
        this.max = 0;
    }

    maxDepth(root: TreeNode | null): number {

        this.traverse(root,1)
        return this.max;
    }

    traverse(node: TreeNode, depth: number){
        if(node==null) return;
        if(depth > this.max) {
            this.max = depth;
        }
        this.traverse(node.left, depth+1);
        this.traverse(node.right, depth+1);
    }
}
