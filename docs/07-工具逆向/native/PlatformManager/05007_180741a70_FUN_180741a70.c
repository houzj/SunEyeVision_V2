
int FUN_180741a70(undefined8 *param_1,undefined8 *param_2)

{
  longlong **pplVar1;
  int iVar2;
  undefined8 *puVar3;
  int *piVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong **pplVar7;
  longlong lVar8;
  int iVar9;
  undefined8 *puVar10;
  bool bVar11;
  longlong *plStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  puVar10 = (undefined8 *)0x0;
  iVar9 = 0;
  if (param_1 == (undefined8 *)0x0) {
    return 0x16;
  }
  if (((param_2 != (undefined8 *)0x0) && ((int *)*param_2 != (int *)0x0)) && (*(int *)*param_2 == 1)
     ) {
    iVar9 = 0x28;
    puVar3 = puVar10;
    goto DAT_180741c7c;
  }
  puVar3 = (undefined8 *)calloc(1);
  if (puVar3 == (undefined8 *)0x0) {
    iVar9 = 0xc;
    goto DAT_180741c7c;
  }
  *puVar3 = 0;
  *(undefined4 *)(puVar3 + 1) = 0;
  iVar2 = FUN_180745600(puVar3 + 3,0,1);
  if (iVar2 == 0) {
    iVar2 = FUN_180745600(puVar3 + 2,0,0);
    if (iVar2 != 0) {
      piVar4 = (int *)_errno();
      iVar9 = *piVar4;
code_r0x000180741b38:
      FUN_180745540(puVar3 + 3);
      goto code_r0x000180741b41;
    }
    iVar2 = FUN_1807420f0(puVar3 + 4,0);
    if (iVar2 != 0) {
      FUN_180745540(puVar3 + 2);
      iVar9 = iVar2;
      goto code_r0x000180741b38;
    }
  }
  else {
    piVar4 = (int *)_errno();
    iVar9 = *piVar4;
code_r0x000180741b41:
    free(puVar3);
    puVar3 = puVar10;
    if (iVar9 != 0) goto DAT_180741c7c;
  }
  pplVar7 = pplRam0000000180878b88;
  uStack_20 = 0;
  lStack_28 = 0;
  lStack_30 = 0;
  plStack_38 = (longlong *)0x180878b88;
  LOCK();
  UNLOCK();
  pplVar1 = &plStack_38;
  if (pplRam0000000180878b88 != (longlong **)0x0) {
    pplVar1 = pplRam0000000180878b88 + 1;
    pplRam0000000180878b88 = &plStack_38;
    *pplVar1 = (longlong *)&plStack_38;
    LOCK();
    plVar5 = pplVar7[3];
    bVar11 = plVar5 == (longlong *)0x0;
    if (bVar11) {
      pplVar7[3] = (longlong *)0xffffffffffffffff;
      plVar5 = (longlong *)0x0;
    }
    UNLOCK();
    if (!bVar11) {
      SetEvent(plVar5);
    }
    LOCK();
    UNLOCK();
    pplVar1 = pplRam0000000180878b88;
    if (lStack_28 == 0) {
      lVar6 = CreateEventA(0,0,0,0);
      LOCK();
      bVar11 = lStack_28 == 0;
      lVar8 = lVar6;
      if (!bVar11) {
        lVar8 = lStack_28;
      }
      lStack_28 = lVar8;
      UNLOCK();
      if (bVar11) {
        WaitForSingleObject(lVar6,0xffffffff);
      }
      CloseHandle(lVar6);
      pplVar1 = pplRam0000000180878b88;
    }
  }
  pplRam0000000180878b88 = pplVar1;
  puVar3[5] = 0;
  puVar3[6] = puRam0000000180878b60;
  if (puRam0000000180878b60 != (undefined8 *)0x0) {
    puRam0000000180878b60[5] = puVar3;
  }
  if (puRam0000000180878b58 == (undefined8 *)0x0) {
    puRam0000000180878b58 = puVar3;
  }
  LOCK();
  UNLOCK();
  puRam0000000180878b60 = puVar3;
  if (lStack_30 == 0) {
    LOCK();
    pplVar7 = (longlong **)*plStack_38;
    if (&plStack_38 == pplVar7) {
      *plStack_38 = 0;
      pplVar7 = &plStack_38;
    }
    UNLOCK();
    if (&plStack_38 == pplVar7) goto DAT_180741c7c;
    FUN_1807445c0(&uStack_20);
    LOCK();
    UNLOCK();
  }
  LOCK();
  lVar8 = *(longlong *)(lStack_30 + 0x10);
  bVar11 = lVar8 == 0;
  if (bVar11) {
    *(longlong *)(lStack_30 + 0x10) = -1;
    lVar8 = 0;
  }
  UNLOCK();
  if (!bVar11) {
    SetEvent(lVar8);
  }
DAT_180741c7c:
  *param_1 = puVar3;
  return iVar9;
}

