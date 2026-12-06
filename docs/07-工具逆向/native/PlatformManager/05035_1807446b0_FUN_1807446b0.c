
undefined8 * FUN_1807446b0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong **pplVar6;
  undefined8 *puVar7;
  bool bVar8;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  lVar4 = (longlong)pplRam0000000180878b80;
  plStack_28 = (longlong *)0x180878b80;
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  LOCK();
  UNLOCK();
  pplVar6 = &plStack_28;
  if (pplRam0000000180878b80 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)pplRam0000000180878b80 + 8);
    pplRam0000000180878b80 = &plStack_28;
    *plVar1 = (longlong)&plStack_28;
    LOCK();
    lVar2 = *(longlong *)(lVar4 + 0x18);
    bVar8 = lVar2 == 0;
    if (bVar8) {
      *(longlong *)(lVar4 + 0x18) = -1;
      lVar2 = 0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(lVar2);
    }
    LOCK();
    UNLOCK();
    pplVar6 = pplRam0000000180878b80;
    if (lStack_18 == 0) {
      lVar2 = CreateEventA(0,0,0,0);
      LOCK();
      bVar8 = lStack_18 == 0;
      lVar4 = lVar2;
      if (!bVar8) {
        lVar4 = lStack_18;
      }
      lStack_18 = lVar4;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(lVar2,0xffffffff);
      }
      CloseHandle(lVar2);
      pplVar6 = pplRam0000000180878b80;
    }
  }
  pplRam0000000180878b80 = pplVar6;
  lVar4 = *param_1;
  if (lVar4 == -1) {
    puVar3 = (undefined8 *)calloc(1,0x30);
    if (puVar3 == (undefined8 *)0x0) {
      puVar7 = (undefined8 *)0xc;
      *param_1 = 0;
    }
    else {
      *puVar3 = 0;
      puVar3[5] = 0;
      *(undefined4 *)(puVar3 + 1) = 0;
      puVar3[2] = 0;
      lVar4 = CreateEventA(0,0,0,0);
      puVar3[4] = lVar4;
      puVar7 = (undefined8 *)0x0;
      if (lVar4 == 0) {
        puVar7 = (undefined8 *)0x1c;
        free(puVar3);
        puVar3 = (undefined8 *)0x0;
      }
      *param_1 = (longlong)puVar3;
    }
  }
  else if (lVar4 == -2) {
    uVar5 = FUN_1807420f0(param_1,0x1808559d0);
    puVar7 = (undefined8 *)(uVar5 & 0xffffffff);
  }
  else if (lVar4 == -3) {
    uVar5 = FUN_1807420f0(param_1,0x1808559d8);
    puVar7 = (undefined8 *)(uVar5 & 0xffffffff);
  }
  else {
    puVar7 = (undefined8 *)0x0;
    if (lVar4 == 0) {
      puVar7 = (undefined8 *)0x16;
    }
  }
  LOCK();
  UNLOCK();
  if (lStack_20 == 0) {
    LOCK();
    pplVar6 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar6) {
      *plStack_28 = 0;
      pplVar6 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar6) {
      return puVar7;
    }
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar4 = *(longlong *)(lStack_20 + 0x10);
  bVar8 = lVar4 == 0;
  if (bVar8) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar4 = 0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(lVar4);
  }
  return puVar7;
}

