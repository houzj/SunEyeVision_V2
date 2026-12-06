
void FUN_1801a3ee0(longlong param_1,int param_2)

{
  if (*(int *)(param_1 + 8) < param_2) {
    FUN_1801a3d40(param_1,param_2 - *(int *)(param_1 + 8));
    return;
  }
  return;
}

