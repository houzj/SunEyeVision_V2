
void FUN_180184980(longlong param_1,ulonglong *param_2)

{
  int *piVar1;
  int *piVar2;
  undefined *puVar3;
  longlong lVar4;
  int iVar5;
  int local_res8 [2];
  
  if (*(char *)(param_1 + 0x44) == '\0') {
    FUN_180184600(*(undefined8 *)(param_1 + 0x50));
    puVar3 = &DAT_18020c82c;
  }
  else if (*(longlong *)(param_1 + 0x60) == 0) {
    puVar3 = &DAT_18020c828;
  }
  else {
    FUN_180184600();
    puVar3 = &DAT_18020c830;
  }
  FUN_18001ef50(param_2,puVar3);
  if (*(char *)(param_1 + 0x44) == '\0') {
    param_1 = param_1 - *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x30);
    lVar4 = param_1 / 0x12 + (param_1 >> 0x3f);
    iVar5 = (int)(lVar4 >> 3) - (int)(lVar4 >> 0x3f);
  }
  else {
    if (*(longlong *)(param_1 + 0x60) == 0) {
      lVar4 = *(longlong *)(*(longlong *)(param_1 + 0x30) + 0x88);
    }
    else {
      lVar4 = *(longlong *)(*(longlong *)(param_1 + 0x60) + 0x80);
    }
    iVar5 = (int)((param_1 - lVar4) / 0x90);
  }
  piVar1 = (int *)param_2[1];
  local_res8[0] = iVar5;
  if ((local_res8 < piVar1) && (piVar2 = (int *)*param_2, piVar2 <= local_res8)) {
    if (piVar1 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)local_res8 - (longlong)piVar2 >> 2) * 4);
      param_2[1] = param_2[1] + 4;
      return;
    }
  }
  else {
    if (piVar1 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar5;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

