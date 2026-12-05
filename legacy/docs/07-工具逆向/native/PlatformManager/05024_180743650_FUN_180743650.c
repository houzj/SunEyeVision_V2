
undefined8 FUN_180743650(void)

{
  longlong lVar1;
  undefined4 *puVar2;
  undefined4 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong **pplVar6;
  longlong lVar7;
  bool bVar8;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  puVar2 = puRam0000000180878b48;
  if (iRam0000000180878b40 == 0) {
    return 1;
  }
  if (puRam0000000180878b48 == (undefined4 *)0x0) {
    return 1;
  }
  uVar3 = GetLastError();
  lVar4 = TlsGetValue(*puVar2);
  SetLastError(uVar3);
  if (lVar4 == 0) {
    return 1;
  }
  uStack_48 = *(undefined4 *)(lVar4 + 0x10);
  uStack_44 = *(undefined4 *)(lVar4 + 0x14);
  uStack_40 = *(undefined4 *)(lVar4 + 0x18);
  uStack_3c = *(undefined4 *)(lVar4 + 0x1c);
  FUN_180743900(&uStack_48);
  plStack_28 = (longlong *)(lVar4 + 0x38);
  uStack_10 = 0;
  lStack_18 = 0;
  lStack_20 = 0;
  LOCK();
  lVar7 = *plStack_28;
  *plStack_28 = (longlong)&plStack_28;
  UNLOCK();
  if (lVar7 != 0) {
    *(longlong ***)(lVar7 + 8) = &plStack_28;
    LOCK();
    lVar5 = *(longlong *)(lVar7 + 0x18);
    bVar8 = lVar5 == 0;
    if (bVar8) {
      *(longlong *)(lVar7 + 0x18) = -1;
      lVar5 = 0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(lVar5);
    }
    LOCK();
    UNLOCK();
    if (lStack_18 == 0) {
      lVar5 = CreateEventA(0,0,0,0);
      LOCK();
      bVar8 = lStack_18 == 0;
      lVar7 = lVar5;
      if (!bVar8) {
        lVar7 = lStack_18;
      }
      lStack_18 = lVar7;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(lVar5,0xffffffff);
      }
      CloseHandle(lVar5);
    }
  }
  *(undefined4 *)(lVar4 + 0x28) = 6;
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
    if (&plStack_28 == pplVar6) goto code_r0x000180743796;
    FUN_1807445c0(&uStack_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar7 = *(longlong *)(lStack_20 + 0x10);
  bVar8 = lVar7 == 0;
  if (bVar8) {
    *(longlong *)(lStack_20 + 0x10) = -1;
    lVar7 = 0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(lVar7);
  }
code_r0x000180743796:
  lVar7 = *(longlong *)(lVar4 + 0x178);
  while (lVar7 != 0) {
    lVar7 = **(longlong **)(lVar4 + 0x178);
    lVar5 = *(longlong *)(lVar7 + 0x28);
    lVar1 = *(longlong *)(lVar7 + 0x10);
    *(longlong *)(lVar7 + 0x10) = lVar4;
    if (*(longlong *)(lVar5 + 0x18) != 0) {
      *(undefined8 *)(*(longlong *)(lVar5 + 0x18) + 0x10) = *(undefined8 *)(lVar5 + 0x10);
    }
    if (*(longlong *)(lVar5 + 0x10) != 0) {
      *(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 0x18) = *(undefined8 *)(lVar5 + 0x18);
    }
    if (*(longlong *)(lVar1 + 0x178) == lVar5) {
      *(undefined8 *)(lVar1 + 0x178) = *(undefined8 *)(lVar5 + 0x18);
    }
    LOCK();
    *(undefined4 *)(*(longlong *)(lVar7 + 0x28) + 8) = 0xffffffff;
    UNLOCK();
    SetEvent(*(undefined8 *)(lVar7 + 0x20));
    lVar7 = *(longlong *)(lVar4 + 0x178);
  }
  if (*(int *)(lVar4 + 0x184) == 1) {
    uStack_38 = *(undefined4 *)(lVar4 + 0x10);
    uStack_34 = *(undefined4 *)(lVar4 + 0x14);
    uStack_30 = *(undefined4 *)(lVar4 + 0x18);
    uStack_2c = *(undefined4 *)(lVar4 + 0x1c);
    FUN_180744fe0(&uStack_38);
    TlsSetValue(*puRam0000000180878b48,0);
  }
  return 1;
}

