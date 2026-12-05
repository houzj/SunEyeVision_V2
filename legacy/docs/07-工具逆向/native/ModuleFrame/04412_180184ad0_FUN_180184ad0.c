
void FUN_180184ad0(longlong param_1,ulonglong *param_2)

{
  undefined *puVar1;
  undefined *puVar2;
  int *piVar3;
  int *piVar4;
  longlong lVar5;
  int iVar6;
  int local_res8 [2];
  
  FUN_180184600(*(undefined8 *)(param_1 + 0x10));
  puVar1 = (undefined *)param_2[1];
  if ((puVar1 < &UNK_18020c83d) || (puVar2 = (undefined *)*param_2, &DAT_18020c83c < puVar2)) {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = 8;
    }
  }
  else {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)&DAT_18020c83c - (longlong)puVar2 >> 2) * 4);
    }
  }
  param_2[1] = param_2[1] + 4;
  piVar3 = (int *)param_2[1];
  param_1 = param_1 - *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x40);
  lVar5 = param_1 / 6 + (param_1 >> 0x3f);
  iVar6 = (int)(lVar5 >> 3) - (int)(lVar5 >> 0x3f);
  local_res8[0] = iVar6;
  if ((local_res8 < piVar3) && (piVar4 = (int *)*param_2, piVar4 <= local_res8)) {
    if (piVar3 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)local_res8 - (longlong)piVar4 >> 2) * 4);
    }
  }
  else {
    if (piVar3 == (int *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((int *)param_2[1] != (int *)0x0) {
      *(int *)param_2[1] = iVar6;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

