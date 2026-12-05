
void FUN_1806d6d90(longlong param_1,ulonglong *param_2)

{
  undefined *puVar1;
  undefined *puVar2;
  int *piVar3;
  int *piVar4;
  longlong lVar5;
  int iVar6;
  int aiStackX_8 [2];
  
  FUN_1806d68c0(*(undefined8 *)(param_1 + 0x10));
  puVar1 = (undefined *)param_2[1];
  if ((puVar1 < &UNK_18076559d) || (puVar2 = (undefined *)*param_2, &UNK_18076559c < puVar2)) {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = 8;
    }
  }
  else {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)&UNK_18076559c - (longlong)puVar2 >> 2) * 4);
    }
  }
  param_2[1] = param_2[1] + 4;
  piVar3 = (int *)param_2[1];
  param_1 = param_1 - *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x40);
  lVar5 = param_1 / 6 + (param_1 >> 0x3f);
  iVar6 = (int)(lVar5 >> 3) - (int)(lVar5 >> 0x3f);
  aiStackX_8[0] = iVar6;
  if ((aiStackX_8 < piVar3) && (piVar4 = (int *)*param_2, piVar4 <= aiStackX_8)) {
    if (piVar3 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)aiStackX_8 - (longlong)piVar4 >> 2) * 4);
    }
  }
  else {
    if (piVar3 == (int *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar6;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

