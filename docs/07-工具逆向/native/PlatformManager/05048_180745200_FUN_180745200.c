
void FUN_180745200(longlong *param_1)

{
  longlong *plVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong **pplVar8;
  longlong lVar9;
  bool bVar10;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  lVar6 = (longlong)pplRam0000000180878b78;
  lVar9 = *param_1;
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  plStack_28 = (longlong *)0x180878b78;
  LOCK();
  UNLOCK();
  pplVar8 = &plStack_28;
  if (pplRam0000000180878b78 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)pplRam0000000180878b78 + 8);
    pplRam0000000180878b78 = &plStack_28;
    *plVar1 = (longlong)&plStack_28;
    LOCK();
    lVar7 = *(longlong *)(lVar6 + 0x18);
    bVar10 = lVar7 == 0;
    if (bVar10) {
      *(longlong *)(lVar6 + 0x18) = -1;
      lVar7 = 0;
    }
    UNLOCK();
    if (!bVar10) {
      SetEvent(lVar7);
    }
    LOCK();
    UNLOCK();
    pplVar8 = pplRam0000000180878b78;
    if (lStack_18 == 0) {
      lVar7 = CreateEventA(0,0,0,0);
      LOCK();
      bVar10 = lStack_18 == 0;
      lVar6 = lVar7;
      if (!bVar10) {
        lVar6 = lStack_18;
      }
      lStack_18 = lVar6;
      UNLOCK();
      if (bVar10) {
        WaitForSingleObject(lVar7,0xffffffff);
      }
      CloseHandle(lVar7);
      pplVar8 = pplRam0000000180878b78;
    }
  }
  pplRam0000000180878b78 = pplVar8;
  uVar2 = *(undefined4 *)(lVar9 + 0x10);
  uVar3 = *(undefined4 *)(lVar9 + 0x14);
  uVar4 = *(undefined4 *)(lVar9 + 0x18);
  uVar5 = *(undefined4 *)(lVar9 + 0x1c);
  func_0x000180746610(lVar9,0,0x1b0);
  *(undefined8 *)(lVar9 + 0x20) = 1;
  *(undefined4 *)(lVar9 + 0x10) = uVar2;
  *(undefined4 *)(lVar9 + 0x14) = uVar3;
  *(undefined4 *)(lVar9 + 0x18) = uVar4;
  *(undefined4 *)(lVar9 + 0x1c) = uVar5;
  *(int *)(lVar9 + 0x18) = *(int *)(lVar9 + 0x18) + 1;
  *(undefined4 *)(lVar9 + 0x28) = 7;
  lVar6 = lVar9;
  if (lRam00000001808559a8 != 1) {
    *(longlong *)(lRam00000001808559a8 + 0x20) = lVar9;
    lVar6 = lRam00000001808559a0;
  }
  lRam00000001808559a0 = lVar6;
  LOCK();
  UNLOCK();
  lRam00000001808559a8 = lVar9;
  if (lStack_20 == 0) {
    LOCK();
    pplVar8 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar8) {
      *plStack_28 = 0;
      pplVar8 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar8) {
      return;
    }
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar9 = *(longlong *)(lStack_20 + 0x10);
  bVar10 = lVar9 == 0;
  if (bVar10) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar9 = 0;
  }
  UNLOCK();
  if (!bVar10) {
    SetEvent(lVar9);
  }
  return;
}

