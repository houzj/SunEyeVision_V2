
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d2b20(longlong param_1,undefined8 param_2,longlong *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  code *pcVar2;
  char cVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 **ppuVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined8 *puVar16;
  undefined1 auStack_108 [32];
  undefined8 *local_e8;
  undefined8 *local_e0;
  uint local_d8;
  undefined8 *local_d0;
  longlong local_c8;
  longlong *local_c0;
  undefined8 *local_b8;
  undefined8 *puStack_b0;
  undefined8 *local_a8;
  undefined8 local_a0;
  undefined8 *local_98;
  undefined8 local_90;
  undefined8 local_88;
  void *local_80;
  undefined8 uStack_78;
  undefined8 local_70;
  ulonglong local_68;
  void **local_60;
  ulonglong local_58;
  
  local_88 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_d0 = param_5;
  local_c8 = param_1;
  local_c0 = param_3;
  local_a0 = param_2;
  if ((((*(char *)(param_1 + 6) == '\0') || (*(int *)(param_4 + 0x40) != 3)) ||
      (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 9)) ||
     (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 10)) {
    puVar16 = (undefined8 *)0x0;
    if (*(int *)(param_4 + 0x40) == 3) {
      local_d8 = (**(code **)(*param_3 + 0x28))();
    }
    else {
      cVar3 = (**(code **)(*param_3 + 0x20))(param_3,param_2,param_4);
      local_d8 = (uint)(cVar3 != '\0');
    }
    local_b8 = (undefined8 *)0x0;
    puStack_b0 = (undefined8 *)0x0;
    local_a8 = (undefined8 *)0x0;
    cVar3 = FUN_180191e60(param_4);
    puVar12 = local_b8;
    if (cVar3 != '\0') {
      local_e0 = (undefined8 *)0x0;
      local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0xffffffff);
      lVar4 = (**(code **)(*param_3 + 0x288))(param_3,param_2,param_4,10);
      puVar10 = puVar16;
      puVar8 = puVar16;
      puVar12 = local_b8;
      if (*(longlong *)(lVar4 + 0x10) != 0) {
        puVar10 = (undefined8 *)(*(longlong *)(lVar4 + 0x10) + 8);
      }
      while( true ) {
        puVar14 = (undefined8 *)(*(longlong *)(lVar4 + 0x10) + 8);
        if (*(longlong *)(lVar4 + 0x10) == 0) {
          puVar14 = puVar16;
        }
        if (puVar10 == puVar14 + *(int *)(lVar4 + 8)) break;
        puVar14 = puVar12;
        if ((puVar10 < puStack_b0) && (puVar12 <= puVar10)) {
          if ((puStack_b0 == puVar8) && ((longlong)puVar8 - (longlong)puStack_b0 >> 3 == 0)) {
            lVar13 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
            if (lVar13 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            puVar14 = (undefined8 *)(lVar13 + 1);
            uVar11 = (longlong)puVar8 - (longlong)puVar12 >> 3;
            puVar8 = puVar16;
            if (uVar11 <= 0x1fffffffffffffff - (uVar11 >> 1)) {
              puVar8 = (undefined8 *)(uVar11 + (uVar11 >> 1));
            }
            if (puVar8 < puVar14) {
              puVar8 = puVar14;
            }
            FUN_1801d5ce0(&local_b8,puVar8);
            puVar8 = local_a8;
            puVar14 = local_b8;
          }
          if (puStack_b0 != (undefined8 *)0x0) {
            uVar7 = puVar14[(longlong)puVar10 - (longlong)puVar12 >> 3];
LAB_1801d2d90:
            *puStack_b0 = uVar7;
          }
        }
        else {
          if ((puStack_b0 == puVar8) && ((longlong)puVar8 - (longlong)puStack_b0 >> 3 == 0)) {
            lVar13 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
            if (lVar13 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            puVar14 = (undefined8 *)(lVar13 + 1);
            uVar11 = (longlong)puVar8 - (longlong)puVar12 >> 3;
            puVar12 = puVar16;
            if (uVar11 <= 0x1fffffffffffffff - (uVar11 >> 1)) {
              puVar12 = (undefined8 *)(uVar11 + (uVar11 >> 1));
            }
            if (puVar12 < puVar14) {
              puVar12 = puVar14;
            }
            FUN_1801d5ce0(&local_b8,puVar12);
            puVar8 = local_a8;
            puVar14 = local_b8;
          }
          if (puStack_b0 != (undefined8 *)0x0) {
            uVar7 = *puVar10;
            goto LAB_1801d2d90;
          }
        }
        puStack_b0 = puStack_b0 + 1;
        puVar10 = puVar10 + 1;
        puVar12 = puVar14;
      }
      param_3 = local_c0;
      param_5 = local_d0;
      if (puVar12 != puStack_b0) {
        lVar4 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
        local_68 = (lVar4 + 1) / 2;
        local_80 = (void *)0x0;
        uStack_78 = 0;
        local_70 = 0;
        local_60 = &local_80;
        local_e8 = (undefined8 *)*(undefined8 *)(*(longlong *)(param_4 + 0x68) + 0x30);
        FUN_1801cd260(puVar12,puStack_b0,lVar4,&local_80);
        param_3 = local_c0;
        param_5 = local_d0;
        if (local_80 != (void *)0x0) {
          operator_delete(local_80);
          param_3 = local_c0;
          param_5 = local_d0;
        }
      }
    }
    lVar4 = local_c8;
    puVar10 = puVar12;
    if (0 < (int)local_d8) {
      do {
        puVar10 = (undefined8 *)0xffffffff;
        if (*(int *)(param_4 + 0x40) == 3) {
          puVar10 = puVar16;
        }
        local_e8 = param_5;
        FUN_1801d3230(lVar4,local_a0,param_3,param_4);
        if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 10) {
          local_90 = *(undefined8 *)(lVar4 + 0x18);
          puVar8 = *(undefined8 **)(lVar4 + 0x20);
          cVar3 = *(char *)((longlong)puVar8[1] + 0x19);
          puVar14 = puVar8;
          puVar9 = (undefined8 *)puVar8[1];
          while (cVar3 == '\0') {
            if ((ulonglong)puVar9[4] < param_4) {
              puVar5 = (undefined8 *)puVar9[2];
              puVar9 = puVar14;
            }
            else {
              puVar5 = (undefined8 *)*puVar9;
            }
            puVar14 = puVar9;
            puVar9 = puVar5;
            cVar3 = *(char *)((longlong)puVar5 + 0x19);
          }
          if ((puVar14 == puVar8) || (param_4 < (ulonglong)puVar14[4])) {
            local_98 = puVar8;
            ppuVar6 = &local_98;
          }
          else {
            local_d0 = puVar14;
            ppuVar6 = &local_d0;
          }
          if (*ppuVar6 == puVar8) {
            puVar8 = &local_90;
          }
          else {
            puVar8 = *ppuVar6 + 5;
          }
          plVar1 = (longlong *)*puVar8;
          if (*(int *)(param_4 + 0x40) == 3) {
            cVar3 = FUN_180191e60(param_4);
            if (cVar3 == '\0') {
              uVar7 = (**(code **)(*param_3 + 0x198))(param_3,local_a0,param_4,puVar16);
            }
            else {
              uVar7 = *puVar12;
            }
          }
          else {
            uVar7 = (**(code **)(*param_3 + 0xd0))(param_3,local_a0,param_4,0);
          }
          local_e0 = (undefined8 *)CONCAT71(local_e0._1_7_,*(undefined1 *)(local_c8 + 4));
          local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,local_d8);
          puVar14 = (undefined8 *)(**(code **)(*plVar1 + 0x60))(plVar1,&local_80,uVar7,puVar10);
          puVar8 = puVar14 + 2;
          if (0xf < (ulonglong)puVar14[3]) {
            puVar14 = (undefined8 *)*puVar14;
          }
          FUN_1801d24c0(param_5,puVar14,*puVar8);
          if (0xf < local_68) {
            operator_delete(local_80);
          }
          FUN_18001f5e0(param_5 + 3,&DAT_18020cc30,2);
          FUN_1801d22f0(local_c8,uVar7,param_5);
          FUN_1801d2090(param_5);
          local_e0 = (undefined8 *)CONCAT71(local_e0._1_7_,*(undefined1 *)(local_c8 + 4));
          local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,local_d8);
          puVar8 = (undefined8 *)(**(code **)(*plVar1 + 0x68))(plVar1,&local_80,uVar7,puVar10);
          puVar10 = puVar8 + 2;
          if (0xf < (ulonglong)puVar8[3]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          FUN_1801d24c0(param_5,puVar8,*puVar10);
          param_3 = local_c0;
          lVar4 = local_c8;
          if (0xf < local_68) {
            operator_delete(local_80);
            param_3 = local_c0;
            lVar4 = local_c8;
          }
        }
        else {
          FUN_1801d24c0(param_5,&DAT_18022ff24,2);
          local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,(int)puVar10);
          local_e0 = param_5;
          FUN_1801d3350(lVar4,local_a0,param_3,param_4);
          if (*(char *)(lVar4 + 4) == '\0') {
            FUN_1801d24c0(param_5,&DAT_180229030,1);
          }
          else {
            FUN_1801d24c0(param_5,&DAT_18020cd84,1);
          }
        }
        uVar15 = (int)puVar16 + 1;
        puVar16 = (undefined8 *)(ulonglong)uVar15;
        puVar12 = puVar12 + 1;
        puVar10 = local_b8;
      } while ((int)uVar15 < (int)local_d8);
    }
    if (puVar10 != (undefined8 *)0x0) {
      operator_delete(puVar10);
    }
  }
  else {
    local_e8 = param_5;
    FUN_1801d3e40(param_1,param_2,param_3,param_4);
  }
  return;
}

