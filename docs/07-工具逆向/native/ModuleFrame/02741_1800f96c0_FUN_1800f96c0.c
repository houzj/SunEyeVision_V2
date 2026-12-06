
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800f96c0(longlong param_1,undefined8 param_2,char *param_3,longlong *param_4,
                       size_t param_5,undefined8 *param_6)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  ulonglong uVar4;
  size_t *psVar5;
  longlong lVar6;
  code *pcVar7;
  char cVar8;
  uint uVar9;
  DWORD DVar10;
  uint uVar11;
  undefined8 **ppuVar12;
  undefined8 uVar13;
  longlong lVar14;
  ulonglong uVar15;
  undefined8 *puVar16;
  undefined1 *_Buf1;
  undefined1 *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  undefined8 *******pppppppuVar20;
  longlong *plVar21;
  ulonglong _Size;
  ulonglong uVar22;
  ulonglong uVar23;
  undefined1 auStack_188 [32];
  longlong local_168;
  ulonglong local_160;
  ulonglong local_158;
  undefined8 ******local_150;
  undefined4 local_148;
  undefined8 *local_138;
  longlong *plStack_130;
  undefined8 *local_128;
  longlong *local_120;
  undefined8 *local_118;
  longlong *plStack_110;
  longlong local_108;
  undefined8 *local_100;
  longlong *local_f8;
  undefined8 *local_f0;
  undefined8 local_e8;
  undefined1 local_e0 [8];
  longlong *local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  ulonglong local_c0;
  ulonglong local_b8;
  undefined8 ******local_b0 [3];
  ulonglong local_98;
  char local_88 [64];
  ulonglong local_48;
  
  local_e8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_188;
  local_f0 = param_6;
  if (((*param_4 == 0) || (param_6 == (undefined8 *)0x0)) || (param_5 == 0)) {
    return 0xe0000001;
  }
  uVar23 = 0;
  local_138 = (undefined8 *)0x0;
  plStack_130 = (longlong *)0x0;
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  uVar11 = 0;
  uVar15 = uVar23;
  if (*param_3 != '\0') {
    uVar15 = 0xffffffffffffffff;
    do {
      uVar15 = uVar15 + 1;
    } while (param_3[uVar15] != '\0');
  }
  local_108 = param_1;
  local_f8 = param_4;
  FUN_180006300(&local_d0,param_3,uVar15);
  uVar4 = local_b8;
  uVar15 = local_c0;
  local_128 = *(undefined8 **)(param_1 + 0x108);
  cVar8 = *(char *)((longlong)local_128[1] + 0x19);
  plVar1 = (longlong *)(param_1 + 0x108);
  puVar19 = local_128;
  puVar18 = (undefined8 *)local_128[1];
  while (local_120 = plVar1, cVar8 == '\0') {
    puVar16 = puVar18 + 4;
    puVar17 = &local_d0;
    if (0xf < uVar4) {
      puVar17 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
    }
    uVar22 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    _Size = uVar15;
    if (uVar22 < uVar15) {
      _Size = uVar22;
    }
    uVar9 = uVar11;
    if (_Size != 0) {
      uVar9 = memcmp(puVar16,puVar17,_Size);
    }
    if (uVar9 == 0) {
      if (uVar22 < uVar15) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar22 != uVar15);
      }
    }
    if ((int)uVar9 < 0) {
      puVar16 = (undefined8 *)puVar18[2];
      puVar18 = puVar19;
    }
    else {
      puVar16 = (undefined8 *)*puVar18;
    }
    plVar1 = local_120;
    puVar19 = puVar18;
    puVar18 = puVar16;
    cVar8 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puVar19 == local_128) {
LAB_1800f9871:
    local_120 = (longlong *)&local_d0;
    local_168 = FUN_1800fa5e0(plVar1);
    FUN_1800fa680(plVar1,&local_100,puVar19,local_168 + 0x20);
    puVar17 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
    puVar19 = local_100;
  }
  else {
    puVar18 = puVar19 + 4;
    uVar4 = puVar19[6];
    if (0xf < (ulonglong)puVar19[7]) {
      puVar18 = (undefined8 *)*puVar18;
    }
    puVar17 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
    _Buf1 = &local_d0;
    if (0xf < local_b8) {
      _Buf1 = puVar17;
    }
    uVar22 = uVar4;
    if (uVar15 < uVar4) {
      uVar22 = uVar15;
    }
    if (uVar22 != 0) {
      uVar11 = memcmp(_Buf1,puVar18,uVar22);
    }
    if (uVar11 == 0) {
      if (uVar15 < uVar4) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar15 != uVar4);
      }
    }
    if ((int)uVar11 < 0) goto LAB_1800f9871;
  }
  plVar1 = puVar19 + 8;
  if (0xf < local_b8) {
    operator_delete(puVar17);
  }
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  local_128 = (undefined8 *)puVar19[9];
  if (local_128 < (ulonglong)(longlong)*(int *)(local_108 + 0x100)) {
    plStack_130 = (longlong *)0x0;
    local_138 = (undefined8 *)0x0;
LAB_1800f99ab:
    FUN_18008fa00(local_b0);
    ppuVar12 = (undefined8 **)FUN_1800fa0a0(local_e0);
    local_118 = (undefined8 *)0x0;
    plStack_110 = (longlong *)0x0;
    if (&local_118 != ppuVar12) {
      plStack_110 = ppuVar12[1];
      ppuVar12[1] = (undefined8 *)0x0;
      local_118 = *ppuVar12;
      *ppuVar12 = (undefined8 *)0x0;
    }
    local_138 = local_118;
    plStack_130 = plStack_110;
    if (local_d8 != (longlong *)0x0) {
      LOCK();
      plVar21 = local_d8 + 1;
      *(int *)plVar21 = (int)*plVar21 + -1;
      UNLOCK();
      if ((int)*plVar21 == 0) {
        (**(code **)*local_d8)(local_d8);
        LOCK();
        piVar3 = (int *)((longlong)local_d8 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*local_d8 + 8))(local_d8);
        }
      }
    }
    puVar16 = local_118;
    plVar21 = plStack_130;
    puVar18 = local_138;
    if (local_118 == (undefined8 *)0x0) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar13 = FUN_18001db50();
        local_168 = CONCAT44(local_168._4_4_,0x701);
        FUN_180015b40(uVar13,4,"[%s@%d] Alloc memory fail",
                      "CSingleModuleRst::SaveImageAsSharedMemory");
      }
      if (0xf < local_98) {
        operator_delete(local_b0[0]);
      }
      uVar23 = 0xe0000003;
      goto LAB_1800f9be3;
    }
    pppppppuVar20 = local_b0;
    if (0xf < local_98) {
      pppppppuVar20 = (undefined8 *******)local_b0[0];
    }
    DVar10 = GetCurrentProcessId();
    local_148 = SUB84(local_128,0);
    local_158 = CONCAT44(local_158._4_4_,DVar10);
    local_160 = local_160 & 0xffffffff00000000;
    local_168 = CONCAT44(local_168._4_4_,*(undefined4 *)(local_108 + 0x104));
    local_150 = pppppppuVar20;
    _snprintf_s(local_88,0x40,0xffffffffffffffff,"{%d-%d-%d-%s-%d}");
    if (local_88 == (char *)0x0) {
      uVar23 = 0xe0000001;
    }
    else {
      uVar11 = FUN_1800f9180(local_88,param_5,&local_138);
      uVar23 = (ulonglong)uVar11;
      if (uVar11 == 0) {
        *(int *)(puVar16 + 7) = (int)local_128;
        if (0xf < local_98) {
          operator_delete(local_b0[0]);
        }
        goto LAB_1800f9b4c;
      }
    }
    if (0xf < local_98) {
      operator_delete(local_b0[0]);
    }
  }
  else {
    plVar21 = *(longlong **)(*(longlong *)*plVar1 + 0x18);
    puVar18 = *(undefined8 **)(*(longlong *)*plVar1 + 0x10);
    if (plVar21 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar21 + 1) = (int)plVar21[1] + 1;
      UNLOCK();
    }
    local_138 = puVar18;
    plStack_130 = plVar21;
    FUN_1800fa000(plVar1);
    if ((ulonglong)puVar18[5] < param_5 + 0x80) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar13 = FUN_18001db50();
        local_160 = puVar18[5];
        local_168 = CONCAT44(local_168._4_4_,0x6f5);
        local_158 = param_5 + 0x80;
        FUN_180015b40(uVar13,4,"[%s@%d] Realloc shared memory, %llu -> %llu",
                      "CSingleModuleRst::SaveImageAsSharedMemory");
      }
      local_128 = (undefined8 *)(ulonglong)*(uint *)(puVar18 + 7);
      plStack_130 = (longlong *)0x0;
      local_138 = (undefined8 *)0x0;
      if (plVar21 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar21 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar21)(plVar21);
          LOCK();
          piVar3 = (int *)((longlong)plVar21 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*plVar21 + 8))(plVar21);
          }
        }
      }
      goto LAB_1800f99ab;
    }
