
ulonglong FUN_180742930(longlong *param_1)

{
  longlong **pplVar1;
  uint uVar2;
  uint uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong **pplVar7;
  longlong lVar8;
  bool bVar9;
  longlong *plStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  pplVar7 = pplRam0000000180878b98;
  uVar4 = 0;
  uVar3 = 0;
  uVar2 = 0;
  if ((param_1 != (longlong *)0x0) && (lVar8 = *param_1, lVar8 != 0)) {
    if (lVar8 == -1) {
      uStack_20 = 0;
      lStack_28 = 0;
      lStack_30 = 0;
      plStack_38 = (longlong *)0x180878b98;
      LOCK();
      UNLOCK();
      pplVar1 = &plStack_38;
      if (pplRam0000000180878b98 != (longlong **)0x0) {
        pplVar1 = pplRam0000000180878b98 + 1;
        pplRam0000000180878b98 = &plStack_38;
        *pplVar1 = (longlong *)&plStack_38;
        LOCK();
        plVar5 = pplVar7[3];
        bVar9 = plVar5 == (longlong *)0x0;
        if (bVar9) {
          pplVar7[3] = (longlong *)0xffffffffffffffff;
          plVar5 = (longlong *)0x0;
        }
        UNLOCK();
        if (!bVar9) {
          SetEvent(plVar5);
        }
        LOCK();
        UNLOCK();
        pplVar1 = pplRam0000000180878b98;
        if (lStack_28 == 0) {
          lVar6 = CreateEventA(0,0,0,0);
          LOCK();
          bVar9 = lStack_28 == 0;
          lVar8 = lVar6;
          if (!bVar9) {
            lVar8 = lStack_28;
          }
          lStack_28 = lVar8;
          UNLOCK();
          if (bVar9) {
            WaitForSingleObject(lVar6,0xffffffff);
          }
          CloseHandle(lVar6);
          pplVar1 = pplRam0000000180878b98;
        }
      }
      pplRam0000000180878b98 = pplVar1;
      if (*param_1 == -1) {
        *param_1 = 0;
      }
      else {
        uVar4 = 0x10;
      }
      LOCK();
      UNLOCK();
      if (lStack_30 == 0) {
        LOCK();
        pplVar7 = (longlong **)*plStack_38;
        if (&plStack_38 == pplVar7) {
          *plStack_38 = 0;
          pplVar7 = &plStack_38;
        }
        UNLOCK();
        if (&plStack_38 == pplVar7) goto DAT_180742b1b;
        FUN_1807445c0(&uStack_20);
        LOCK();
        UNLOCK();
      }
      LOCK();
      lVar8 = *(longlong *)(lStack_30 + 0x10);
      bVar9 = lVar8 == 0;
      if (bVar9) {
        *(longlong *)(lStack_30 + 0x10) = -1;
        lVar8 = 0;
      }
      UNLOCK();
      if (!bVar9) {
        SetEvent(lVar8);
      }
      goto DAT_180742b1b;
    }
    if (*(int *)(lVar8 + 0x24) == 0xfacade2) {
      uVar4 = FUN_180742200(lVar8);
      if ((int)uVar4 != 0) {
        return uVar4;
      }
      uVar2 = FUN_180742200(lVar8 + 8);
      if (uVar2 == 0) {
        if ((*(int *)(lVar8 + 0x1c) < 1) && (*(int *)(lVar8 + 0x18) <= *(int *)(lVar8 + 0x20))) {
          *(undefined4 *)(lVar8 + 0x24) = 0;
          uVar2 = FUN_1807427e0(lVar8 + 8);
          if (uVar2 != 0) goto code_r0x000180742999;
          uVar4 = FUN_1807427e0(lVar8);
          if ((int)uVar4 != 0) {
            return uVar4;
          }
          *param_1 = 0;
          uVar2 = FUN_180741700(lVar8 + 0x10);
          uVar4 = (ulonglong)uVar2;
          uVar3 = FUN_180741f20(lVar8 + 8);
          uVar2 = FUN_180741f20(lVar8);
          free(lVar8);
        }
        else {
          uVar2 = FUN_1807427e0(lVar8 + 8);
          uVar4 = (ulonglong)uVar2;
          uVar3 = FUN_1807427e0(lVar8);
          uVar2 = 0x10;
        }
DAT_180742b1b:
        if ((int)uVar4 != 0) {
          return uVar4;
        }
        if (uVar3 != 0) {
          uVar2 = uVar3;
        }
        return (ulonglong)uVar2;
      }
code_r0x000180742999:
      FUN_1807427e0(lVar8);
      return (ulonglong)uVar2;
    }
  }
  return 0x16;
}

