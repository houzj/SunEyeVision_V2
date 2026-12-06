
void FUN_1801954a0(longlong *param_1,longlong *param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  
  if (*param_2 == *param_1) {
    lVar2 = param_1[2];
    param_1[2] = param_2[2];
    param_2[2] = lVar2;
    lVar2 = param_1[1];
    *(int *)(param_1 + 1) = (int)param_2[1];
    *(int *)(param_2 + 1) = (int)lVar2;
    uVar1 = *(undefined4 *)((longlong)param_1 + 0xc);
    *(undefined4 *)((longlong)param_1 + 0xc) = *(undefined4 *)((longlong)param_2 + 0xc);
    *(undefined4 *)((longlong)param_2 + 0xc) = uVar1;
    return;
  }
  FUN_180195540();
  return;
}

