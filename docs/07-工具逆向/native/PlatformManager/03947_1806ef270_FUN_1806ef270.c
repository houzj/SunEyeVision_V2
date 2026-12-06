
undefined8 FUN_1806ef270(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768eb0,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768eb0,&UNK_180768978,uVar4);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768eb0,10);
  }
  if (param_4 == 0) {
    param_4 = *(longlong *)(param_1 + 0x50);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar2 = FUN_18072d650(*(int *)(param_1 + 0x34) + param_2,param_3,param_4);
    return uVar2;
  }
  func_0x0001806e8690(param_1,param_2,param_3);
  lVar1 = *(longlong *)(param_3 + 0x58);
  if (lVar1 != 0) {
    if (*(int *)((longlong)*(int *)(param_1 + 0x2c) +
                 (longlong)(int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30)
                 * 4 + param_2) != *(int *)(param_3 + 0x38)) {
      return 0;
    }
    *(undefined4 *)
     ((longlong)*(int *)(param_1 + 0x2c) +
      (longlong)(int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) * 4 +
     param_2) = 0;
  }
  puVar3 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
  uVar2 = *puVar3;
  *puVar3 = 0;
  return uVar2;
}

