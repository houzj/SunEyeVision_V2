
longlong FUN_1801ca8b0(longlong param_1)

{
  longlong lVar1;
  uint7 uVar2;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x40);
  uVar2 = (uint7)((ulonglong)*(longlong *)(param_1 + 8) >> 8);
  if ((lVar1 != param_1) && (lVar1 != 0)) {
    return (ulonglong)uVar2 << 8;
  }
  return CONCAT71(uVar2,1);
}

