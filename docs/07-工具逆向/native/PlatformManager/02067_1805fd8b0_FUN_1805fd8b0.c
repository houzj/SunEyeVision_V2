
undefined8 FUN_1805fd8b0(longlong param_1,ulonglong param_2)

{
  ulonglong *puVar1;
  undefined8 uVar2;
  
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_1805fdf10(param_1 + 0x20);
  }
  puVar1 = *(ulonglong **)(param_1 + 0x38);
  *(ulonglong **)(param_1 + 0x38) = puVar1 + 2;
  if (puVar1 == (ulonglong *)0x0) {
    uVar2 = 1;
  }
  else {
    puVar1[1] = 0;
    *puVar1 = param_2;
    *(undefined2 *)((longlong)puVar1 + 0xe) = 0x116;
    if ((param_2 & 0x8000000000000000) == 0) {
      *(undefined2 *)((longlong)puVar1 + 0xe) = 0x196;
    }
    if ((param_2 & 0xffffffff00000000) == 0) {
      *(ushort *)((longlong)puVar1 + 0xe) = *(ushort *)((longlong)puVar1 + 0xe) | 0x40;
    }
    uVar2 = 0xffffffff00000001;
    if ((param_2 & 0xffffffff80000000) == 0) {
      *(ushort *)((longlong)puVar1 + 0xe) = *(ushort *)((longlong)puVar1 + 0xe) | 0x20;
      return uVar2;
    }
  }
  return uVar2;
}

