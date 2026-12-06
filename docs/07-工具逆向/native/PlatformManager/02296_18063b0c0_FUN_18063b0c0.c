
undefined8 FUN_18063b0c0(longlong *param_1,undefined4 param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar2 = *param_1;
  if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 10) {
    FUN_1805fbdb0(lVar2,10);
  }
  lVar1 = *(longlong *)(lVar2 + 0x18);
  *(longlong *)(lVar2 + 0x18) = lVar1 + 10;
  lVar2 = FUN_18063a000(param_2,lVar1);
  lVar2 = (lVar2 - lVar1) + -10;
  *(longlong *)(*param_1 + 0x18) = *(longlong *)(*param_1 + 0x18) + lVar2;
  return CONCAT71((int7)((ulonglong)lVar2 >> 8),1);
}

