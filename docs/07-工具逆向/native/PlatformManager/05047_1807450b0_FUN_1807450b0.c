
undefined8 * FUN_1807450b0(undefined8 *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong lVar6;
  longlong **pplVar7;
  longlong lVar8;
  bool bVar9;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  *param_1 = 0;
  *(undefined4 *)(param_1 + 1) = 0;
  lVar8 = (longlong)pplRam0000000180878b78;
  plStack_28 = (longlong *)0x180878b78;
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  LOCK();
  UNLOCK();
  pplVar7 = &plStack_28;
  if (pplRam0000000180878b78 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)pplRam0000000180878b78 + 8);
    pplRam0000000180878b78 = &plStack_28;
    *plVar1 = (longlong)&plStack_28;
    LOCK();
    lVar6 = *(longlong *)(lVar8 + 0x18);
    bVar9 = lVar6 == 0;
    if (bVar9) {
      *(longlong *)(lVar8 + 0x18) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (!bVar9) {
      SetEvent(lVar6);
    }
    LOCK();
    UNLOCK();
    pplVar7 = pplRam0000000180878b78;
    if (lStack_18 == 0) {
      lVar6 = CreateEventA(0,0,0,0);
      LOCK();
      bVar9 = lStack_18 == 0;
      lVar8 = lVar6;
      if (!bVar9) {
        lVar8 = lStack_18;
      }
      lStack_18 = lVar8;
      UNLOCK();
      if (bVar9) {
        WaitForSingleObject(lVar6,0xffffffff);
      }
      CloseHandle(lVar6);
      pplVar7 = pplRam0000000180878b78;
    }
  }
  pplRam0000000180878b78 = pplVar7;
  lVar8 = lRam00000001808559a0;
  if (lRam00000001808559a0 != 1) {
    if (*(longlong *)(lRam00000001808559a0 + 0x20) == 1) {
      uRam00000001808559a8 = 1;
    }
    puVar2 = (undefined8 *)(lRam00000001808559a0 + 0x20);
    lRam00000001808559a0 = *(longlong *)(lRam00000001808559a0 + 0x20);
    *puVar2 = 0;
    uVar3 = *(undefined4 *)(lVar8 + 0x14);
    uVar4 = *(undefined4 *)(lVar8 + 0x18);
    uVar5 = *(undefined4 *)(lVar8 + 0x1c);
    *(undefined4 *)param_1 = *(undefined4 *)(lVar8 + 0x10);
    *(undefined4 *)((longlong)param_1 + 4) = uVar3;
    *(undefined4 *)(param_1 + 1) = uVar4;
    *(undefined4 *)((longlong)param_1 + 0xc) = uVar5;
  }
  LOCK();
  UNLOCK();
  if (lStack_20 == 0) {
    LOCK();
    pplVar7 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar7) {
      *plStack_28 = 0;
      pplVar7 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar7) {
      return param_1;
    }
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar8 = *(longlong *)(lStack_20 + 0x10);
  bVar9 = lVar8 == 0;
  if (bVar9) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar8 = 0;
  }
  UNLOCK();
  if (!bVar9) {
    SetEvent(lVar8);
  }
  return param_1;
}

