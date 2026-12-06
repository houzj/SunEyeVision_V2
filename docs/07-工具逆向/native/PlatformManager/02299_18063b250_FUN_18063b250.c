
undefined8 FUN_18063b250(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  if ((param_2 >> 0x20 & 0x7ff00000) == 0x7ff00000) {
    return 0x7ff0000000000000;
  }
  lVar2 = *param_1;
  if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 0x19) {
    FUN_1805fbdb0(lVar2,0x19);
  }
  lVar1 = *(longlong *)(lVar2 + 0x18);
  *(longlong *)(lVar2 + 0x18) = lVar1 + 0x19;
  lVar2 = FUN_18063af80((int)param_2,lVar1,(int)param_1[7]);
  lVar2 = (lVar2 - lVar1) + -0x19;
  *(longlong *)(*param_1 + 0x18) = *(longlong *)(*param_1 + 0x18) + lVar2;
  return CONCAT71((int7)((ulonglong)lVar2 >> 8),1);
}

