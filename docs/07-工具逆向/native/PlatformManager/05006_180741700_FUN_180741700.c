
int FUN_180741700(longlong *param_1)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  longlong **pplVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  int *piVar9;
  longlong lVar10;
  longlong **pplVar11;
  longlong *plVar12;
  bool bVar13;
  longlong *plStack_68;
  longlong lStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  longlong *plStack_48;
  longlong lStack_40;
  longlong lStack_38;
  undefined8 uStack_30;
  
  pplVar4 = pplRam0000000180878b90;
  pplVar11 = pplRam0000000180878b88;
  iVar5 = 0;
  iVar7 = 0;
  iVar6 = 0;
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if (*param_1 == -1) {
    uStack_30 = 0;
    lStack_38 = 0;
    lStack_40 = 0;
    plStack_48 = (longlong *)0x180878b90;
    LOCK();
    UNLOCK();
    pplVar11 = &plStack_48;
    if (pplRam0000000180878b90 != (longlong **)0x0) {
      pplVar11 = pplRam0000000180878b90 + 1;
      pplRam0000000180878b90 = &plStack_48;
      *pplVar11 = (longlong *)&plStack_48;
      LOCK();
      plVar12 = pplVar4[3];
      bVar13 = plVar12 == (longlong *)0x0;
      if (bVar13) {
        pplVar4[3] = (longlong *)0xffffffffffffffff;
        plVar12 = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar13) {
        SetEvent(plVar12);
      }
      LOCK();
      UNLOCK();
      pplVar11 = pplRam0000000180878b90;
      if (lStack_38 == 0) {
        lVar8 = CreateEventA(0,0,0,0);
        LOCK();
        bVar13 = lStack_38 == 0;
        lVar10 = lVar8;
        if (!bVar13) {
          lVar10 = lStack_38;
        }
        lStack_38 = lVar10;
        UNLOCK();
        if (bVar13) {
          WaitForSingleObject(lVar8,0xffffffff);
        }
        CloseHandle(lVar8);
        pplVar11 = pplRam0000000180878b90;
      }
    }
    pplRam0000000180878b90 = pplVar11;
    if (*param_1 == -1) {
      *param_1 = 0;
    }
    else {
      iVar5 = 0x10;
    }
    LOCK();
    UNLOCK();
    lVar10 = lStack_40;
    iVar2 = iVar7;
    iVar3 = 0;
    if (lStack_40 == 0) {
      LOCK();
      pplVar11 = (longlong **)*plStack_48;
      if (&plStack_48 == pplVar11) {
        *plStack_48 = 0;
        pplVar11 = &plStack_48;
      }
      UNLOCK();
      if (&plStack_48 == pplVar11) goto code_r0x000180741a50;
      FUN_1807445c0(&uStack_30);
      LOCK();
      UNLOCK();
      lVar10 = lStack_40;
      iVar2 = 0;
      iVar3 = 0;
    }
  }
  else {
    uStack_50 = 0;
    lStack_58 = 0;
    lStack_60 = 0;
    plStack_68 = (longlong *)0x180878b88;
    LOCK();
    UNLOCK();
    pplVar4 = &plStack_68;
    if (pplRam0000000180878b88 != (longlong **)0x0) {
      pplVar4 = pplRam0000000180878b88 + 1;
      pplRam0000000180878b88 = &plStack_68;
      *pplVar4 = (longlong *)&plStack_68;
      LOCK();
      plVar12 = pplVar11[3];
      bVar13 = plVar12 == (longlong *)0x0;
      if (bVar13) {
        pplVar11[3] = (longlong *)0xffffffffffffffff;
        plVar12 = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar13) {
        SetEvent(plVar12);
      }
      LOCK();
      UNLOCK();
      pplVar4 = pplRam0000000180878b88;
      if (lStack_58 == 0) {
        lVar8 = CreateEventA(0,0,0,0);
        LOCK();
        bVar13 = lStack_58 == 0;
        lVar10 = lVar8;
        if (!bVar13) {
          lVar10 = lStack_58;
        }
        lStack_58 = lVar10;
        UNLOCK();
        if (bVar13) {
          WaitForSingleObject(lVar8,0xffffffff);
        }
        CloseHandle(lVar8);
        pplVar4 = pplRam0000000180878b88;
      }
    }
    pplRam0000000180878b88 = pplVar4;
    piVar1 = (int *)*param_1;
    iVar5 = FUN_180744f50(piVar1 + 6);
    if (iVar5 == 0) {
      iVar5 = FUN_1807425d0(piVar1 + 8);
      if (iVar5 != 0) {
        FUN_180745730(piVar1 + 6);
        goto code_r0x000180741803;
      }
    }
    else {
      piVar9 = (int *)_errno();
      iVar5 = *piVar9;
code_r0x000180741803:
      if (iVar5 != 0) {
        LOCK();
        UNLOCK();
        if (lStack_60 == 0) {
          LOCK();
          pplVar11 = (longlong **)*plStack_68;
          if (&plStack_68 == pplVar11) {
            *plStack_68 = 0;
            pplVar11 = &plStack_68;
          }
          UNLOCK();
          if (&plStack_68 == pplVar11) {
            return iVar5;
          }
          FUN_1807445c0(&uStack_50);
          LOCK();
          UNLOCK();
        }
        LOCK();
        lVar10 = *(longlong *)(lStack_60 + 0x10);
        bVar13 = lVar10 == 0;
        if (bVar13) {
          *(longlong *)(lStack_60 + 0x10) = -1;
          lVar10 = 0;
        }
        UNLOCK();
        if (bVar13) {
          return iVar5;
        }
        SetEvent(lVar10);
        return iVar5;
      }
    }
    iVar5 = 0;
    if (piVar1[1] < *piVar1) {
      iVar6 = FUN_180745730();
      if (iVar6 != 0) {
        piVar9 = (int *)_errno();
        iVar5 = *piVar9;
      }
      iVar6 = FUN_1807427e0(piVar1 + 8);
      iVar7 = 0x10;
    }
    else {
      *param_1 = 0;
      iVar6 = FUN_180745540(piVar1 + 6);
      if (iVar6 != 0) {
        piVar9 = (int *)_errno();
        iVar5 = *piVar9;
      }
      iVar7 = FUN_180745540(piVar1 + 4);
      iVar6 = 0;
      if (iVar7 != 0) {
        piVar9 = (int *)_errno();
        iVar6 = *piVar9;
      }
      iVar7 = FUN_1807427e0(piVar1 + 8);
      if (iVar7 == 0) {
        iVar7 = FUN_180741f20(piVar1 + 8);
      }
      piVar9 = *(int **)(piVar1 + 10);
      if (piRam0000000180878b58 != piVar1) {
        *(int **)(*(longlong *)(piVar1 + 0xc) + 0x28) = *(int **)(piVar1 + 10);
        piVar9 = piRam0000000180878b58;
      }
      piRam0000000180878b58 = piVar9;
      piVar9 = *(int **)(piVar1 + 0xc);
      if (piRam0000000180878b60 != piVar1) {
        *(int **)(*(longlong *)(piVar1 + 10) + 0x30) = *(int **)(piVar1 + 0xc);
        piVar9 = piRam0000000180878b60;
      }
      piRam0000000180878b60 = piVar9;
      free(piVar1);
    }
    LOCK();
    UNLOCK();
    lVar10 = lStack_60;
    iVar2 = iVar6;
    iVar3 = iVar7;
    if (lStack_60 == 0) {
      LOCK();
      pplVar11 = (longlong **)*plStack_68;
      if (&plStack_68 == pplVar11) {
        *plStack_68 = 0;
        pplVar11 = &plStack_68;
      }
      UNLOCK();
      if (&plStack_68 == pplVar11) goto code_r0x000180741a50;
      FUN_1807445c0(&uStack_50);
      LOCK();
      UNLOCK();
      lVar10 = lStack_60;
    }
  }
  iVar7 = iVar3;
  iVar6 = iVar2;
  LOCK();
  lVar8 = *(longlong *)(lVar10 + 0x10);
  bVar13 = lVar8 == 0;
  if (bVar13) {
    *(longlong *)(lVar10 + 0x10) = -1;
    lVar8 = 0;
  }
  UNLOCK();
  if (!bVar13) {
    SetEvent(lVar8);
  }
code_r0x000180741a50:
  if ((iVar5 == 0) && (iVar5 = iVar7, iVar6 != 0)) {
    iVar5 = iVar6;
  }
  return iVar5;
}

