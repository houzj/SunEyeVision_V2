
ulonglong FUN_1800ab630(ushort *param_1,ushort *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  int iVar4;
  
  uVar1 = *(ulonglong *)(param_2 + 8);
  if (7 < *(ulonglong *)(param_2 + 0xc)) {
    param_2 = *(ushort **)param_2;
  }
  uVar2 = *(ulonglong *)(param_1 + 8);
  if (7 < *(ulonglong *)(param_1 + 0xc)) {
    param_1 = *(ushort **)param_1;
  }
  uVar3 = uVar1;
  if (uVar2 < uVar1) {
    uVar3 = uVar2;
  }
  do {
    if (uVar3 == 0) {
      iVar4 = 0;
LAB_1800ab669:
      uVar3 = (ulonglong)iVar4;
      if (iVar4 == 0) {
        if (uVar2 < uVar1) {
          return 0xffffffff;
        }
        uVar3 = (ulonglong)(uVar2 != uVar1);
      }
      return uVar3;
    }
    if (*param_1 != *param_2) {
      iVar4 = 1;
      if (*param_1 < *param_2) {
        iVar4 = -1;
      }
      goto LAB_1800ab669;
    }
    param_1 = param_1 + 1;
    param_2 = param_2 + 1;
    uVar3 = uVar3 - 1;
  } while( true );
}

