
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18012ca10(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  undefined1 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  ulonglong uVar10;
  uint uVar11;
  int iVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined8 *puVar15;
  undefined1 *puVar16;
  undefined8 *puVar17;
  longlong lVar18;
  ulonglong uVar19;
  undefined8 **ppuVar20;
  undefined1 auStack_108 [32];
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  undefined4 local_c8;
  undefined4 local_c4;
  longlong local_c0;
  longlong *local_b8;
  longlong *local_b0;
  undefined8 *local_a8;
  undefined8 *local_a0;
  undefined1 local_98 [8];
  undefined1 local_90 [8];
  longlong *local_88;
  undefined1 local_80 [8];
  longlong *local_78;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  ulonglong local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  lVar18 = 0;
  local_c8 = param_2;
  local_c4 = param_4;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  plVar13 = (longlong *)FUN_18010ab20(&DAT_1802b2890,local_90,param_2);
  local_e8 = *plVar13;
  local_e0 = (longlong *)plVar13[1];
  *plVar13 = 0;
  plVar13[1] = 0;
  if (local_88 != (longlong *)0x0) {
    LOCK();
    plVar13 = local_88 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_88)(local_88);
      LOCK();
      piVar1 = (int *)((longlong)local_88 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_88 + 8))(local_88);
      }
    }
  }
  if (local_e8 == 0) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    plVar14 = (longlong *)FUN_180108f30(&DAT_1802b2890,local_80,param_2);
    plVar13 = local_e0;
    if (*plVar14 == 0) {
      local_c0 = 0;
    }
    else {
      local_c0 = *plVar14 + 0x30;
    }
    plVar4 = (longlong *)plVar14[1];
    *plVar14 = 0;
    plVar14[1] = 0;
    local_b8 = local_e0;
    local_e8 = local_c0;
    plVar14 = plVar4;
    if (local_e0 != (longlong *)0x0) {
      LOCK();
      plVar2 = local_e0 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        puVar5 = (undefined8 *)*local_e0;
        local_e0 = plVar4;
        (*(code *)*puVar5)(plVar13);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar14 = local_e0;
        if (*piVar1 == 0) {
          (**(code **)(*local_b8 + 8))();
          plVar14 = local_e0;
        }
      }
    }
    local_e0 = plVar14;
    if (local_78 != (longlong *)0x0) {
      LOCK();
      plVar13 = local_78 + 1;
      *(int *)plVar13 = (int)*plVar13 + -1;
      UNLOCK();
      if ((int)*plVar13 == 0) {
        (**(code **)*local_78)(local_78);
        LOCK();
        piVar1 = (int *)((longlong)local_78 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_78 + 8))(local_78);
        }
      }
    }
    if (local_c0 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar4 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      return 0xe0000302;
    }
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  if (*param_3 != '\0') {
    lVar18 = -1;
    do {
      lVar18 = lVar18 + 1;
    } while (param_3[lVar18] != '\0');
  }
  FUN_180006300(&local_68,param_3,lVar18);
  lVar9 = local_e8;
  lVar18 = local_e8 + 0x18;
  FUN_1801e5810(lVar18);
  uVar10 = local_58;
  puVar5 = *(undefined8 **)(lVar9 + 8);
  puVar7 = (undefined1 *)CONCAT71(uStack_67,local_68);
  cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
  plVar13 = (longlong *)(lVar9 + 8);
  puVar8 = puVar5;
  puVar17 = (undefined8 *)puVar5[1];
  while (local_b0 = plVar13, cVar3 == '\0') {
    puVar15 = puVar17 + 4;
    puVar16 = &local_68;
    if (0xf < local_50) {
      puVar16 = puVar7;
    }
    uVar6 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    uVar19 = uVar10;
    if (uVar6 < uVar10) {
      uVar19 = uVar6;
    }
    if (uVar19 == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar15,puVar16,uVar19);
    }
    if (uVar11 == 0) {
      if (uVar6 < uVar10) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar6 != uVar10);
      }
    }
    if ((int)uVar11 < 0) {
      puVar15 = (undefined8 *)puVar17[2];
      puVar17 = puVar8;
    }
    else {
      puVar15 = (undefined8 *)*puVar17;
    }
    puVar7 = (undefined1 *)CONCAT71(uStack_67,local_68);
    plVar13 = local_b0;
    puVar8 = puVar17;
    puVar17 = puVar15;
    cVar3 = *(char *)((longlong)puVar15 + 0x19);
  }
  if (puVar8 != puVar5) {
    puVar17 = puVar8 + 4;
    uVar6 = puVar8[6];
    if (0xf < (ulonglong)puVar8[7]) {
      puVar17 = (undefined8 *)*puVar17;
    }
    puVar16 = &local_68;
    if (0xf < local_50) {
      puVar16 = puVar7;
    }
    uVar19 = uVar6;
    if (uVar10 < uVar6) {
      uVar19 = uVar10;
    }
    if (uVar19 == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar16,puVar17,uVar19);
    }
    if (uVar11 == 0) {
      if (uVar10 < uVar6) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar10 != uVar6);
      }
    }
    if (-1 < (int)uVar11) {
      local_a8 = puVar8;
      ppuVar20 = &local_a8;
      goto LAB_18012cd1a;
    }
  }
  local_a0 = puVar5;
  ppuVar20 = &local_a0;
LAB_18012cd1a:
  local_b0 = *ppuVar20;
  if (local_b0 != (undefined8 *)*plVar13) {
    FUN_18001fcd0(plVar13,local_98);
  }
  FUN_1801e5770(lVar18);
  if ((DAT_1802b3c00 & 1) == 0) {
    DAT_1802b3c00 = DAT_1802b3c00 | 1;
    FUN_1800c92a0(&DAT_1802b3c10);
    _DAT_1802b3c10 = CModuleInputCache::vftable;
    DAT_1802b3cc0 = 0;
    _DAT_1802b3cc8 = 0;
    DAT_1802b3cc0 = FUN_18003c820();
    iVar12 = _Mtx_init(&DAT_1802b3cd0,2);
    if (iVar12 != 0) {
      std::_Throw_C_error(iVar12);
    }
    atexit(FUN_180202f30);
  }
  FUN_1800cb190(&DAT_1802b3c10,&local_d8,local_c8);
  if (local_d8 != 0) {
    FUN_1800f9d00(local_d8,&local_68,local_c4);
  }
  plVar13 = local_d0;
  if (local_d0 != (longlong *)0x0) {
    LOCK();
    plVar14 = local_d0 + 1;
    *(int *)plVar14 = (int)*plVar14 + -1;
    UNLOCK();
    if ((int)*plVar14 == 0) {
      (**(code **)*local_d0)(local_d0);
      LOCK();
      piVar1 = (int *)((longlong)plVar13 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_d0 + 8))();
      }
    }
  }
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  plVar13 = local_e0;
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  if (local_e0 != (longlong *)0x0) {
    LOCK();
    plVar14 = local_e0 + 1;
    *(int *)plVar14 = (int)*plVar14 + -1;
    UNLOCK();
    if ((int)*plVar14 == 0) {
      (**(code **)*local_e0)(local_e0);
      LOCK();
      piVar1 = (int *)((longlong)plVar13 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_e0 + 8))();
      }
    }
  }
  return 0;
}

