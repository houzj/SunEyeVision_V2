
longlong FUN_18014d098(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar1 = *param_1;
  lVar4 = 0;
  while( true ) {
    while( true ) {
      lVar3 = lVar1;
      if (lVar3 == 0) {
        return lVar4;
      }
      iVar2 = func_0x00018014cc30(param_2);
      if (-1 < iVar2) break;
      lVar1 = *(longlong *)(lVar3 + 0x50);
      lVar4 = lVar3;
    }
    if (iVar2 < 1) break;
    lVar1 = *(longlong *)(lVar3 + 0x58);
  }
  return lVar3;
}

