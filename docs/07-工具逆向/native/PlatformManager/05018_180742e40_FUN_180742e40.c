
ulonglong FUN_180742e40(longlong *param_1)

{
  longlong lVar1;
  undefined4 *puVar2;
  uint uVar3;
  undefined4 uVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  code *pcStack_28;
  longlong lStack_20;
  undefined8 uStack_18;
  
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if ((*param_1 != -1) || (uVar5 = FUN_180744d70(), (uVar5 & 0xffffffef) == 0)) {
    lVar1 = *param_1;
    if (*(int *)(lVar1 + 0x24) != 0xfacade2) {
      return 0x16;
    }
    uVar5 = FUN_180742200(lVar1);
    if ((int)uVar5 == 0) {
      uVar3 = FUN_180742200(lVar1 + 8);
      if (uVar3 != 0) {
        FUN_1807427e0(lVar1);
        return (ulonglong)uVar3;
      }
      if (*(int *)(lVar1 + 0x1c) == 0) {
        if (0 < *(int *)(lVar1 + 0x20)) {
          *(int *)(lVar1 + 0x18) = *(int *)(lVar1 + 0x18) - *(int *)(lVar1 + 0x20);
          *(undefined4 *)(lVar1 + 0x20) = 0;
        }
        if (0 < *(int *)(lVar1 + 0x18)) {
          *(int *)(lVar1 + 0x20) = -*(int *)(lVar1 + 0x18);
          puVar2 = puRam0000000180878b50;
          pcStack_28 = FUN_180744d40;
          lStack_20 = lVar1;
          if (puRam0000000180878b50 == (undefined4 *)0x0) {
            uVar6 = 0;
          }
          else {
            uVar4 = GetLastError();
            uVar6 = TlsGetValue(*puVar2);
            SetLastError(uVar4);
          }
          uStack_18 = uVar6;
          FUN_1807430f0(puRam0000000180878b50,&pcStack_28);
          do {
            uVar3 = FUN_180744250(lVar1 + 0x10,lVar1 + 8,0);
            if (uVar3 != 0) break;
          } while (*(int *)(lVar1 + 0x20) < 0);
          FUN_180744960(uVar3 != 0);
          if (uVar3 != 0) {
            return (ulonglong)uVar3;
          }
          *(undefined4 *)(lVar1 + 0x18) = 0;
        }
      }
      uVar5 = 0;
      *(int *)(lVar1 + 0x1c) = *(int *)(lVar1 + 0x1c) + 1;
    }
  }
  return uVar5;
}

