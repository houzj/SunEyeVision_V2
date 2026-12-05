
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18007c3c0(longlong param_1,int *param_2,int param_3)

{
  int *piVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  char cVar9;
  uint uVar10;
  int iVar11;
  undefined8 uVar12;
  longlong lVar13;
  undefined8 **ppuVar14;
  undefined8 *puVar15;
  undefined1 *puVar16;
  undefined8 *puVar17;
  ulonglong uVar18;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  int local_e0;
  int *local_d8;
  int local_c8;
  longlong *local_c0;
  longlong *local_b8;
  int local_b0 [2];
  int *local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined4 local_90;
  longlong local_88;
  longlong *local_80;
  longlong local_78;
  undefined8 *local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_90 = 0;
  local_c8 = 0;
  iVar11 = *param_2;
  if (iVar11 == 0) {
    return 0;
  }
  if (iVar11 == 1) {
    return param_3;
  }
  if (iVar11 == 2) {
    return param_2[1];
  }
  local_a8 = param_2;
  if (iVar11 != 3) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 == '\0') {
      return 0;
    }
    uVar12 = FUN_18001db50();
    local_e8 = 0x3b1;
    FUN_180015b40(uVar12,4,"[%s@%d] Invalid index param, please have a check",
                  "CCustomOutputHandler::GetIndexFromVariable");
    return 0;
  }
  piVar1 = param_2 + 2;
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  if ((char)*piVar1 == '\0') {
    lVar13 = 0;
  }
  else {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (*(char *)((longlong)piVar1 + lVar13) != '\0');
  }
  FUN_180006300(&local_60,piVar1,lVar13);
  iVar11 = param_2[1];
  lVar13 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
  local_b0[0] = iVar11;
  FUN_18009ac40(lVar13 + 8,&local_78,local_b0);
  if (local_78 == *(longlong *)(lVar13 + 8)) {
    iVar11 = -0x1ffffcec;
    goto LAB_18007c73e;
  }
  FUN_1800cb190(lVar13,&local_c0,iVar11);
  uVar8 = local_50;
  plVar4 = local_b8;
  if (local_c0 == (longlong *)0x0) {
    if (local_b8 != (longlong *)0x0) {
      LOCK();
      plVar2 = local_b8 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*local_b8)(local_b8);
        LOCK();
        piVar3 = (int *)((longlong)plVar4 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*local_b8 + 8))();
        }
      }
    }
    iVar11 = -0x1ffffffd;
    goto LAB_18007c73e;
  }
  puVar5 = (undefined8 *)*local_c0;
  cVar9 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar7 = puVar5;
  puVar17 = (undefined8 *)puVar5[1];
  while (cVar9 == '\0') {
    puVar15 = puVar17 + 4;
    puVar16 = &local_60;
    if (0xf < local_48) {
      puVar16 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    }
    uVar6 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    uVar18 = uVar8;
    if (uVar6 < uVar8) {
      uVar18 = uVar6;
    }
    if (uVar18 == 0) {
      uVar10 = 0;
    }
    else {
      uVar10 = memcmp(puVar15,puVar16,uVar18);
    }
    if (uVar10 == 0) {
      if (uVar6 < uVar8) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar6 != uVar8);
      }
    }
    if ((int)uVar10 < 0) {
      puVar15 = (undefined8 *)puVar17[2];
      puVar17 = puVar7;
    }
    else {
      puVar15 = (undefined8 *)*puVar17;
    }
    puVar7 = puVar17;
    puVar17 = puVar15;
    cVar9 = *(char *)((longlong)puVar15 + 0x19);
  }
  if (puVar7 == puVar5) {
LAB_18007c61d:
    local_98 = puVar5;
    ppuVar14 = &local_98;
  }
  else {
    puVar17 = puVar7 + 4;
    uVar6 = puVar7[6];
    if (0xf < (ulonglong)puVar7[7]) {
      puVar17 = (undefined8 *)*puVar17;
    }
    puVar16 = &local_60;
    if (0xf < local_48) {
      puVar16 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    }
    uVar18 = uVar6;
    if (uVar8 < uVar6) {
      uVar18 = uVar8;
    }
    if (uVar18 == 0) {
      uVar10 = 0;
    }
    else {
      uVar10 = memcmp(puVar16,puVar17,uVar18);
    }
    if (uVar10 == 0) {
      if (uVar8 < uVar6) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar8 != uVar6);
      }
    }
    if ((int)uVar10 < 0) goto LAB_18007c61d;
    local_a0 = puVar7;
    ppuVar14 = &local_a0;
  }
  local_70 = *ppuVar14;
  if (local_70 == puVar5) {
    iVar11 = -0x1ffffcec;
  }
  else {
    FUN_1800f7840(local_c0,&local_88,&local_60);
    if (local_88 == 0) {
      if (local_80 != (longlong *)0x0) {
        LOCK();
        plVar4 = local_80 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*local_80)(local_80);
          LOCK();
          piVar3 = (int *)((longlong)local_80 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*local_80 + 8))(local_80);
          }
        }
      }
      iVar11 = -0x1ffffffd;
    }
    else {
      lVar13 = *(longlong *)(local_88 + 0x10);
      if (lVar13 == 0) {
        iVar11 = -0x1ffffcec;
      }
      else if (*(int *)(lVar13 + 0x68) < 1) {
        iVar11 = -0x1fffffec;
        if (*(int *)(lVar13 + 0x68) == 0) {
          iVar11 = -0x1ffffcec;
        }
      }
      else {
        local_c8 = *(int *)(*(longlong *)(lVar13 + 0x70) + 8);
        iVar11 = 0;
      }
      if (local_80 != (longlong *)0x0) {
        LOCK();
        plVar4 = local_80 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*local_80)(local_80);
          LOCK();
          piVar3 = (int *)((longlong)local_80 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*local_80 + 8))(local_80);
          }
        }
      }
      plVar4 = local_b8;
      if (iVar11 == 0) {
        if (local_b8 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_b8 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*local_b8)(local_b8);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*local_b8 + 8))();
            }
          }
        }
        iVar11 = 0;
        param_2 = local_a8;
        goto LAB_18007c73e;
      }
    }
  }
  plVar4 = local_b8;
  param_2 = local_a8;
  if (local_b8 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_b8 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*local_b8)(local_b8);
      LOCK();
      piVar3 = (int *)((longlong)plVar4 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      param_2 = local_a8;
      if (*piVar3 == 0) {
        (**(code **)(*local_b8 + 8))();
        param_2 = local_a8;
      }
    }
  }
LAB_18007c73e:
  if (0xf < local_48) {
    operator_delete((void *)CONCAT71(uStack_5f,local_60));
  }
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  if (iVar11 != 0) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar12 = FUN_18001db50();
      local_e0 = param_2[1];
      local_e8 = 0x3a9;
      local_d8 = piVar1;
      FUN_180015b40(uVar12,4,"[%s@%d] Get index from variable[%d, %s] faild, use 0 instead",
                    "CCustomOutputHandler::GetIndexFromVariable");
    }
    return 0;
  }
  return local_c8;
}

