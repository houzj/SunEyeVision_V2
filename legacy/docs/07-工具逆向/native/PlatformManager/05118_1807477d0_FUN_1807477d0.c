
undefined * FUN_1807477d0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  
  lVar1 = *(longlong *)(param_2 + 0x68);
  *(longlong *)(param_2 + 0x68) = lVar1;
  lVar2 = 0;
  uVar3 = lVar1 + 1;
  if (uVar3 != 0) {
    if (uVar3 < 0x8000000000000000) {
      lVar2 = __2_YAPEAX_K_Z(uVar3 * 2);
      if (lVar2 != 0) goto code_r0x00018074780f;
    }
    lVar2 = __Xbad_alloc_std__YAXXZ();
  }
code_r0x00018074780f:
  *(longlong *)(param_2 + 0x78) = lVar2;
  return &UNK_18058314d;
}

