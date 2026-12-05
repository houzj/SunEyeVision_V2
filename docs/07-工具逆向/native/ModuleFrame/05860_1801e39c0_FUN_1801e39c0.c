
int FUN_1801e39c0(longlong *param_1)

{
  int *_Memory;
  int iVar1;
  int iVar2;
  longlong **pplVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  HANDLE pvVar7;
  int *piVar8;
  HANDLE pvVar9;
  longlong **pplVar10;
  longlong *plVar11;
  longlong lVar12;
  bool bVar13;
  longlong *local_68;
  longlong local_60;
  HANDLE local_58;
  undefined8 local_50;
  longlong *local_48;
  longlong local_40;
  HANDLE local_38;
  undefined8 local_30;
  
  pplVar3 = DAT_1802b19e8;
  pplVar10 = DAT_1802b19e0;
  iVar4 = 0;
  iVar6 = 0;
  iVar5 = 0;
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if (*param_1 == -1) {
    local_30 = 0;
    local_38 = (HANDLE)0x0;
    local_40 = 0;
    local_48 = (longlong *)&DAT_1802b19e8;
    LOCK();
    UNLOCK();
    pplVar10 = &local_48;
    if (DAT_1802b19e8 != (longlong **)0x0) {
      pplVar10 = DAT_1802b19e8 + 1;
      DAT_1802b19e8 = &local_48;
      *pplVar10 = (longlong *)&local_48;
      LOCK();
      plVar11 = pplVar3[3];
      bVar13 = plVar11 == (longlong *)0x0;
      if (bVar13) {
        pplVar3[3] = (longlong *)0xffffffffffffffff;
        plVar11 = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar13) {
        SetEvent(plVar11);
      }
      LOCK();
      UNLOCK();
      pplVar10 = DAT_1802b19e8;
      if (local_38 == (HANDLE)0x0) {
        pvVar7 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
        LOCK();
        bVar13 = local_38 == (HANDLE)0x0;
        pvVar9 = pvVar7;
        if (!bVar13) {
          pvVar9 = local_38;
        }
        local_38 = pvVar9;
        UNLOCK();
        if (bVar13) {
          WaitForSingleObject(pvVar7,0xffffffff);
        }
        CloseHandle(pvVar7);
        pplVar10 = DAT_1802b19e8;
      }
    }
    DAT_1802b19e8 = pplVar10;
    if (*param_1 == -1) {
      *param_1 = 0;
    }
    else {
      iVar4 = 0x10;
    }
    LOCK();
    UNLOCK();
    lVar12 = local_40;
    iVar1 = iVar6;
    iVar2 = 0;
    if (local_40 == 0) {
      LOCK();
      pplVar10 = (longlong **)*local_48;
      if (&local_48 == pplVar10) {
        *local_48 = 0;
        pplVar10 = &local_48;
      }
      UNLOCK();
      if (&local_48 == pplVar10) goto LAB_1801e3d10;
      FUN_1801e71b0(&local_30);
      LOCK();
      UNLOCK();
      lVar12 = local_40;
      iVar1 = 0;
      iVar2 = 0;
    }
  }
  else {
    local_50 = 0;
    local_58 = (HANDLE)0x0;
    local_60 = 0;
    local_68 = (longlong *)&DAT_1802b19e0;
    LOCK();
    UNLOCK();
    pplVar3 = &local_68;
    if (DAT_1802b19e0 != (longlong **)0x0) {
      pplVar3 = DAT_1802b19e0 + 1;
      DAT_1802b19e0 = &local_68;
      *pplVar3 = (longlong *)&local_68;
      LOCK();
      plVar11 = pplVar10[3];
      bVar13 = plVar11 == (longlong *)0x0;
      if (bVar13) {
        pplVar10[3] = (longlong *)0xffffffffffffffff;
        plVar11 = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar13) {
        SetEvent(plVar11);
      }
      LOCK();
      UNLOCK();
      pplVar3 = DAT_1802b19e0;
      if (local_58 == (HANDLE)0x0) {
        pvVar7 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
        LOCK();
        bVar13 = local_58 == (HANDLE)0x0;
        pvVar9 = pvVar7;
        if (!bVar13) {
          pvVar9 = local_58;
        }
        local_58 = pvVar9;
        UNLOCK();
        if (bVar13) {
          WaitForSingleObject(pvVar7,0xffffffff);
        }
        CloseHandle(pvVar7);
        pplVar3 = DAT_1802b19e0;
      }
    }
    DAT_1802b19e0 = pplVar3;
    _Memory = (int *)*param_1;
    iVar4 = FUN_1801e7b40(_Memory + 6);
    if (iVar4 == 0) {
      iVar4 = FUN_1801e4fa0(_Memory + 8);
      if (iVar4 != 0) {
        FUN_1801e8790(_Memory + 6);
        goto LAB_1801e3ac3;
      }
    }
    else {
      piVar8 = _errno();
      iVar4 = *piVar8;
LAB_1801e3ac3:
      if (iVar4 != 0) {
        LOCK();
        UNLOCK();
        if (local_60 == 0) {
          LOCK();
          pplVar10 = (longlong **)*local_68;
          if (&local_68 == pplVar10) {
            *local_68 = 0;
            pplVar10 = &local_68;
          }
          UNLOCK();
          if (&local_68 == pplVar10) {
            return iVar4;
          }
          FUN_1801e71b0(&local_50);
          LOCK();
          UNLOCK();
        }
        LOCK();
        pvVar9 = *(HANDLE *)(local_60 + 0x10);
        bVar13 = pvVar9 == (HANDLE)0x0;
        if (bVar13) {
          *(longlong *)(local_60 + 0x10) = -1;
          pvVar9 = (HANDLE)0x0;
        }
        UNLOCK();
        if (bVar13) {
          return iVar4;
        }
        SetEvent(pvVar9);
        return iVar4;
      }
    }
    iVar4 = 0;
    if (_Memory[1] < *_Memory) {
      iVar5 = FUN_1801e8790();
      if (iVar5 != 0) {
        piVar8 = _errno();
        iVar4 = *piVar8;
      }
      iVar5 = FUN_1801e51b0(_Memory + 8);
      iVar6 = 0x10;
    }
    else {
      *param_1 = 0;
      iVar5 = FUN_1801e85a0(_Memory + 6);
      if (iVar5 != 0) {
        piVar8 = _errno();
        iVar4 = *piVar8;
      }
      iVar6 = FUN_1801e85a0(_Memory + 4);
      iVar5 = 0;
      if (iVar6 != 0) {
        piVar8 = _errno();
        iVar5 = *piVar8;
      }
      iVar6 = FUN_1801e51b0(_Memory + 8);
      if (iVar6 == 0) {
        iVar6 = FUN_1801e48f0(_Memory + 8);
      }
      piVar8 = *(int **)(_Memory + 10);
      if (DAT_1802b19b0 != _Memory) {
        *(int **)(*(longlong *)(_Memory + 0xc) + 0x28) = *(int **)(_Memory + 10);
        piVar8 = DAT_1802b19b0;
      }
      DAT_1802b19b0 = piVar8;
      piVar8 = *(int **)(_Memory + 0xc);
      if (DAT_1802b19b8 != _Memory) {
        *(int **)(*(longlong *)(_Memory + 10) + 0x30) = *(int **)(_Memory + 0xc);
        piVar8 = DAT_1802b19b8;
      }
      DAT_1802b19b8 = piVar8;
      free(_Memory);
    }
    LOCK();
    UNLOCK();
    lVar12 = local_60;
    iVar1 = iVar5;
    iVar2 = iVar6;
    if (local_60 == 0) {
      LOCK();
      pplVar10 = (longlong **)*local_68;
      if (&local_68 == pplVar10) {
        *local_68 = 0;
        pplVar10 = &local_68;
      }
      UNLOCK();
      if (&local_68 == pplVar10) goto LAB_1801e3d10;
      FUN_1801e71b0(&local_50);
      LOCK();
      UNLOCK();
      lVar12 = local_60;
    }
  }
  iVar6 = iVar2;
  iVar5 = iVar1;
  LOCK();
  pvVar9 = *(HANDLE *)(lVar12 + 0x10);
  bVar13 = pvVar9 == (HANDLE)0x0;
  if (bVar13) {
    *(longlong *)(lVar12 + 0x10) = -1;
    pvVar9 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar13) {
    SetEvent(pvVar9);
  }
LAB_1801e3d10:
  if ((iVar4 == 0) && (iVar4 = iVar6, iVar5 != 0)) {
    iVar4 = iVar5;
  }
  return iVar4;
}

