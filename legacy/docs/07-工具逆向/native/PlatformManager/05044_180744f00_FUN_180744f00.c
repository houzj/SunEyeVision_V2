
void FUN_180744f00(longlong *param_1)

{
  int iVar1;
  
  iVar1 = FUN_180742200(param_1 + 1);
  if (iVar1 == 0) {
    if (*param_1 != 0) {
      iVar1 = WaitForSingleObject(param_1[2],0);
      if (iVar1 != 0) {
        *(int *)param_1 = (int)*param_1 + 1;
      }
    }
    FUN_1807427e0(param_1 + 1);
  }
  return;
}

