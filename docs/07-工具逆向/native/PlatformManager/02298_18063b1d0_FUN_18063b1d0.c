
undefined8 FUN_18063b1d0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar2 = *param_1;
  if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 0x14) {
    FUN_1805fbdb0(lVar2,0x14);
  }
  lVar1 = *(longlong *)(lVar2 + 0x18);
  *(longlong *)(lVar2 + 0x18) = lVar1 + 0x14;
  lVar2 = FUN_18063a230(param_2,lVar1);
  lVar2 = (lVar2 - lVar1) + -0x14;
  *(longlong *)(*param_1 + 0x18) = *(longlong *)(*param_1 + 0x18) + lVar2;
  return CONCAT71((int7)((ulonglong)lVar2 >> 8),1);
}

