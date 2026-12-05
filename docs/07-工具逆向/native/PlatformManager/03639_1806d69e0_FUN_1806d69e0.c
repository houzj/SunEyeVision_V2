
void FUN_1806d69e0(longlong param_1,ulonglong *param_2)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined *puVar3;
  undefined4 uVar4;
  undefined4 auStackX_8 [2];
  
  if (*(longlong *)(param_1 + 0x18) == 0) {
    puVar3 = &UNK_180765584;
  }
  else {
    FUN_1806d68c0();
    puVar3 = &UNK_180765598;
  }
  FUN_1806e3fa0(param_2,puVar3);
  if (*(longlong *)(param_1 + 0x18) == 0) {
    uVar4 = (undefined4)((param_1 - *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x60)) / 0x38);
  }
  else {
    uVar4 = (undefined4)((param_1 - *(longlong *)(*(longlong *)(param_1 + 0x18) + 0x60)) / 0x38);
  }
  puVar1 = (undefined4 *)param_2[1];
  auStackX_8[0] = uVar4;
  if ((auStackX_8 < puVar1) && (puVar2 = (undefined4 *)*param_2, puVar2 <= auStackX_8)) {
    if (puVar1 == (undefined4 *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)auStackX_8 - (longlong)puVar2 >> 2) * 4);
      param_2[1] = param_2[1] + 4;
      return;
    }
  }
  else {
    if (puVar1 == (undefined4 *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = uVar4;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

