
void FUN_1807432b0(void)

{
  longlong lVar1;
  code *pcVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong **pplVar5;
  longlong lVar6;
  bool bVar7;
  undefined1 auStack_38 [16];
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  plVar3 = (longlong *)FUN_180742fb0(auStack_38);
  lVar6 = *plVar3;
  if ((lVar6 == 0) || (*(int *)(lVar6 + 0x28) != 3)) {
    return;
  }
  plStack_28 = (longlong *)(lVar6 + 0x38);
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  LOCK();
  lVar1 = *plStack_28;
  *plStack_28 = (longlong)&plStack_28;
  UNLOCK();
  if (lVar1 != 0) {
    *(longlong ***)(lVar1 + 8) = &plStack_28;
    LOCK();
    lVar4 = *(longlong *)(lVar1 + 0x18);
    bVar7 = lVar4 == 0;
    if (bVar7) {
      *(longlong *)(lVar1 + 0x18) = -1;
      lVar4 = 0;
    }
    UNLOCK();
    if (!bVar7) {
      SetEvent(lVar4);
    }
    LOCK();
    UNLOCK();
    if (lStack_18 == 0) {
      lVar4 = CreateEventA(0,0,0,0);
      LOCK();
      bVar7 = lStack_18 == 0;
      lVar1 = lVar4;
      if (!bVar7) {
        lVar1 = lStack_18;
      }
      lStack_18 = lVar1;
      UNLOCK();
      if (bVar7) {
        WaitForSingleObject(lVar4,0xffffffff);
      }
      CloseHandle(lVar4);
    }
  }
  if (*(int *)(lVar6 + 0x18c) == 1) {
    LOCK();
    UNLOCK();
    if (lStack_20 == 0) {
      LOCK();
      pplVar5 = (longlong **)*plStack_28;
      if (&plStack_28 == pplVar5) {
        *plStack_28 = 0;
        pplVar5 = &plStack_28;
      }
      UNLOCK();
      if (&plStack_28 == pplVar5) {
        return;
      }
      FUN_1807445c0(&uStack_10);
      LOCK();
      UNLOCK();
    }
    LOCK();
    lVar6 = *(longlong *)(lStack_20 + 0x10);
    bVar7 = lVar6 == 0;
    if (bVar7) {
      *(longlong *)(lStack_20 + 0x10) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (bVar7) {
      return;
    }
    SetEvent(lVar6);
    return;
  }
  ResetEvent(*(undefined8 *)(lVar6 + 0x40));
  *(undefined4 *)(lVar6 + 0x28) = 4;
  *(undefined4 *)(lVar6 + 0x18c) = 1;
  LOCK();
  UNLOCK();
  if (lStack_20 == 0) {
    LOCK();
    pplVar5 = (longlong **)*plStack_28;
    if (&plStack_28 == pplVar5) {
      *plStack_28 = 0;
      pplVar5 = &plStack_28;
    }
    UNLOCK();
    if (&plStack_28 == pplVar5) goto code_r0x000180743444;
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar6 = *(longlong *)(lStack_20 + 0x10);
  bVar7 = lVar6 == 0;
  if (bVar7) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar6 = 0;
  }
  UNLOCK();
  if (!bVar7) {
    SetEvent(lVar6);
  }
code_r0x000180743444:
  FUN_180745360(2);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

