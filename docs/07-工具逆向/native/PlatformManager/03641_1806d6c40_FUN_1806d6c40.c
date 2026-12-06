
void FUN_1806d6c40(longlong param_1,ulonglong *param_2)

{
  int *piVar1;
  int *piVar2;
  undefined *puVar3;
  longlong lVar4;
  int iVar5;
  int aiStackX_8 [2];
  
  if (*(char *)(param_1 + 0x44) == '\0') {
    FUN_1806d68c0(*(undefined8 *)(param_1 + 0x50));
    puVar3 = &UNK_18076558c;
  }
  else if (*(longlong *)(param_1 + 0x60) == 0) {
    puVar3 = &UNK_180765588;
  }
  else {
    FUN_1806d68c0();
    puVar3 = &UNK_180765590;
  }
  FUN_1806e3fa0(param_2,puVar3);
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
  aiStackX_8[0] = iVar5;
  if ((aiStackX_8 < piVar1) && (piVar2 = (int *)*param_2, piVar2 <= aiStackX_8)) {
    if (piVar1 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)aiStackX_8 - (longlong)piVar2 >> 2) * 4);
      param_2[1] = param_2[1] + 4;
      return;
    }
  }
  else {
    if (piVar1 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar5;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

