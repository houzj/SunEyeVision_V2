
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18005feb0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined1 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  char cVar11;
  uint uVar12;
  int iVar13;
  undefined8 uVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  undefined1 *puVar17;
  undefined8 *puVar18;
  undefined8 **ppuVar19;
  ulonglong uVar20;
  int iVar21;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  undefined8 local_90;
  undefined8 *local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  ulonglong local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  local_90 = param_2;
  local_88 = param_3;
  FUN_180006300(&local_70,"RunningPolicy",0xd);
  uVar10 = local_58;
  uVar9 = local_60;
  puVar3 = (undefined8 *)param_3[1];
  puVar5 = (undefined1 *)CONCAT71(uStack_6f,local_70);
  cVar11 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar6 = puVar3;
  puVar18 = (undefined8 *)puVar3[1];
  while (cVar11 == '\0') {
    puVar16 = puVar18 + 4;
    puVar17 = &local_70;
    if (0xf < uVar10) {
      puVar17 = puVar5;
    }
    uVar4 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    uVar20 = uVar9;
    if (uVar4 < uVar9) {
      uVar20 = uVar4;
    }
    if (uVar20 == 0) {
      uVar12 = 0;
    }
    else {
      uVar12 = memcmp(puVar16,puVar17,uVar20);
    }
    if (uVar12 == 0) {
      if (uVar4 < uVar9) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar4 != uVar9);
      }
    }
    if ((int)uVar12 < 0) {
      puVar16 = (undefined8 *)puVar18[2];
      puVar18 = puVar6;
    }
    else {
      puVar16 = (undefined8 *)*puVar18;
    }
    puVar6 = puVar18;
    puVar18 = puVar16;
    param_3 = local_88;
    cVar11 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puVar6 != puVar3) {
    puVar18 = puVar6 + 4;
    uVar4 = puVar6[6];
    if (0xf < (ulonglong)puVar6[7]) {
      puVar18 = (undefined8 *)*puVar18;
    }
    puVar17 = &local_70;
    if (0xf < uVar10) {
      puVar17 = puVar5;
    }
    uVar20 = uVar4;
    if (uVar9 < uVar4) {
      uVar20 = uVar9;
    }
    if (uVar20 == 0) {
      uVar12 = 0;
    }
    else {
      uVar12 = memcmp(puVar17,puVar18,uVar20);
    }
    if (uVar12 == 0) {
      if (uVar9 < uVar4) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar9 != uVar4);
      }
    }
    if (-1 < (int)uVar12) {
      local_88 = puVar6;
      ppuVar19 = &local_88;
      goto LAB_18006001a;
    }
  }
  local_80 = puVar3;
  ppuVar19 = &local_80;
LAB_18006001a:
  puVar3 = *ppuVar19;
  if (0xf < uVar10) {
    operator_delete(puVar5);
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  iVar21 = 0;
  if (puVar3 == (undefined8 *)param_3[1]) {
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = (longlong *)0x0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    plVar8 = DAT_1802b2240;
    lVar7 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      uVar14 = local_90;
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          uVar14 = local_90;
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
            uVar14 = local_90;
          }
        }
      }
    }
    else {
      iVar13 = *(int *)(lVar7 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      uVar14 = local_90;
      if (iVar13 < 3) {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        uVar14 = local_90;
        local_b0 = FUN_180006450(local_90);
        local_b8 = 0x1767;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Running policy data is empty",
                      "CControlDelegate::LoadRunningPolicyFromMem");
      }
    }
  }
  else {
    iVar21 = *(int *)(puVar3 + 10);
    if (iVar21 < 1) {
      cVar11 = FUN_18001dbc0(2);
      uVar14 = local_90;
      if (cVar11 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        uVar14 = local_90;
        local_b0 = FUN_180006450(local_90);
        local_b8 = 0x1761;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Running policy data len is 0",
                      "CControlDelegate::LoadRunningPolicyFromMem");
      }
    }
    else {
      uVar14 = puVar3[8];
      if ((DAT_1802b3df8 & 1) == 0) {
        DAT_1802b3df8 = DAT_1802b3df8 | 1;
        FUN_1800eca40();
        atexit(FUN_180203140);
      }
      iVar13 = FUN_1800ed7d0(&DAT_1802b3e00,uVar14,iVar21);
      uVar14 = local_90;
      if (iVar13 != 0) {
        cVar11 = FUN_18001dbc0(4);
        if (cVar11 == '\0') {
          return iVar13;
        }
        local_a8 = (undefined8 *)FUN_18008f870(local_50,iVar13);
        if (0xf < (ulonglong)local_a8[3]) {
          local_a8 = (undefined8 *)*local_a8;
        }
        uVar14 = FUN_180006450(local_90);
        uVar15 = FUN_18001db50();
        local_b8 = 0x175c;
        local_b0 = uVar14;
        FUN_180015b40(uVar15,4,"[%s@%d] %s Read running policy data failed, error code=%s",
                      "CControlDelegate::LoadRunningPolicyFromMem");
        if (0xf < local_38) {
          operator_delete(local_50[0]);
          return iVar13;
        }
        return iVar13;
      }
    }
  }
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar8 = DAT_1802b2240;
  lVar7 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar7 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
  }
  else {
    iVar13 = *(int *)(lVar7 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    if (iVar13 < 3) {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_b0 = FUN_180006450(uVar14);
      local_a8 = (undefined8 *)CONCAT44(local_a8._4_4_,iVar21);
      local_b8 = 0x176c;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Running policy data len=%d",
                    "CControlDelegate::LoadRunningPolicyFromMem");
    }
  }
  return 0;
}

