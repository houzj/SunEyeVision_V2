
undefined * FUN_18074723c(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  
  puVar1 = *(undefined8 **)(param_2 + 0x30);
  puVar1[3] = 7;
  puVar1[2] = 0;
  *(undefined2 *)puVar1 = 0;
  uVar2 = *(ulonglong *)(param_2 + 0x60);
  if (uVar2 < 8) {
    lVar3 = *(longlong *)(param_2 + 0x58) + 1;
    if (lVar3 != 0) {
      memmove(puVar1,param_2 + 0x48,lVar3 * 2);
      uVar2 = *(ulonglong *)(param_2 + 0x60);
    }
  }
  else {
    *puVar1 = *(undefined8 *)(param_2 + 0x48);
  }
  puVar1[2] = *(undefined8 *)(param_2 + 0x58);
  puVar1[3] = uVar2;
  return &UNK_18057b67b;
}

