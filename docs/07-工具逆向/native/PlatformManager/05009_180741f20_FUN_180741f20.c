
ulonglong FUN_180741f20(ulonglong *param_1)

{
  ulonglong uVar1;
  longlong **pplVar2;
  int iVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong **pplVar7;
  longlong lVar8;
  ulonglong uVar9;
  bool bVar10;
  ulonglong uStackX_8;
  longlong *plStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  pplVar7 = pplRam0000000180878b80;
  uStackX_8 = *param_1;
  uVar9 = 0;
  if (uStackX_8 < 0xfffffffffffffffd) {
    uVar4 = FUN_1807425d0(&uStackX_8);
    uVar1 = uStackX_8;
    iVar3 = (int)uVar4;
    if ((iVar3 == 0) || (iVar3 == 0x7f)) {
      if ((*(int *)(uStackX_8 + 8) == 1) && (*(int *)(uStackX_8 + 4) != 1)) {
        *(int *)(uStackX_8 + 4) = *(int *)(uStackX_8 + 4) + -1;
        return 0x10;
      }
      *param_1 = 0;
      if (iVar3 == 0) {
        uVar4 = FUN_1807427e0(&uStackX_8);
        uVar9 = uVar4 & 0xffffffff;
        if ((int)uVar4 != 0) {
          *param_1 = uVar1;
          return uVar4;
        }
      }
      if (*(longlong *)(uVar1 + 0x28) != 0) {
        free();
      }
      iVar3 = CloseHandle(*(undefined8 *)(uVar1 + 0x20));
      if (iVar3 == 0) {
        *param_1 = uVar1;
        return 0x16;
      }
      free(uVar1);
      return uVar9;
    }
  }
  else {
    uStack_20 = 0;
    lStack_28 = 0;
    lStack_30 = 0;
    plStack_38 = (longlong *)0x180878b80;
    LOCK();
    UNLOCK();
    pplVar2 = &plStack_38;
    if (pplRam0000000180878b80 != (longlong **)0x0) {
      pplVar2 = pplRam0000000180878b80 + 1;
      pplRam0000000180878b80 = &plStack_38;
      *pplVar2 = (longlong *)&plStack_38;
      LOCK();
      plVar5 = pplVar7[3];
      bVar10 = plVar5 == (longlong *)0x0;
      if (bVar10) {
        pplVar7[3] = (longlong *)0xffffffffffffffff;
        plVar5 = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar10) {
        SetEvent(plVar5);
      }
      LOCK();
      UNLOCK();
      pplVar2 = pplRam0000000180878b80;
      if (lStack_28 == 0) {
        lVar6 = CreateEventA(0,0,0,0);
        LOCK();
        bVar10 = lStack_28 == 0;
        lVar8 = lVar6;
        if (!bVar10) {
          lVar8 = lStack_28;
        }
        lStack_28 = lVar8;
        UNLOCK();
        if (bVar10) {
          WaitForSingleObject(lVar6,0xffffffff);
        }
        CloseHandle(lVar6);
        pplVar2 = pplRam0000000180878b80;
      }
    }
    pplRam0000000180878b80 = pplVar2;
    if (*param_1 < 0xfffffffffffffffd) {
      uVar4 = 0x10;
    }
    else {
      *param_1 = 0;
      uVar4 = uVar9;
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
      if (&plStack_38 == pplVar7) {
        return uVar4;
      }
      FUN_1807445c0(&uStack_20);
      LOCK();
      UNLOCK();
    }
    LOCK();
    lVar8 = *(longlong *)(lStack_30 + 0x10);
    bVar10 = lVar8 == 0;
    if (bVar10) {
      *(longlong *)(lStack_30 + 0x10) = -1;
      lVar8 = 0;
    }
    UNLOCK();
    if (!bVar10) {
      SetEvent(lVar8);
    }
  }
  return uVar4;
}

