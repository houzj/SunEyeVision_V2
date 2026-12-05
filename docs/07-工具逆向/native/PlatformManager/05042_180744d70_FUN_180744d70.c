
undefined4 FUN_180744d70(longlong *param_1)

{
  longlong *plVar1;
  undefined4 uVar2;
  longlong lVar3;
  longlong **pplVar4;
  longlong lVar5;
  bool bVar6;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  lVar5 = (longlong)pplRam0000000180878b98;
  uVar2 = 0;
  plStack_28 = (longlong *)0x180878b98;
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  LOCK();
  UNLOCK();
  pplVar4 = &plStack_28;
  if (pplRam0000000180878b98 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)pplRam0000000180878b98 + 8);
    pplRam0000000180878b98 = &plStack_28;
    *plVar1 = (longlong)&plStack_28;
    LOCK();
    lVar3 = *(longlong *)(lVar5 + 0x18);
    bVar6 = lVar3 == 0;
    if (bVar6) {
      *(longlong *)(lVar5 + 0x18) = -1;
      lVar3 = 0;
    }
    UNLOCK();
    if (!bVar6) {
      SetEvent(lVar3);
    }
    LOCK();
    UNLOCK();
    pplVar4 = pplRam0000000180878b98;
    if (lStack_18 == 0) {
      lVar3 = CreateEventA(0,0,0,0);
      LOCK();
      bVar6 = lStack_18 == 0;
      lVar5 = lVar3;
      if (!bVar6) {
        lVar5 = lStack_18;
      }
      lStack_18 = lVar5;
      UNLOCK();
      if (bVar6) {
        WaitForSingleObject(lVar3,0xffffffff);
      }
      CloseHandle(lVar3);
      pplVar4 = pplRam0000000180878b98;
    }
  }
  pplRam0000000180878b98 = pplVar4;
  if (*param_1 == -1) {
    uVar2 = FUN_180742b50(param_1,0);
  }
  else if (*param_1 == 0) {
    uVar2 = 0x16;
  }
  LOCK();
  UNLOCK();
  if (lStack_20 == 0) {
    LOCK();
    pplVar4 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar4) {
      *plStack_28 = 0;
      pplVar4 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar4) {
      return uVar2;
    }
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar5 = *(longlong *)(lStack_20 + 0x10);
  bVar6 = lVar5 == 0;
  if (bVar6) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar5 = 0;
  }
  UNLOCK();
  if (!bVar6) {
    SetEvent(lVar5);
  }
  return uVar2;
}

