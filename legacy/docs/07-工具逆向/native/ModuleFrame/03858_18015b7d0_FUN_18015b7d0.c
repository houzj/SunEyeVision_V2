
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018015b9c5) */
/* WARNING: Removing unreachable block (ram,0x00018015bcf3) */

ulonglong FUN_18015b7d0(undefined2 *param_1,short *param_2,undefined8 param_3,undefined8 param_4,
                       short *param_5)

{
  code *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  short *psVar8;
  undefined2 *puVar9;
  undefined2 *puVar10;
  undefined2 *puVar11;
  longlong lVar12;
  ulonglong uVar13;
  int iVar14;
  short *psVar15;
  ulonglong uVar16;
  undefined1 auStack_138 [48];
  undefined8 *local_108;
  undefined8 *puStack_100;
  undefined8 local_f8;
  undefined2 *local_f0;
  undefined2 local_e8 [8];
  undefined8 local_d8;
  undefined8 local_d0;
  undefined2 *local_c8;
  undefined8 local_c0;
  undefined2 local_b8;
  undefined6 uStack_b6;
  longlong local_a8;
  ulonglong local_a0;
  undefined2 local_98;
  undefined6 uStack_96;
  ulonglong local_88;
  ulonglong local_80;
  undefined2 local_78;
  undefined6 uStack_76;
  undefined8 local_68;
  ulonglong local_60;
  undefined2 local_58;
  undefined6 uStack_56;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_c0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  if ((param_2 == (short *)0x0) || (param_5 == (short *)0x0)) {
    uVar6 = 0xe0000001;
  }
  else {
    local_108 = (undefined8 *)0x0;
    puStack_100 = (undefined8 *)0x0;
    uVar13 = 0;
    local_f8 = 0;
    local_d0 = 7;
    local_d8 = 0;
    local_e8[0] = 0;
    if (*param_2 != 0) {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (param_2[lVar12] != 0);
    }
    local_f0 = param_1;
    FUN_18003f2e0(local_e8);
    uVar5 = FUN_18003dee0(local_e8,&local_108);
    puVar2 = puStack_100;
    uVar6 = (ulonglong)uVar5;
    if (uVar5 == 0) {
      if ((longlong)puStack_100 - (longlong)local_108 >> 5 == 0) {
        puVar3 = local_108;
        if (local_108 != (undefined8 *)0x0) {
          for (; puVar3 != puVar2; puVar3 = puVar3 + 4) {
            if (7 < (ulonglong)puVar3[3]) {
              operator_delete((void *)*puVar3);
            }
            puVar3[3] = 7;
            puVar3[2] = 0;
            *(undefined2 *)puVar3 = 0;
          }
          operator_delete(local_108);
        }
        uVar6 = 0x186ac;
      }
      else {
        uVar7 = FUN_18003f430(&local_78,param_5);
        cVar4 = FUN_18003d700(uVar7);
        if (cVar4 != '\0') {
          FUN_18003dbe0(param_5);
        }
        local_a0 = 7;
        local_a8 = 0;
        local_b8 = 0;
        if (*param_5 != 0) {
          lVar12 = -1;
          do {
            lVar12 = lVar12 + 1;
          } while (param_5[lVar12] != 0);
        }
        FUN_18003f2e0(&local_b8,param_5);
        uVar16 = local_a0;
        if (local_a8 != 0) {
          puVar9 = (undefined2 *)CONCAT62(uStack_b6,local_b8);
          puVar11 = &local_b8;
          if (7 < local_a0) {
            puVar11 = puVar9;
          }
          psVar15 = puVar11 + local_a8 + -1;
          while( true ) {
            lVar12 = 1;
            psVar8 = &DAT_18021da10;
            do {
              if (*psVar8 == *psVar15) {
                puVar11 = &local_b8;
                if (7 < uVar16) {
                  puVar11 = puVar9;
                }
                lVar12 = (longlong)psVar15 - (longlong)puVar11 >> 1;
                goto LAB_18015ba52;
              }
              psVar8 = psVar8 + 1;
              lVar12 = lVar12 + -1;
            } while (lVar12 != 0);
            psVar8 = (short *)FUN_18003ee00(&local_b8);
            if (psVar15 == psVar8) break;
            psVar15 = psVar15 + -1;
          }
        }
        lVar12 = -1;
LAB_18015ba52:
        puVar9 = (undefined2 *)FUN_18003ee80(&local_b8,&local_78,0,lVar12 + 1);
        if (&local_b8 != puVar9) {
          if (7 < local_a0) {
            operator_delete((void *)CONCAT62(uStack_b6,local_b8));
          }
          local_a0 = 7;
          local_a8 = 0;
          local_b8 = 0;
          FUN_18003ee10(&local_b8,puVar9);
        }
        if (7 < local_60) {
          operator_delete((void *)CONCAT62(uStack_76,local_78));
        }
        local_d0 = 7;
        local_d8 = 0;
        local_e8[0] = 0;
        FUN_18003efa0(local_e8,&local_b8,0,0xffffffffffffffff);
        cVar4 = FUN_18003d700(local_e8);
        if ((cVar4 == '\0') && (cVar4 = FUN_18015c960(&local_b8), cVar4 == '\0')) {
          if (7 < local_a0) {
            operator_delete((void *)CONCAT62(uStack_b6,local_b8));
          }
          puVar3 = puStack_100;
          local_a0 = 7;
          local_a8 = 0;
          local_b8 = 0;
          puVar2 = local_108;
          if (local_108 != (undefined8 *)0x0) {
            for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
              if (7 < (ulonglong)puVar2[3]) {
                operator_delete((void *)*puVar2);
              }
              puVar2[3] = 7;
              puVar2[2] = 0;
              *(undefined2 *)puVar2 = 0;
            }
            operator_delete(local_108);
          }
          uVar6 = 0xe0000204;
        }
        else {
          local_80 = 7;
          local_88 = 0;
          local_98 = 0;
          uVar16 = uVar13;
          if (*param_2 != 0) {
            uVar16 = 0xffffffffffffffff;
            do {
              uVar16 = uVar16 + 1;
            } while (param_2[uVar16] != 0);
          }
          FUN_18003f2e0(&local_98,param_2,uVar16);
          puVar9 = local_f0;
          if (local_88 <= local_88 - 1) {
            std::_Xout_of_range("invalid string position");
            pcVar1 = (code *)swi(3);
            uVar6 = (*pcVar1)();
            return uVar6;
          }
          puVar11 = (undefined2 *)CONCAT62(uStack_96,local_98);
          puVar10 = &local_98;
          if (7 < local_80) {
            puVar10 = puVar11;
          }
          if (puVar10[local_88 - 1] == 0x5c) {
            puVar9 = (undefined2 *)FUN_18003ee80(&local_98,&local_78,0);
            puVar11 = local_f0;
            if (local_f0 != puVar9) {
              FUN_1800790d0(local_f0,puVar9);
            }
            if (7 < local_60) {
              operator_delete((void *)CONCAT62(uStack_76,local_78));
            }
            lVar12 = FUN_18015d250(puVar11);
            puVar9 = puVar11;
          }
          else {
            if (local_f0 != &local_98) {
              FUN_18003efa0(local_f0,&local_98,0,0xffffffffffffffff);
              puVar11 = (undefined2 *)CONCAT62(uStack_96,local_98);
            }
            uVar16 = local_80;
            if (local_88 != 0) {
              puVar10 = &local_98;
              if (7 < local_80) {
                puVar10 = puVar11;
              }
              psVar15 = puVar10 + (local_88 - 1);
              while( true ) {
                lVar12 = 1;
                psVar8 = &DAT_18021da10;
                do {
                  if (*psVar8 == *psVar15) {
                    puVar10 = &local_98;
                    if (7 < uVar16) {
                      puVar10 = puVar11;
                    }
                    lVar12 = (longlong)psVar15 - (longlong)puVar10 >> 1;
                    goto LAB_18015bd62;
                  }
                  psVar8 = psVar8 + 1;
                  lVar12 = lVar12 + -1;
                } while (lVar12 != 0);
                psVar8 = (short *)FUN_18003ee00(&local_98);
                if (psVar15 == psVar8) break;
                psVar15 = psVar15 + -1;
              }
            }
            lVar12 = -1;
LAB_18015bd62:
            puVar11 = &local_98;
          }
          puVar11 = (undefined2 *)FUN_18003ee80(puVar11,&local_78,lVar12 + 1,0xffffffffffffffff);
          if (puVar9 + 0x10 != puVar11) {
            FUN_1800790d0(puVar9 + 0x10,puVar11);
          }
          if (7 < local_60) {
            operator_delete((void *)CONCAT62(uStack_76,local_78));
          }
          local_f0 = (undefined2 *)FUN_18015f020(param_5,0);
          if (local_f0 == (undefined2 *)0x0) {
            if (7 < local_80) {
              operator_delete((void *)CONCAT62(uStack_96,local_98));
            }
            local_80 = 7;
            local_88 = 0;
            local_98 = 0;
            if (7 < local_a0) {
              operator_delete((void *)CONCAT62(uStack_b6,local_b8));
            }
            puVar3 = puStack_100;
            local_a0 = 7;
            local_a8 = 0;
            local_b8 = 0;
            puVar2 = local_108;
            if (local_108 != (undefined8 *)0x0) {
              for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
                if (7 < (ulonglong)puVar2[3]) {
                  operator_delete((void *)*puVar2);
                }
                puVar2[3] = 7;
                puVar2[2] = 0;
                *(undefined2 *)puVar2 = 0;
              }
              operator_delete(local_108);
            }
            uVar6 = 0xe0000200;
          }
          else {
            while (iVar14 = (int)uVar13,
                  iVar14 < (int)((longlong)puStack_100 - (longlong)local_108 >> 5)) {
              local_40 = 7;
              local_48 = 0;
              local_58 = 0;
              local_d0 = 7;
              local_d8 = 0;
              local_e8[0] = 0;
              FUN_18003efa0(local_e8,local_108 + (longlong)iVar14 * 4,0,0xffffffffffffffff);
              FUN_18015c890(puVar9,local_e8,&local_58);
              local_c8 = local_e8;
              local_d0 = 7;
              local_d8 = 0;
              local_e8[0] = 0;
              FUN_18003efa0(local_e8,local_108 + (longlong)iVar14 * 4,0,0xffffffffffffffff);
              local_60 = 7;
              local_68 = 0;
              local_78 = 0;
              FUN_18003efa0(&local_78,&local_58,0,0xffffffffffffffff);
              uVar5 = FUN_18015cf10(&local_f0,&local_78);
              uVar6 = (ulonglong)uVar5;
              if (uVar5 != 0) {
                FUN_18003dbe0(param_5);
                if (7 < local_40) {
                  operator_delete((void *)CONCAT62(uStack_56,local_58));
                }
                break;
              }
              if (7 < local_40) {
                operator_delete((void *)CONCAT62(uStack_56,local_58));
              }
              uVar13 = (ulonglong)(iVar14 + 1);
            }
            FUN_18015e800(local_f0,0);
            if (7 < local_80) {
              operator_delete((void *)CONCAT62(uStack_96,local_98));
            }
            local_80 = 7;
            local_88 = 0;
            local_98 = 0;
            if (7 < local_a0) {
              operator_delete((void *)CONCAT62(uStack_b6,local_b8));
            }
            local_a0 = 7;
            local_a8 = 0;
            local_b8 = 0;
            FUN_1800dbe20(&local_108);
          }
        }
      }
    }
    else {
      puVar3 = local_108;
      if (local_108 != (undefined8 *)0x0) {
        for (; puVar3 != puVar2; puVar3 = puVar3 + 4) {
          if (7 < (ulonglong)puVar3[3]) {
            operator_delete((void *)*puVar3);
          }
          puVar3[3] = 7;
          puVar3[2] = 0;
          *(undefined2 *)puVar3 = 0;
        }
        operator_delete(local_108);
      }
    }
  }
  return uVar6;
}

