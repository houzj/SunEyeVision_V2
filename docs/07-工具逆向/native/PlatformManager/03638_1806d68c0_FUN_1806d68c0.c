
void FUN_1806d68c0(longlong param_1,ulonglong *param_2)

{
  int *piVar1;
  int *piVar2;
  undefined *puVar3;
  int iVar4;
  int aiStackX_8 [2];
  
  if (*(longlong *)(param_1 + 0x18) == 0) {
    puVar3 = &UNK_180765580;
  }
  else {
    FUN_1806d68c0();
    puVar3 = &UNK_180765594;
  }
  FUN_1806e3fa0(param_2,puVar3);
  if (*(longlong *)(param_1 + 0x18) == 0) {
    param_1 = param_1 - *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x50);
    param_1 = param_1 + SUB168(SEXT816(-0x3cf3cf3cf3cf3cf3) * SEXT816(param_1),8);
    iVar4 = (int)(param_1 >> 7) - (int)(param_1 >> 0x3f);
  }
  else {
    param_1 = param_1 - *(longlong *)(*(longlong *)(param_1 + 0x18) + 0x50);
    param_1 = SUB168(SEXT816(-0x3cf3cf3cf3cf3cf3) * SEXT816(param_1),8) + param_1;
    iVar4 = (int)(param_1 >> 7) - (int)(param_1 >> 0x3f);
  }
  piVar1 = (int *)param_2[1];
  aiStackX_8[0] = iVar4;
  if ((aiStackX_8 < piVar1) && (piVar2 = (int *)*param_2, piVar2 <= aiStackX_8)) {
    if (piVar1 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)aiStackX_8 - (longlong)piVar2 >> 2) * 4);
    }
  }
  else {
    if (piVar1 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar4;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

