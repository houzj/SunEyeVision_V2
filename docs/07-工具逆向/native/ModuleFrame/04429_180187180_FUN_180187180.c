
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180187326) */

uint * FUN_180187180(longlong param_1,uint *param_2,char *param_3,undefined8 param_4,int param_5)

{
  code *pcVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  longlong lVar5;
  char *pcVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  uint *puVar9;
  void *pvVar10;
  char *pcVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined1 auStack_e8 [32];
  longlong local_c8;
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  ulonglong local_a8;
  ulonglong local_a0;
  char local_98;
  undefined7 uStack_97;
  ulonglong local_88;
  ulonglong local_80;
  uint local_78;
  uint uStack_74;
  uint uStack_70;
  uint uStack_6c;
  ulonglong local_60;
  ulonglong local_58;
  
  local_c0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  *(undefined8 *)(param_1 + 0x88) = 0;
  puVar3 = (undefined8 *)(param_1 + 0xb0);
  *(undefined8 *)(param_1 + 0xc0) = 0;
  if (0xf < *(ulonglong *)(param_1 + 200)) {
    puVar3 = (undefined8 *)*puVar3;
  }
  *(undefined1 *)puVar3 = 0;
  local_c8 = param_1;
  if (*(longlong *)(param_3 + 0x10) != 0) {
    pcVar11 = param_3;
    if (0xf < *(ulonglong *)(param_3 + 0x18)) {
      pcVar11 = *(char **)param_3;
    }
    if (*pcVar11 == '.') {
      uVar4 = FUN_18008d0b0(param_3,&local_78,1);
      FUN_180183b40(param_1,param_2,uVar4);
      if (local_60 < 0x10) {
        return param_2;
      }
      pvVar10 = (void *)CONCAT44(uStack_74,local_78);
      goto LAB_180187647;
    }
  }
  lVar5 = FUN_180191bf0(param_3,0x2e,0);
  local_80 = 0xf;
  local_88 = 0;
  local_98 = '\0';
  if (lVar5 == -1) {
    if (&local_98 != param_3) {
      FUN_180006470(&local_98,param_3,0,0xffffffffffffffff);
    }
  }
  else {
    pcVar11 = (char *)FUN_18008d0b0(param_3,&local_78,0,lVar5);
    if (&local_98 != pcVar11) {
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      local_80 = 0xf;
      local_88 = 0;
      local_98 = '\0';
      FUN_18001f540(&local_98,pcVar11);
    }
    if (0xf < local_60) {
      operator_delete((void *)CONCAT44(uStack_74,local_78));
    }
  }
  local_a0 = 0xf;
  local_a8 = 0;
  local_b8 = 0;
  FUN_180006470(&local_b8,param_4,0,0xffffffffffffffff);
  while (uVar13 = local_a0, uVar2 = local_a8, local_a8 != 0) {
    puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
    puVar8 = &local_b8;
    if (0xf < local_a0) {
      puVar8 = puVar7;
    }
    for (pcVar11 = puVar8 + (local_a8 - 1); *pcVar11 != '.'; pcVar11 = pcVar11 + -1) {
      pcVar6 = (char *)FUN_180006450(&local_b8);
      if (pcVar11 == pcVar6) goto LAB_180187608;
    }
    puVar8 = &local_b8;
    if (0xf < uVar13) {
      puVar8 = puVar7;
    }
    uVar12 = (longlong)pcVar11 - (longlong)puVar8;
    if (uVar12 == 0xffffffffffffffff) break;
    if (uVar2 < uVar12) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      puVar9 = (uint *)(*pcVar1)();
      return puVar9;
    }
    puVar8 = &local_b8;
    if (0xf < uVar13) {
      puVar8 = puVar7;
    }
    local_a8 = uVar12;
    puVar8[uVar12] = 0;
    uVar2 = local_a8;
    if (-local_a8 - 1 < 2) {
      std::_Xlength_error("string too long");
      pcVar1 = (code *)swi(3);
      puVar9 = (uint *)(*pcVar1)();
      return puVar9;
    }
    uVar13 = local_a8 + 1;
    if (uVar13 == 0xffffffffffffffff) {
      std::_Xlength_error("string too long");
      pcVar1 = (code *)swi(3);
      puVar9 = (uint *)(*pcVar1)();
      return puVar9;
    }
    if (local_a0 < uVar13) {
      FUN_180006770(&local_b8,uVar13,local_a8);
LAB_1801873ea:
      if (uVar13 != 0) goto LAB_1801873f7;
    }
    else {
      if (uVar13 == 0) {
        puVar7 = &local_b8;
        if (0xf < local_a0) {
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
        }
        local_a8 = uVar13;
        *puVar7 = 0;
        goto LAB_1801873ea;
      }
LAB_1801873f7:
      puVar7 = &local_b8;
      if (0xf < local_a0) {
        puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
      }
      puVar7[local_a8] = 0x2e;
      puVar7 = &local_b8;
      if (0xf < local_a0) {
        puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
      }
      local_a8 = uVar13;
      puVar7[uVar13] = 0;
    }
    uVar13 = 0xffffffffffffffff;
    if (local_88 != 0xffffffffffffffff) {
      uVar13 = local_88;
    }
    if (-local_a8 - 1 <= uVar13) {
      std::_Xlength_error("string too long");
      pcVar1 = (code *)swi(3);
      puVar9 = (uint *)(*pcVar1)();
      return puVar9;
    }
    if (uVar13 != 0) {
      uVar12 = uVar13 + local_a8;
      if (uVar12 == 0xffffffffffffffff) {
        std::_Xlength_error("string too long");
        pcVar1 = (code *)swi(3);
        puVar9 = (uint *)(*pcVar1)();
        return puVar9;
      }
      if (local_a0 < uVar12) {
        FUN_180006770(&local_b8,uVar12,local_a8);
LAB_180187487:
        if (uVar12 == 0) goto LAB_1801874e1;
      }
      else if (uVar12 == 0) {
        puVar7 = &local_b8;
        if (0xf < local_a0) {
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
        }
        local_a8 = uVar12;
        *puVar7 = 0;
        goto LAB_180187487;
      }
      pcVar11 = &local_98;
      if (0xf < local_80) {
        pcVar11 = (char *)CONCAT71(uStack_97,local_98);
      }
      puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
      puVar8 = &local_b8;
      if (0xf < local_a0) {
        puVar8 = puVar7;
      }
      if (uVar13 != 0) {
        memcpy(puVar8 + local_a8,pcVar11,uVar13);
        puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
      }
      puVar8 = &local_b8;
      if (0xf < local_a0) {
        puVar8 = puVar7;
      }
      local_a8 = uVar12;
      puVar8[uVar12] = 0;
    }
LAB_1801874e1:
    lVar5 = local_c8;
    FUN_180183b40(local_c8,&local_78,&local_b8);
    if (local_78 != 0) {
      if (local_88 < *(ulonglong *)(param_3 + 0x10)) {
        if ((local_78 < 9) && ((0x152U >> (local_78 & 0x1f) & 1) != 0)) {
          FUN_18001f7a0(&local_b8,param_3,local_88,*(longlong *)(param_3 + 0x10) - local_88);
          puVar9 = (uint *)FUN_180183b40(lVar5,&local_78,&local_b8);
          local_78 = *puVar9;
          uStack_74 = puVar9[1];
          uStack_70 = puVar9[2];
          uStack_6c = puVar9[3];
          if ((local_78 == 0) && (puVar7 = (undefined1 *)(lVar5 + 0xb0), puVar7 != &local_b8)) {
            FUN_180006470(puVar7,&local_b8,0,0xffffffffffffffff);
          }
LAB_1801875bb:
          *param_2 = local_78;
          param_2[1] = uStack_74;
          param_2[2] = uStack_70;
          param_2[3] = uStack_6c;
          goto LAB_180187618;
        }
      }
      else if (((param_5 != 1) || (local_78 == 1)) || (local_78 == 4)) goto LAB_1801875bb;
    }
    if (local_a8 < uVar2) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      puVar9 = (uint *)(*pcVar1)();
      return puVar9;
    }
    local_a8 = uVar2;
    puVar7 = &local_b8;
    if (0xf < local_a0) {
      puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
    }
    puVar7[uVar2] = 0;
  }
LAB_180187608:
  FUN_180183b40(local_c8,param_2,param_3);
LAB_180187618:
  if (0xf < local_a0) {
    operator_delete((void *)CONCAT71(uStack_b7,local_b8));
  }
  local_a0 = 0xf;
  local_a8 = 0;
  local_b8 = 0;
  if (local_80 < 0x10) {
    return param_2;
  }
  pvVar10 = (void *)CONCAT71(uStack_97,local_98);
LAB_180187647:
  operator_delete(pvVar10);
  return param_2;
}

