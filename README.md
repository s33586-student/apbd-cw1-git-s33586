APBD_Task1
done by s33586
-Change that was made in 6 task-

# 1. When does Git perform a fast-forward and when is a merge commit created?
Git performs fast-forward merge when there are some commits in feature branch and no new commits in main branch since creating feature branch. Merge just put all commits in line.
And merge commit is created when there are new commits in both branches and Git tries to combine them.

# 2. What is the practical difference between merge and rebase?
Merge combines the histories of two branches.  
Rebase moves commits from one branch on top of another branch.

# 3. How was the conflict resolved in your repository?
A merge conflict occurred because the same line in 'Program.cs' was modified differently in main and feature-conflict branches.
The causes of conflict were manually reviewed and replaced with a final version of the code that keeps the program working.