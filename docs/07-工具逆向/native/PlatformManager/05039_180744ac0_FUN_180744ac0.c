
void FUN_180744ac0(void)

{
  longlong *plVar1;
  longlong lVar2;
  longlong **pplVar3;
  longlong lVar4;
  bool bVar5;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  if (iRam0000000180878b40 == 0) {
    return;
  }
  if (lRam0000000180878b48 != 0) {
    FUN_180741c90();
    lRam0000000180878b48 = 0;
  }
  if (lRam0000000180878b50 != 0) {
    FUN_180741c90();
    lRam0000000180878b50 = 0;
  }
  lVar2 = (longlong)pplRam0000000180878b78;
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  plStack_28 = (longlong *)0x180878b78;
  LOCK();
  UNLOCK();
  lVar4 = lRam00000001808559a0;
  pplVar3 = &plStack_28;
  if (pplRam0000000180878b78 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)pplRam0000000180878b78 + 8);
    pplRam0000000180878b78 = &plStack_28;
    *plVar1 = (longlong)&plStack_28;
    LOCK();
    lVar4 = *(longlong *)(lVar2 + 0x18);
    bVar5 = lVar4 == 0;
    if (bVar5) {
      *(longlong *)(lVar2 + 0x18) = -1;
      lVar4 = 0;
    }
    UNLOCK();
    if (!bVar5) {
      SetEvent(lVar4);
    }
    LOCK();
    UNLOCK();
    lVar4 = lRam00000001808559a0;
    pplVar3 = pplRam0000000180878b78;
    if (lStack_18 == 0) {
      lVar2 = CreateEventA(0,0,0,0);
      LOCK();
      bVar5 = lStack_18 == 0;
      lVar4 = lVar2;
      if (!bVar5) {
        lVar4 = lStack_18;
      }
      lStack_18 = lVar4;
      UNLOCK();
      if (bVar5) {
        WaitForSingleObject(lVar2,0xffffffff);
      }
      CloseHandle(lVar2);
      lVar4 = lRam00000001808559a0;
      pplVar3 = pplRam0000000180878b78;
    }
  }
  while (pplRam0000000180878b78 = pplVar3, lVar4 != 1) {
    lVar4 = *(longlong *)(lVar4 + 0x20);
    free();
    pplVar3 = pplRam0000000180878b78;
  }
  LOCK();
  UNLOCK();
  if (lStack_20 == 0) {
    LOCK();
    pplVar3 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar3) {
      *plStack_28 = 0;
      pplVar3 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar3) {
      iRam0000000180878b40 = 0;
      return;
    }
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar4 = *(longlong *)(lStack_20 + 0x10);
  bVar5 = lVar4 == 0;
  if (bVar5) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar4 = 0;
  }
  UNLOCK();
  if (!bVar5) {
    SetEvent(lVar4);
  }
  iRam0000000180878b40 = 0;
  return;
}

