
void FUN_180184720(longlong param_1,ulonglong *param_2)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined *puVar3;
  undefined4 uVar4;
  undefined4 local_res8 [2];
  
  if (*(longlong *)(param_1 + 0x18) == 0) {
    puVar3 = &DAT_18020c824;
  }
  else {
    FUN_180184600();
    puVar3 = &DAT_18020c838;
  }
  FUN_18001ef50(param_2,puVar3);
  if (*(longlong *)(param_1 + 0x18) == 0) {
    uVar4 = (undefined4)((param_1 - *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x60)) / 0x38);
  }
  else {
    uVar4 = (undefined4)((param_1 - *(longlong *)(*(longlong *)(param_1 + 0x18) + 0x60)) / 0x38);
  }
  puVar1 = (undefined4 *)param_2[1];
  local_res8[0] = uVar4;
  if ((local_res8 < puVar1) && (puVar2 = (undefined4 *)*param_2, puVar2 <= local_res8)) {
    if (puVar1 == (undefined4 *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)local_res8 - (longlong)puVar2 >> 2) * 4);
      param_2[1] = param_2[1] + 4;
      return;
    }
  }
  else {
    if (puVar1 == (undefined4 *)param_2[2]) {
      FUN_18001f010(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = uVar4;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

