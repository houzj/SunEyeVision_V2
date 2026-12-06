
undefined8 FUN_1805fd790(longlong param_1,uint param_2)

{
  ulonglong *puVar1;
  ulonglong *puVar2;
  
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_1805fdf10(param_1 + 0x20);
  }
  puVar1 = *(ulonglong **)(param_1 + 0x38);
  puVar2 = puVar1 + 2;
  *(ulonglong **)(param_1 + 0x38) = puVar2;
  if (puVar1 != (ulonglong *)0x0) {
    puVar1[1] = 0;
    *puVar1 = (ulonglong)param_2;
    puVar2 = (ulonglong *)0x1d6;
    *(ushort *)((longlong)puVar1 + 0xe) = ~(ushort)(param_2 >> 0x1a) & 0x20 | 0x1d6;
  }
  return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
}

