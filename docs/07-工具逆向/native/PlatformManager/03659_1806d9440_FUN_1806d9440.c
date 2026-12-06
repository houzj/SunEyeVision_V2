
/* WARNING: Removing unreachable block (ram,0x0001806d95e6) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d9440(longlong param_1,uint *param_2,char *param_3,undefined8 param_4,int param_5)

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
  char *pcVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined1 auStack_e8 [32];
  longlong lStack_c8;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  char cStack_98;
  undefined7 uStack_97;
  ulonglong uStack_88;
  ulonglong uStack_80;
  uint uStack_78;
  uint uStack_74;
  uint uStack_70;
  uint uStack_6c;
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  *(undefined8 *)(param_1 + 0x88) = 0;
  puVar3 = (undefined8 *)(param_1 + 0xb0);
  *(undefined8 *)(param_1 + 0xc0) = 0;
  if (0xf < *(ulonglong *)(param_1 + 200)) {
    puVar3 = (undefined8 *)*puVar3;
  }
  *(undefined1 *)puVar3 = 0;
  lStack_c8 = param_1;
  if (*(longlong *)(param_3 + 0x10) == 0) {
code_r0x0001806d94f9:
    lVar5 = FUN_1806e3790(param_3,0x2e,0);
    uStack_80 = 0xf;
    uStack_88 = 0;
    cStack_98 = '\0';
    if (lVar5 == -1) {
      if (&cStack_98 != param_3) {
        FUN_180577f30(&cStack_98,param_3,0,0xffffffffffffffff);
      }
    }
    else {
      pcVar10 = (char *)FUN_1805815f0(param_3,&uStack_78,0,lVar5);
      if (&cStack_98 != pcVar10) {
        if (0xf < uStack_80) {
          func_0x000180745cac(CONCAT71(uStack_97,cStack_98));
        }
        uStack_80 = 0xf;
        uStack_88 = 0;
        cStack_98 = '\0';
        FUN_180581c90(&cStack_98,pcVar10);
      }
      if (0xf < uStack_60) {
        func_0x000180745cac(CONCAT44(uStack_74,uStack_78));
      }
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577f30(&uStack_b8,param_4,0,0xffffffffffffffff);
    while (uVar12 = uStack_a0, uVar2 = uStack_a8, uStack_a8 != 0) {
      puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
      puVar8 = &uStack_b8;
      if (0xf < uStack_a0) {
        puVar8 = puVar7;
      }
      for (pcVar10 = puVar8 + (uStack_a8 - 1); *pcVar10 != '.'; pcVar10 = pcVar10 + -1) {
        pcVar6 = (char *)func_0x000180577f10(&uStack_b8);
        if (pcVar10 == pcVar6) goto code_r0x0001806d98c8;
      }
      puVar8 = &uStack_b8;
      if (0xf < uVar12) {
        puVar8 = puVar7;
      }
      uVar11 = (longlong)pcVar10 - (longlong)puVar8;
      if (uVar11 == 0xffffffffffffffff) break;
      if (uVar2 < uVar11) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      puVar8 = &uStack_b8;
      if (0xf < uVar12) {
        puVar8 = puVar7;
      }
      uStack_a8 = uVar11;
      puVar8[uVar11] = 0;
      uVar2 = uStack_a8;
      if (-uStack_a8 - 1 < 2) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uVar12 = uStack_a8 + 1;
      if (uVar12 == 0xffffffffffffffff) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      if (uStack_a0 < uVar12) {
        FUN_180578230(&uStack_b8,uVar12,uStack_a8);
code_r0x0001806d96aa:
        if (uVar12 != 0) goto code_r0x0001806d96b7;
      }
      else {
        if (uVar12 == 0) {
          puVar7 = &uStack_b8;
          if (0xf < uStack_a0) {
            puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
          }
          uStack_a8 = uVar12;
          *puVar7 = 0;
          goto code_r0x0001806d96aa;
        }
code_r0x0001806d96b7:
        puVar7 = &uStack_b8;
        if (0xf < uStack_a0) {
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        }
        puVar7[uStack_a8] = 0x2e;
        puVar7 = &uStack_b8;
        if (0xf < uStack_a0) {
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        }
        uStack_a8 = uVar12;
        puVar7[uVar12] = 0;
      }
      uVar12 = 0xffffffffffffffff;
      if (uStack_88 != 0xffffffffffffffff) {
        uVar12 = uStack_88;
      }
      if (-uStack_a8 - 1 <= uVar12) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      if (uVar12 != 0) {
        uVar11 = uVar12 + uStack_a8;
        if (uVar11 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        if (uStack_a0 < uVar11) {
          FUN_180578230(&uStack_b8,uVar11,uStack_a8);
code_r0x0001806d9747:
          if (uVar11 == 0) goto code_r0x0001806d97a1;
        }
        else if (uVar11 == 0) {
          puVar7 = &uStack_b8;
          if (0xf < uStack_a0) {
            puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
          }
          uStack_a8 = uVar11;
          *puVar7 = 0;
          goto code_r0x0001806d9747;
        }
        pcVar10 = &cStack_98;
        if (0xf < uStack_80) {
          pcVar10 = (char *)CONCAT71(uStack_97,cStack_98);
        }
        puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        puVar8 = &uStack_b8;
        if (0xf < uStack_a0) {
          puVar8 = puVar7;
        }
        if (uVar12 != 0) {
          func_0x000180746604(puVar8 + uStack_a8,pcVar10,uVar12);
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        }
        puVar8 = &uStack_b8;
        if (0xf < uStack_a0) {
          puVar8 = puVar7;
        }
        uStack_a8 = uVar11;
        puVar8[uVar11] = 0;
      }
code_r0x0001806d97a1:
      lVar5 = lStack_c8;
      FUN_1806d5e00(lStack_c8,&uStack_78,&uStack_b8);
      if (uStack_78 != 0) {
        if (uStack_88 < *(ulonglong *)(param_3 + 0x10)) {
          if ((uStack_78 < 9) && ((0x152U >> (uStack_78 & 0x1f) & 1) != 0)) {
            FUN_180581d00(&uStack_b8,param_3,uStack_88,*(longlong *)(param_3 + 0x10) - uStack_88);
            puVar9 = (uint *)FUN_1806d5e00(lVar5,&uStack_78,&uStack_b8);
            uStack_78 = *puVar9;
            uStack_74 = puVar9[1];
            uStack_70 = puVar9[2];
            uStack_6c = puVar9[3];
            if ((uStack_78 == 0) && (puVar7 = (undefined1 *)(lVar5 + 0xb0), puVar7 != &uStack_b8)) {
              FUN_180577f30(puVar7,&uStack_b8,0,0xffffffffffffffff);
            }
code_r0x0001806d987b:
            *param_2 = uStack_78;
            param_2[1] = uStack_74;
            param_2[2] = uStack_70;
            param_2[3] = uStack_6c;
            goto code_r0x0001806d98d8;
          }
        }
        else if (((param_5 != 1) || (uStack_78 == 1)) || (uStack_78 == 4))
        goto code_r0x0001806d987b;
      }
      if (uStack_a8 < uVar2) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uStack_a8 = uVar2;
      puVar7 = &uStack_b8;
      if (0xf < uStack_a0) {
        puVar7 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
      }
      puVar7[uVar2] = 0;
    }
code_r0x0001806d98c8:
    FUN_1806d5e00(lStack_c8,param_2,param_3);
code_r0x0001806d98d8:
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    if (uStack_80 < 0x10) goto code_r0x0001806d990c;
    uVar4 = CONCAT71(uStack_97,cStack_98);
  }
  else {
    pcVar10 = param_3;
    if (0xf < *(ulonglong *)(param_3 + 0x18)) {
      pcVar10 = *(char **)param_3;
    }
    if (*pcVar10 != '.') goto code_r0x0001806d94f9;
    uVar4 = FUN_1805815f0(param_3,&uStack_78,1);
    FUN_1806d5e00(param_1,param_2,uVar4);
    if (uStack_60 < 0x10) goto code_r0x0001806d990c;
    uVar4 = CONCAT44(uStack_74,uStack_78);
  }
  func_0x000180745cac(uVar4);
code_r0x0001806d990c:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_e8);
  return;
}

