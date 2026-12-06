
ulonglong FUN_180742da0(longlong *param_1)

{
  int *piVar1;
  uint uVar2;
  ulonglong uVar3;
  longlong lVar4;
  
  if ((param_1 == (longlong *)0x0) || (lVar4 = *param_1, lVar4 == 0)) {
    return 0x16;
  }
  if (lVar4 == -1) {
    return 0;
  }
  if (*(int *)(lVar4 + 0x24) == 0xfacade2) {
    if (*(int *)(lVar4 + 0x1c) == 0) {
      uVar3 = FUN_180742200();
      if ((int)uVar3 != 0) {
        return uVar3;
      }
      piVar1 = (int *)(lVar4 + 0x20);
      *piVar1 = *piVar1 + 1;
      uVar2 = 0;
      if (*piVar1 == 0) {
        uVar2 = FUN_1807443b0(lVar4 + 0x10,0);
      }
      lVar4 = lVar4 + 8;
    }
    else {
      *(int *)(lVar4 + 0x1c) = *(int *)(lVar4 + 0x1c) + -1;
      uVar2 = FUN_1807427e0(lVar4 + 8);
    }
    uVar3 = FUN_1807427e0(lVar4);
    uVar3 = uVar3 & 0xffffffff;
    if (uVar2 != 0) {
      uVar3 = (ulonglong)uVar2;
    }
    return uVar3;
  }
  return 0x16;
}

