
undefined8 FUN_180741c90(undefined4 *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong **pplVar3;
  longlong lVar4;
  bool bVar5;
  longlong *plStack_58;
  longlong lStack_50;
  longlong lStack_48;
  undefined8 uStack_40;
  longlong *plStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  if (param_1 == (undefined4 *)0x0) {
    return 0;
  }
  if ((*(longlong *)(param_1 + 6) != 0) && (*(longlong *)(param_1 + 2) != 0)) {
    FUN_180744620(param_1 + 4,&plStack_58);
    plVar1 = *(longlong **)(param_1 + 6);
    while (plVar1 != (longlong *)0x0) {
      uStack_20 = 0;
      plStack_38 = (longlong *)(*plVar1 + 0x30);
      lStack_28 = 0;
      lStack_30 = 0;
      LOCK();
      lVar4 = *plStack_38;
      *plStack_38 = (longlong)&plStack_38;
      UNLOCK();
      if (lVar4 != 0) {
        *(longlong ***)(lVar4 + 8) = &plStack_38;
        LOCK();
        lVar2 = *(longlong *)(lVar4 + 0x18);
        bVar5 = lVar2 == 0;
        if (bVar5) {
          *(longlong *)(lVar4 + 0x18) = -1;
          lVar2 = 0;
        }
        UNLOCK();
        if (!bVar5) {
          SetEvent(lVar2);
        }
        LOCK();
        UNLOCK();
        if (lStack_28 == 0) {
          lVar2 = CreateEventA(0,0,0,0);
          LOCK();
          bVar5 = lStack_28 == 0;
          lVar4 = lVar2;
          if (!bVar5) {
            lVar4 = lStack_28;
          }
          lStack_28 = lVar4;
          UNLOCK();
          if (bVar5) {
            WaitForSingleObject(lVar2,0xffffffff);
          }
          CloseHandle(lVar2);
        }
      }
      func_0x0001807454d0(plVar1);
      LOCK();
      UNLOCK();
      if (lStack_30 == 0) {
        LOCK();
        pplVar3 = (longlong **)*plStack_38;
        if (&plStack_38 == pplVar3) {
          *plStack_38 = 0;
          pplVar3 = &plStack_38;
        }
        UNLOCK();
        if (&plStack_38 != pplVar3) {
          FUN_1807445c0(&uStack_20);
          LOCK();
          UNLOCK();
          goto code_r0x000180741dad;
        }
      }
      else {
code_r0x000180741dad:
        LOCK();
        lVar4 = *(longlong *)(lStack_30 + 0x10);
        bVar5 = lVar4 == 0;
        if (bVar5) {
          *(longlong *)(lStack_30 + 0x10) = -1;
          lVar4 = 0;
        }
        UNLOCK();
        if (!bVar5) {
          SetEvent(lVar4);
        }
      }
      LOCK();
      UNLOCK();
      if (lStack_50 == 0) {
        LOCK();
        pplVar3 = (longlong **)*plStack_58;
        if (&plStack_58 == pplVar3) {
          *plStack_58 = 0;
          pplVar3 = &plStack_58;
        }
        UNLOCK();
        if (&plStack_58 != pplVar3) {
          FUN_1807445c0(&uStack_40);
          LOCK();
          UNLOCK();
          goto code_r0x000180741df6;
        }
      }
      else {
code_r0x000180741df6:
        LOCK();
        lVar4 = *(longlong *)(lStack_50 + 0x10);
        bVar5 = lVar4 == 0;
        if (bVar5) {
          *(longlong *)(lStack_50 + 0x10) = -1;
          lVar4 = 0;
        }
        UNLOCK();
        if (!bVar5) {
          SetEvent(lVar4);
        }
      }
      plVar1 = *(longlong **)(param_1 + 6);
    }
  }
  TlsFree(*param_1);
  if (*(longlong *)(param_1 + 2) != 0) {
    plStack_58 = (longlong *)(param_1 + 4);
    uStack_40 = 0;
    lStack_48 = 0;
    lStack_50 = 0;
    LOCK();
    lVar4 = *plStack_58;
    *plStack_58 = (longlong)&plStack_58;
    UNLOCK();
    if (lVar4 != 0) {
      *(longlong ***)(lVar4 + 8) = &plStack_58;
      LOCK();
      lVar2 = *(longlong *)(lVar4 + 0x18);
      bVar5 = lVar2 == 0;
      if (bVar5) {
        *(longlong *)(lVar4 + 0x18) = -1;
        lVar2 = 0;
      }
      UNLOCK();
      if (!bVar5) {
        SetEvent(lVar2);
      }
      LOCK();
      UNLOCK();
      if (lStack_48 == 0) {
        lVar2 = CreateEventA(0,0,0,0);
        LOCK();
        bVar5 = lStack_48 == 0;
        lVar4 = lVar2;
        if (!bVar5) {
          lVar4 = lStack_48;
        }
        lStack_48 = lVar4;
        UNLOCK();
        if (bVar5) {
          WaitForSingleObject(lVar2,0xffffffff);
        }
        CloseHandle(lVar2);
      }
    }
    LOCK();
    UNLOCK();
    if (lStack_50 == 0) {
      LOCK();
      pplVar3 = (longlong **)*plStack_58;
      if (&plStack_58 == pplVar3) {
        *plStack_58 = 0;
        pplVar3 = &plStack_58;
      }
      UNLOCK();
      if (&plStack_58 == pplVar3) goto code_r0x000180741ef4;
      FUN_1807445c0(&uStack_40);
      LOCK();
      UNLOCK();
    }
    LOCK();
    lVar4 = *(longlong *)(lStack_50 + 0x10);
    bVar5 = lVar4 == 0;
    if (bVar5) {
      *(longlong *)(lStack_50 + 0x10) = -1;
      lVar4 = 0;
    }
    UNLOCK();
    if (!bVar5) {
      SetEvent(lVar4);
    }
  }
code_r0x000180741ef4:
  free(param_1);
  return 0;
}

