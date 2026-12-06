
void FUN_1801e7af0(longlong *param_1)

{
  int iVar1;
  DWORD DVar2;
  
  iVar1 = FUN_1801e4bd0(param_1 + 1);
  if (iVar1 == 0) {
    if (*param_1 != 0) {
      DVar2 = WaitForSingleObject((HANDLE)param_1[2],0);
      if (DVar2 != 0) {
        *(int *)param_1 = (int)*param_1 + 1;
      }
    }
    FUN_1801e51b0(param_1 + 1);
  }
  return;
}

