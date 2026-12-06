
undefined8 FUN_180077cd0(longlong param_1,ulonglong param_2)

{
  ulonglong *puVar1;
  undefined8 uVar2;
  ulonglong *puVar3;
  
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_180078920(param_1 + 0x20);
  }
  puVar1 = *(ulonglong **)(param_1 + 0x38);
  puVar3 = puVar1 + 2;
  *(ulonglong **)(param_1 + 0x38) = puVar3;
  if (puVar1 != (ulonglong *)0x0) {
    puVar1[1] = 0;
    puVar3 = (ulonglong *)0x0;
    *puVar1 = param_2;
    *(undefined2 *)((longlong)puVar1 + 0xe) = 0x96;
    if (-1 < (longlong)param_2) {
      *(undefined2 *)((longlong)puVar1 + 0xe) = 0x196;
      uVar2 = 0xffffffff00000000;
      if ((param_2 & 0xffffffff00000000) == 0) {
        uVar2 = 0x1d6;
        *(undefined2 *)((longlong)puVar1 + 0xe) = 0x1d6;
      }
      uVar2 = CONCAT71((int7)((ulonglong)uVar2 >> 8),1);
      if ((param_2 & 0xffffffff80000000) != 0) {
        return uVar2;
      }
      *(ushort *)((longlong)puVar1 + 0xe) = *(ushort *)((longlong)puVar1 + 0xe) | 0x20;
      return uVar2;
    }
    if (-0x80000001 < (longlong)param_2) {
      puVar3 = (ulonglong *)0x0;
      *(undefined2 *)((longlong)puVar1 + 0xe) = 0xb6;
    }
  }
  return CONCAT71((int7)((ulonglong)puVar3 >> 8),1);
}

