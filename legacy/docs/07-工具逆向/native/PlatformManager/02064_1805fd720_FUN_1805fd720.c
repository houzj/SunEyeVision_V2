
undefined8 FUN_1805fd720(longlong param_1,int param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_1805fdf10(param_1 + 0x20);
  }
  plVar1 = *(longlong **)(param_1 + 0x38);
  plVar2 = plVar1 + 2;
  *(longlong **)(param_1 + 0x38) = plVar2;
  if (plVar1 != (longlong *)0x0) {
    plVar1[1] = 0;
    plVar2 = (longlong *)0xb6;
    *plVar1 = (longlong)param_2;
    if (-1 < param_2) {
      plVar2 = (longlong *)0x1f6;
    }
    *(short *)((longlong)plVar1 + 0xe) = (short)plVar2;
  }
  return CONCAT71((int7)((ulonglong)plVar2 >> 8),1);
}