LAB_1800f9b4c:
    plVar2 = local_f8;
    memcpy((void *)(puVar18[6] + 0x80),(void *)*local_f8,param_5);
    psVar5 = (size_t *)puVar18[6];
    *psVar5 = param_5;
    *(undefined1 *)(psVar5 + 1) = 0;
    *(undefined2 *)((longlong)psVar5 + 0xe) = 0x80;
    *plVar2 = puVar18[6] + 0x80;
    if (0xf < (ulonglong)puVar18[3]) {
      puVar18 = (undefined8 *)*puVar18;
    }
    *local_f0 = puVar18;
    lVar6 = *plVar1;
    lVar14 = FUN_18001f260(0x80,lVar6,*(undefined8 *)(lVar6 + 8),&local_138);
    if (puVar19[9] == 0x7fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      pcVar7 = (code *)swi(3);
      uVar15 = (*pcVar7)();
      return uVar15;
    }
    puVar19[9] = puVar19[9] + 1;
    *(longlong *)(lVar6 + 8) = lVar14;
    **(longlong **)(lVar14 + 8) = lVar14;
  }
LAB_1800f9be3:
  plVar1 = plStack_130;
  if (plVar21 != (longlong *)0x0) {
    LOCK();
    plVar21 = plVar21 + 1;
    *(int *)plVar21 = (int)*plVar21 + -1;
    UNLOCK();
    if ((int)*plVar21 == 0) {
      (**(code **)*plStack_130)(plStack_130);
      LOCK();
      piVar3 = (int *)((longlong)plVar1 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_130 + 8))();
      }
    }
  }
  return uVar23;
}

