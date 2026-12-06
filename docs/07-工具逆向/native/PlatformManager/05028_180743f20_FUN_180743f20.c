
undefined8 FUN_180743f20(undefined8 param_1,undefined4 param_2)

{
  longlong lVar1;
  code *pcVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong **pplVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined4 uVar9;
  bool bVar10;
  undefined8 uStack_48;
  longlong lStack_40;
  undefined1 auStack_38 [16];
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  uVar9 = 1;
  uStack_48 = param_1;
  plVar4 = (longlong *)FUN_180742fb0(auStack_38);
  lVar7 = *plVar4;
  if (lVar7 == 0) {
    lStack_40 = 0;
  }
  else if ((*(int *)(lVar7 + 0x18c) == 0) &&
          (lStack_40 = *(longlong *)(lVar7 + 0x40), lStack_40 != 0)) {
    uVar9 = 2;
  }
  iVar3 = WaitForMultipleObjects(uVar9,&uStack_48,0,param_2);
  if (iVar3 == 0) {
    return 0;
  }
  if (iVar3 != 1) {
    if (iVar3 == 0x102) {
      return 0x8a;
    }
    return 0x16;
  }
  ResetEvent(lStack_40);
  if (lVar7 == 0) {
    return 0x16;
  }
  plStack_28 = (longlong *)(lVar7 + 0x38);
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
    lVar5 = *(longlong *)(lVar1 + 0x18);
    bVar10 = lVar5 == 0;
    if (bVar10) {
      *(longlong *)(lVar1 + 0x18) = -1;
      lVar5 = 0;
    }
    UNLOCK();
    if (!bVar10) {
      SetEvent(lVar5);
    }
    LOCK();
    UNLOCK();
    if (lStack_18 == 0) {
      lVar5 = CreateEventA(0,0,0,0);
      LOCK();
      bVar10 = lStack_18 == 0;
      lVar1 = lVar5;
      if (!bVar10) {
        lVar1 = lStack_18;
      }
      lStack_18 = lVar1;
      UNLOCK();
      if (bVar10) {
        WaitForSingleObject(lVar5,0xffffffff);
      }
      CloseHandle(lVar5);
    }
  }
  if (3 < *(int *)(lVar7 + 0x28)) {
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
        return 0x16;
      }
      FUN_1807445c0(&uStack_10);
      LOCK();
      UNLOCK();
    }
    LOCK();
    lVar7 = *(longlong *)(lStack_20 + 0x10);
    bVar10 = lVar7 == 0;
    if (bVar10) {
      *(longlong *)(lStack_20 + 0x10) = -1;
      lVar7 = 0;
    }
    UNLOCK();
    if (bVar10) {
      return 0x16;
    }
    SetEvent(lVar7);
    return 0x16;
  }
  *(undefined4 *)(lVar7 + 0x28) = 4;
  *(undefined4 *)(lVar7 + 0x18c) = 1;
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
    if (&plStack_28 == pplVar6) goto code_r0x00018074410d;
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar7 = *(longlong *)(lStack_20 + 0x10);
  bVar10 = lVar7 == 0;
  if (bVar10) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar7 = 0;
  }
  UNLOCK();
  if (!bVar10) {
    SetEvent(lVar7);
  }
code_r0x00018074410d:
  FUN_180745360(2);
  pcVar2 = (code *)swi(3);
  uVar8 = (*pcVar2)();
  return uVar8;
}

