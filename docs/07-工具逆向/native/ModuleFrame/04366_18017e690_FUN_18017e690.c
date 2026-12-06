
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017e690(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined1 *puVar4;
  undefined8 uVar5;
  int iVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  uint uVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  undefined1 auStack_308 [32];
  undefined8 *local_2e8;
  undefined8 *local_2e0;
  undefined8 *local_2d8;
  undefined8 *local_2d0;
  undefined8 *local_2c8;
  undefined8 *local_2c0;
  undefined8 *local_2b8;
  undefined8 *local_2b0;
  longlong local_2a8;
  ulonglong local_2a0;
  undefined8 *local_298;
  ulonglong local_290;
  longlong local_288;
  longlong local_280;
  longlong local_278;
  undefined8 local_270;
  undefined1 local_268;
  undefined7 uStack_267;
  undefined8 local_258;
  ulonglong local_250;
  undefined1 local_248;
  undefined7 uStack_247;
  undefined8 local_238;
  ulonglong local_230;
  void *local_228 [3];
  ulonglong local_210;
  undefined8 local_208;
  undefined4 local_200;
  undefined8 local_1d8;
  undefined4 local_1d0;
  undefined8 local_1a8;
  undefined4 local_1a0;
  undefined8 local_178;
  undefined4 local_170;
  undefined8 local_148;
  undefined4 local_140;
  undefined8 local_118;
  undefined4 local_110;
  undefined8 local_e8;
  undefined4 local_e0;
  longlong local_b8;
  undefined4 local_b0;
  undefined8 local_88;
  undefined4 local_80;
  longlong local_58;
  undefined4 local_50;
  ulonglong local_28;
  
  local_270 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_308;
  uVar8 = 0;
  local_2a0 = local_2a0 & 0xffffffff00000000;
  local_288 = param_1;
  local_280 = param_3;
  local_278 = param_2;
  if (*(longlong *)(param_2 + 0x20) == 0) {
    uVar3 = FUN_1801c6f30();
    *(undefined8 *)(param_2 + 0x20) = uVar3;
  }
  if (0 < *(int *)(param_2 + 0x48)) {
    local_2a8 = 0;
    uVar7 = uVar8;
    do {
      FUN_18017e690(local_288,(longlong)(int)uVar7 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(local_280 + 0x60) + 8 + local_2a8));
      uVar9 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar9;
      local_2a8 = local_2a8 + 8;
    } while ((int)uVar9 < *(int *)(param_2 + 0x48));
  }
  local_2a0 = local_2a0 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x58)) {
    local_2a8 = 0;
    do {
      lVar10 = *(longlong *)(param_2 + 0x60) + local_2a8;
      local_298 = (undefined8 *)lVar10;
      if (*(longlong *)(lVar10 + 0x20) == 0) {
        uVar3 = FUN_1801c6e70();
        *(undefined8 *)(lVar10 + 0x20) = uVar3;
      }
      puVar12 = local_298;
      local_290 = local_290 & 0xffffffff00000000;
      uVar7 = uVar8;
      uVar11 = uVar8;
      if (0 < *(int *)(lVar10 + 0x2c)) {
        do {
          iVar6 = (int)uVar7;
          local_298 = (undefined8 *)(*(longlong *)((longlong)puVar12 + 0x30) + uVar11);
          if (*(longlong *)((longlong)local_298 + 0x20) == 0) {
            uVar3 = FUN_1801c6ea0();
            *(undefined8 *)((longlong)local_298 + 0x20) = uVar3;
            iVar6 = (int)local_290;
          }
          uVar9 = iVar6 + 1;
          local_290 = CONCAT44(local_290._4_4_,uVar9);
          uVar7 = (ulonglong)uVar9;
          param_2 = local_278;
          uVar11 = uVar11 + 0x28;
        } while ((int)uVar9 < *(int *)((longlong)puVar12 + 0x2c));
      }
      iVar6 = (int)local_2a0 + 1;
      local_2a0 = CONCAT44(local_2a0._4_4_,iVar6);
      local_2a8 = local_2a8 + 0x38;
    } while (iVar6 < *(int *)(param_2 + 0x58));
  }
  if (0 < *(int *)(param_2 + 0x2c)) {
    local_2a8 = 0;
    uVar7 = uVar8;
    do {
      FUN_18017d7b0(local_288,(longlong)(int)uVar7 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(local_280 + 0x30) + 8 + local_2a8));
      uVar9 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar9;
      local_2a8 = local_2a8 + 8;
    } while ((int)uVar9 < *(int *)(param_2 + 0x2c));
  }
  if (0 < *(int *)(param_2 + 0x78)) {
    local_2a8 = 0;
    uVar7 = uVar8;
    do {
      FUN_18017d7b0(local_288,(longlong)(int)uVar7 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(*(longlong *)(local_280 + 0x48) + 8 + local_2a8));
      uVar9 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar9;
      local_2a8 = local_2a8 + 8;
    } while ((int)uVar9 < *(int *)(param_2 + 0x78));
  }
  local_290 = local_290 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x2c)) {
    local_2a8 = 0;
    local_2a0 = 0xfffffffffffffff8;
    do {
      iVar6 = (int)uVar8;
      lVar10 = *(longlong *)(param_2 + 0x30);
      local_298 = *(undefined8 **)(lVar10 + 0x58 + local_2a8);
      if (local_298 != (undefined8 *)0x0) {
        if ((0 < *(int *)((longlong)local_298 + 0x1c)) &&
           (*(undefined8 **)(lVar10 + -0x38 + local_2a8) != local_298)) {
          plVar2 = (longlong *)*local_298;
          local_b8 = (longlong)plVar2;
          if (0xf < (ulonglong)plVar2[3]) {
            local_b8 = *plVar2;
          }
          local_b0 = (undefined4)plVar2[2];
          plVar2 = *(longlong **)(lVar10 + -0x90 + local_2a8);
          local_58 = (longlong)plVar2;
          if (0xf < (ulonglong)plVar2[3]) {
            local_58 = *plVar2;
          }
          local_50 = (undefined4)plVar2[2];
          local_88 = 0;
          local_80 = 0xffffffff;
          local_1a8 = 0;
          local_1a0 = 0xffffffff;
          local_e8 = 0;
          local_e0 = 0xffffffff;
          local_148 = 0;
          local_140 = 0xffffffff;
          local_208 = 0;
          local_200 = 0xffffffff;
          local_1d8 = 0;
          local_1d0 = 0xffffffff;
          local_178 = 0;
          local_170 = 0xffffffff;
          local_118 = 0;
          local_110 = 0xffffffff;
          local_2b0 = &local_88;
          local_2b8 = &local_1a8;
          local_2c0 = &local_e8;
          local_2c8 = &local_148;
          local_2d8 = &local_1d8;
          local_2e0 = &local_178;
          local_2e8 = &local_118;
          local_2d0 = &local_208;
          puVar4 = (undefined1 *)
                   FUN_1801d9b20(local_228,
                                 "Fields in the same oneof must be defined consecutively. \"$0\" cannot be defined before the completion of the \"$1\" oneof definition."
                                 ,&local_58,&local_b8);
          uVar3 = FUN_180108270(&local_248,*(undefined8 *)(param_2 + 8),&DAT_18021dc78);
          uVar3 = FUN_18016e480(&local_268,uVar3,
                                *(undefined8 *)(*(longlong *)(param_2 + 0x30) + -0x90 + local_2a8));
          local_2e8 = (undefined8 *)puVar4;
          FUN_180176450(local_288,uVar3,
                        *(undefined8 *)(*(longlong *)(local_280 + 0x30) + 8 + local_2a0),9);
          if (0xf < local_250) {
            operator_delete((void *)CONCAT71(uStack_267,local_268));
          }
          local_250 = 0xf;
          local_258 = 0;
          local_268 = 0;
          if (0xf < local_230) {
            operator_delete((void *)CONCAT71(uStack_247,local_248));
          }
          local_230 = 0xf;
          local_238 = 0;
          local_248 = 0;
          if (0xf < local_210) {
            operator_delete(local_228[0]);
          }
          iVar6 = (int)local_290;
        }
        piVar1 = (int *)(*(longlong *)(param_2 + 0x40) + 0x1c +
                        (longlong)
                        (int)(((longlong)local_298 - *(longlong *)(local_298[2] + 0x40)) / 0x30) *
                        0x30);
        *piVar1 = *piVar1 + 1;
      }
      uVar9 = iVar6 + 1;
      uVar8 = (ulonglong)uVar9;
      local_290 = CONCAT44(local_290._4_4_,uVar9);
      local_2a0 = local_2a0 + 8;
      local_2a8 = local_2a8 + 0x90;
    } while ((int)uVar9 < *(int *)(param_2 + 0x2c));
  }
  local_2a0 = local_2a0 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x38)) {
    local_2a8 = 0;
    local_290 = 0;
    do {
      puVar12 = (undefined8 *)(*(longlong *)(param_2 + 0x40) + local_290);
      local_298 = puVar12;
      if (*(int *)((longlong)puVar12 + 0x1c) == 0) {
        uVar3 = FUN_180108270(local_228,*(undefined8 *)(param_2 + 8),&DAT_18021dc78);
        uVar5 = FUN_18016e480(&local_248,uVar3,*puVar12);
        uVar3 = *(undefined8 *)(*(longlong *)(local_280 + 0xa8) + 8 + local_2a8);
        local_250 = 0xf;
        local_258 = 0;
        local_268 = 0;
        FUN_180006300(&local_268,"Oneof must have at least one field.",0x23);
        local_2e8 = (undefined8 *)&local_268;
        FUN_180176450(local_288,uVar5,uVar3,0);
        if (0xf < local_250) {
          operator_delete((void *)CONCAT71(uStack_267,local_268));
        }
        if (0xf < local_230) {
          operator_delete((void *)CONCAT71(uStack_247,local_248));
        }
        local_230 = 0xf;
        local_238 = 0;
        local_248 = 0;
        if (0xf < local_210) {
          operator_delete(local_228[0]);
        }
      }
      puVar12 = local_298;
      uVar3 = FUN_180177d50(*(undefined8 *)(local_288 + 8),*(int *)((longlong)local_298 + 0x1c) * 8)
      ;
      puVar12[4] = uVar3;
      *(undefined4 *)((longlong)puVar12 + 0x1c) = 0;
      if (puVar12[5] == 0) {
        uVar3 = FUN_1801c6f90();
        puVar12[5] = uVar3;
      }
      iVar6 = (int)local_2a0 + 1;
      local_2a0 = CONCAT44(local_2a0._4_4_,iVar6);
      local_290 = local_290 + 0x30;
      local_2a8 = local_2a8 + 8;
    } while (iVar6 < *(int *)(param_2 + 0x38));
  }
  uVar7 = 0;
  uVar8 = uVar7;
  if (0 < *(int *)(param_2 + 0x2c)) {
    do {
      lVar10 = *(longlong *)(*(longlong *)(param_2 + 0x30) + 0x58 + uVar8);
      if (lVar10 != 0) {
        lVar10 = (longlong)
                 (int)((lVar10 - *(longlong *)(*(longlong *)(lVar10 + 0x10) + 0x40)) / 0x30) * 0x30
                 + *(longlong *)(param_2 + 0x40);
        *(undefined4 *)(*(longlong *)(param_2 + 0x30) + 0x48 + uVar8) =
             *(undefined4 *)(lVar10 + 0x1c);
        *(longlong *)(*(longlong *)(lVar10 + 0x20) + (longlong)*(int *)(lVar10 + 0x1c) * 8) =
             (longlong)(int)uVar7 * 0x90 + *(longlong *)(param_2 + 0x30);
        *(int *)(lVar10 + 0x1c) = *(int *)(lVar10 + 0x1c) + 1;
      }
      uVar9 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar9;
      uVar8 = uVar8 + 0x90;
    } while ((int)uVar9 < *(int *)(param_2 + 0x2c));
  }
  return;
}

