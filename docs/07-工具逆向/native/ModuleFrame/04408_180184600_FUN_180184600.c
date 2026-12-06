
void FUN_180184600(longlong param_1,ulonglong *param_2)

{
  int *piVar1;
  int *piVar2;
  undefined *puVar3;
  int iVar4;
  int local_res8 [2];
  
  if (*(longlong *)(param_1 + 0x18) == 0) {
    puVar3 = &DAT_18020c820;
  }
  else {
    FUN_180184600();
    puVar3 = &DAT_18020c834;
  }
  FUN_18001ef50(param_2,puVar3);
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
  local_res8[0] = iVar4;
  if ((local_res8 < piVar1) && (piVar2 = (int *)*param_2, piVar2 <= local_res8)) {
    if (piVar1 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)local_res8 - (longlong)piVar2 >> 2) * 4);
    }
  }
  else {
    if (piVar1 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar4;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

