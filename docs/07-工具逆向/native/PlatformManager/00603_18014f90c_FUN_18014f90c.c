
longlong FUN_18014f90c(longlong *param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar2 = *param_1;
  lVar3 = 0;
  iVar1 = 0;
  while( true ) {
    while( true ) {
      if (lVar2 == 0) {
        *(undefined8 *)(param_2 + 0x48) = 0;
        *(undefined8 *)(param_2 + 0x40) = 0;
        *(longlong *)(param_2 + 0x50) = lVar3;
        *(undefined4 *)(param_2 + 0x58) = 1;
        if (lVar3 == 0) {
          *param_1 = param_2;
        }
        else if (iVar1 < 0) {
          *(longlong *)(lVar3 + 0x40) = param_2;
        }
        else {
          *(longlong *)(lVar3 + 0x48) = param_2;
        }
        FUN_18014f308(param_1,param_2);
        return 0;
      }
      lVar3 = lVar2;
      iVar1 = func_0x00018014f2d8(param_2);
      if (-1 < iVar1) break;
      lVar2 = *(longlong *)(lVar2 + 0x40);
    }
    if (iVar1 < 1) break;
    lVar2 = *(longlong *)(lVar2 + 0x48);
  }
  return lVar2;
}

