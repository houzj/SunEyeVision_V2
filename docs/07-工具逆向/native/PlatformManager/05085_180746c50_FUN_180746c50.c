
undefined * FUN_180746c50(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x68);
  *(longlong *)(param_2 + 0x68) = lVar1;
  lVar2 = 0;
  if ((lVar1 != -1) && (lVar2 = __2_YAPEAX_K_Z(), lVar2 == 0)) {
    lVar2 = __Xbad_alloc_std__YAXXZ();
  }
  *(longlong *)(param_2 + 0x78) = lVar2;
  return &UNK_1805782c7;
}

