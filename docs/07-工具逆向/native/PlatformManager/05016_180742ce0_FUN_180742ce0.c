
ulonglong FUN_180742ce0(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  uint uVar3;
  ulonglong uVar4;
  
  if ((param_1 != (longlong *)0x0) && (*param_1 != 0)) {
    if ((*param_1 == -1) && (uVar4 = FUN_180744d70(), (uVar4 & 0xffffffef) != 0)) {
      return uVar4;
    }
    lVar2 = *param_1;
    if (*(int *)(lVar2 + 0x24) == 0xfacade2) {
      uVar4 = FUN_180742200(lVar2);
      if ((int)uVar4 == 0) {
        *(int *)(lVar2 + 0x18) = *(int *)(lVar2 + 0x18) + 1;
        if (*(int *)(lVar2 + 0x18) == 0x7fffffff) {
          uVar3 = FUN_180742200(lVar2 + 8);
          if (uVar3 != 0) {
code_r0x000180742d6c:
            FUN_1807427e0(lVar2);
            return (ulonglong)uVar3;
          }
          iVar1 = *(int *)(lVar2 + 0x20);
          *(undefined4 *)(lVar2 + 0x20) = 0;
          *(int *)(lVar2 + 0x18) = *(int *)(lVar2 + 0x18) - iVar1;
          uVar3 = FUN_1807427e0(lVar2 + 8);
          if (uVar3 != 0) goto code_r0x000180742d6c;
        }
        uVar4 = FUN_1807427e0(lVar2);
      }
      return uVar4;
    }
  }
  return 0x16;
}

