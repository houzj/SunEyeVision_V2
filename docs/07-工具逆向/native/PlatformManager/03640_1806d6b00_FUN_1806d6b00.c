
void FUN_1806d6b00(longlong param_1,ulonglong *param_2)

{
  undefined *puVar1;
  undefined *puVar2;
  undefined4 *puVar3;
  undefined4 *puVar4;
  undefined4 uVar5;
  undefined4 auStackX_8 [2];
  
  FUN_1806d69e0(*(undefined8 *)(param_1 + 0x18));
  puVar1 = (undefined *)param_2[1];
  if ((puVar1 < &UNK_1807655a1) || (puVar2 = (undefined *)*param_2, &UNK_1807655a0 < puVar2)) {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = 2;
    }
  }
  else {
    if (puVar1 == (undefined *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)&UNK_1807655a0 - (longlong)puVar2 >> 2) * 4);
    }
  }
  param_2[1] = param_2[1] + 4;
  puVar3 = (undefined4 *)param_2[1];
  uVar5 = (undefined4)((param_1 - *(longlong *)(*(longlong *)(param_1 + 0x18) + 0x30)) / 0x28);
  auStackX_8[0] = uVar5;
  if ((auStackX_8 < puVar3) && (puVar4 = (undefined4 *)*param_2, puVar4 <= auStackX_8)) {
    if (puVar3 == (undefined4 *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] =
           *(undefined4 *)(*param_2 + ((longlong)auStackX_8 - (longlong)puVar4 >> 2) * 4);
    }
  }
  else {
    if (puVar3 == (undefined4 *)param_2[2]) {
      FUN_1806e2130(param_2,1);
    }
    if ((undefined4 *)param_2[1] != (undefined4 *)0x0) {
      *(undefined4 *)param_2[1] = uVar5;
    }
  }
  param_2[1] = param_2[1] + 4;
  return;
}

