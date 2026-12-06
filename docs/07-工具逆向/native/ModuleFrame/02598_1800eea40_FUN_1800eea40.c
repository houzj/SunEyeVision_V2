
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1800eea40(longlong param_1,undefined4 param_2,char *param_3,int param_4,void *param_5,
                      int param_6,undefined8 *param_7)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  int iVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  void *_Dst;
  undefined8 uVar10;
  longlong *plVar11;
  undefined1 *puVar12;
  longlong *plVar13;
  longlong *plVar14;
  rsize_t _DstSize;
  ulonglong uVar15;
  longlong lVar16;
  ulonglong _Size;
  ulonglong uVar17;
  longlong lVar18;
  undefined1 auStack_118 [32];
  longlong local_f8;
  undefined1 local_e8;
  int local_e0;
  int local_dc;
  void *local_d8;
  longlong *local_d0;
  void *local_c8;
  longlong *plStack_c0;
  longlong *local_b8;
  int local_b0;
  longlong *local_a8;
  undefined4 local_a0 [2];
  int local_98;
  undefined8 *local_90;
  longlong local_88;
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  ulonglong local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_80 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_c8 = param_5;
  local_98 = param_6;
  local_90 = param_7;
  if ((param_3 == (char *)0x0) || (param_5 == (void *)0x0)) {
    return 0xe0000001;
  }
  local_88 = param_1 + 0x188;
  local_b0 = param_4;
  local_a0[0] = param_2;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  local_60 = 0xf;
  lVar18 = 0;
  local_68 = 0;
  local_78 = 0;
  uVar9 = 0;
  lVar16 = lVar18;
  if (*param_3 != '\0') {
    lVar16 = -1;
    do {
      lVar16 = lVar16 + 1;
    } while (param_3[lVar16] != '\0');
  }
  FUN_180006300(&local_78,param_3,lVar16);
  local_b8 = (longlong *)FUN_1800f07b0(param_1 + 8,local_a0);
  uVar15 = local_60;
  uVar3 = local_68;
  local_a8 = (longlong *)*local_b8;
  cVar6 = *(char *)(local_a8[1] + 0x19);
  plVar14 = local_a8;
  plVar13 = (longlong *)local_a8[1];
  while (cVar6 == '\0') {
    plVar11 = plVar13 + 4;
    puVar12 = &local_78;
    if (0xf < uVar15) {
      puVar12 = (undefined1 *)CONCAT71(uStack_77,local_78);
    }
    uVar17 = plVar13[6];
    if (0xf < (ulonglong)plVar13[7]) {
      plVar11 = (longlong *)*plVar11;
    }
    _Size = uVar3;
    if (uVar17 < uVar3) {
      _Size = uVar17;
    }
    uVar8 = uVar9;
    if (_Size != 0) {
      uVar8 = memcmp(plVar11,puVar12,_Size);
    }
    if (uVar8 == 0) {
      if (uVar17 < uVar3) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar17 != uVar3);
      }
    }
    if ((int)uVar8 < 0) {
      plVar11 = (longlong *)plVar13[2];
      plVar13 = plVar14;
    }
    else {
      plVar11 = (longlong *)*plVar13;
    }
    plVar14 = plVar13;
    plVar13 = plVar11;
    param_6 = local_98;
    cVar6 = *(char *)((longlong)plVar11 + 0x19);
  }
  if (plVar14 == local_a8) {
LAB_1800eebff:
    local_a8 = (longlong *)&local_78;
    local_f8 = FUN_1800f22a0(local_b8);
    FUN_1800f2310(local_b8,&local_b8,plVar14,local_f8 + 0x20);
    plVar14 = local_b8;
  }
  else {
    plVar13 = plVar14 + 4;
    uVar15 = plVar14[6];
    if (0xf < (ulonglong)plVar14[7]) {
      plVar13 = (longlong *)*plVar13;
    }
    puVar12 = &local_78;
    if (0xf < local_60) {
      puVar12 = (undefined1 *)CONCAT71(uStack_77,local_78);
    }
    uVar17 = uVar15;
    if (uVar3 < uVar15) {
      uVar17 = uVar3;
    }
    if (uVar17 != 0) {
      uVar9 = memcmp(puVar12,plVar13,uVar17);
    }
    if (uVar9 == 0) {
      if (uVar3 < uVar15) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar3 != uVar15);
      }
    }
    if ((int)uVar9 < 0) goto LAB_1800eebff;
  }
  plVar13 = plVar14 + 8;
  if (0xf < local_60) {
    operator_delete((void *)CONCAT71(uStack_77,local_78));
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  local_e0 = 0;
  local_dc = 0;
  local_d0 = (longlong *)0x0;
  local_d8 = (void *)0x0;
  uVar3 = (plVar14[9] - *plVar13) / 0x18;
  uVar15 = (ulonglong)local_b0;
  if (uVar15 < uVar3) {
    piVar2 = (int *)(*plVar13 + uVar15 * 0x18);
    local_e0 = *piVar2;
    local_dc = piVar2[1];
    FUN_18007dd70(&local_d8,piVar2 + 2);
LAB_1800eecde:
    iVar7 = local_dc;
    if (local_dc < param_6) goto LAB_1800eed03;
    *local_90 = local_d8;
    memcpy_s(local_d8,(longlong)local_dc,local_c8,(longlong)param_6);
    iVar5 = local_dc;
  }
  else {
    iVar7 = -0x1fffffec;
    if ((int)uVar3 == 0) {
      iVar7 = -0x1ffffcec;
    }
    if (iVar7 == 0) goto LAB_1800eecde;
LAB_1800eed03:
    _DstSize = (rsize_t)param_6;
    _Dst = (void *)thunk_FUN_1801e90b0(_DstSize,&DAT_1802b1a11);
    puVar4 = local_90;
    *local_90 = _Dst;
    if (_Dst == (void *)0x0) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18001db50();
        local_f8 = CONCAT44(local_f8._4_4_,0x2d);
        FUN_180015b40(uVar10,4,"[%s@%d] Alloc memory fail","CSafePointerResultCache::SetPointset");
      }
      lVar18 = 0xe0000003;
      goto LAB_1800eee2e;
    }
    memcpy_s(_Dst,_DstSize,local_c8,_DstSize);
    local_c8 = (void *)0x0;
    plStack_c0 = (longlong *)0x0;
    FUN_180071f20(&local_c8,*puVar4,local_e8);
    FUN_18001d870(&local_d8,&local_c8);
    plVar11 = plStack_c0;
    iVar7 = param_6;
    iVar5 = param_6;
    if (plStack_c0 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_c0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_c0)(plStack_c0);
        LOCK();
        piVar2 = (int *)((longlong)plVar11 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_c0 + 8))();
        }
      }
    }
  }
  local_dc = iVar5;
  lVar16 = *plVar13;
  local_e0 = param_6;
  if (uVar15 < (ulonglong)((plVar14[9] - lVar16) / 0x18)) {
    *(int *)(lVar16 + uVar15 * 0x18) = param_6;
    *(int *)(lVar16 + 4 + uVar15 * 0x18) = iVar7;
    FUN_18007dd70(lVar16 + uVar15 * 0x18 + 8,&local_d8);
  }
  else {
    FUN_1800f0fc0(plVar13,&local_e0);
  }
LAB_1800eee2e:
  plVar14 = local_d0;
  if (local_d0 != (longlong *)0x0) {
    LOCK();
    plVar13 = local_d0 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_d0)(local_d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar14 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_d0 + 8))();
      }
    }
  }
  iVar7 = _Mtx_unlock(local_88);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return lVar18;
}

