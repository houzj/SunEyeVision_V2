
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c96f0(undefined8 param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  longlong *plVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  undefined2 *puVar10;
  longlong *plVar11;
  undefined1 *puVar12;
  undefined8 *puVar13;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  undefined *puStack_e8;
  undefined4 uStack_e0;
  undefined1 uStack_dc;
  undefined4 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  longlong *plStack_c0;
  longlong lStack_b8;
  undefined8 uStack_b0;
  undefined2 uStack_a8;
  undefined6 uStack_a6;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  char acStack_68 [64];
  ulonglong uStack_28;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  plStack_c0 = (longlong *)FUN_180746068(0x70,0x180878bb9);
  if (plStack_c0 == (longlong *)0x0) {
    plVar5 = (longlong *)0x0;
  }
  else {
    plVar5 = (longlong *)FUN_1806ace60(plStack_c0);
  }
  lVar9 = 0;
  plStack_c0 = plVar5;
  if (plVar5 == (longlong *)0x0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_f8 = 0x895;
      FUN_18057a4b0(uVar6,4,&UNK_1807d2f60,&UNK_1807d2f90);
    }
  }
  else {
    lStack_b8 = FUN_180746068(0x68,0x180878bb9);
    lVar7 = lVar9;
    if (lStack_b8 != 0) {
      lVar7 = FUN_1806ad600(lStack_b8);
    }
    if (lVar7 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_f8 = 0x8a0;
        FUN_18057a4b0(uVar6,4,&UNK_1807d2f30,&UNK_1807d2f90);
      }
    }
    else {
      FUN_1806ac560(plVar5,lVar7);
      lStack_b8 = FUN_180746068(0x90,0x180878bb9);
      lVar7 = lVar9;
      if (lStack_b8 != 0) {
        lVar7 = FUN_1806ac7e0(lStack_b8,&UNK_1807d23e4);
      }
      if (lVar7 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_f8 = 0x8aa;
          FUN_18057a4b0(uVar6,4,&UNK_1807d2f00,&UNK_1807d2f90);
        }
      }
      else {
        FUN_1806ac560(plVar5,lVar7);
        lStack_b8 = FUN_180746068(0x90,0x180878bb9);
        lVar8 = lVar9;
        if (lStack_b8 != 0) {
          lVar8 = FUN_1806ac7e0(lStack_b8,&UNK_1807d3020);
        }
        if (lVar8 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_f8 = 0x8b4;
            FUN_18057a4b0(uVar6,4,&UNK_1807d2ff0,&UNK_1807d2f90);
          }
        }
        else {
          FUN_1806ac560(lVar7,lVar8);
          lStack_b8 = FUN_180746068(0x90,0x180878bb9);
          if (lStack_b8 != 0) {
            lVar9 = FUN_1806ac7e0(lStack_b8,&UNK_1807d2658);
          }
          if (lVar9 == 0) {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar6 = FUN_18057a310();
              uStack_f8 = 0x8be;
              FUN_18057a4b0(uVar6,4,&UNK_1807d2fc0,&UNK_1807d2f90);
            }
          }
          else {
            FUN_1806ac560(lVar8,lVar9);
            uVar1 = *param_2;
            lVar9 = lVar9 + 0x50;
            lVar7 = FUN_1806adcb0(lVar9,&UNK_1807d2fb0);
            if (lVar7 != 0) {
              FUN_1806ae680(acStack_68,0x40,&UNK_1807c90b0,uVar1);
              lVar8 = -1;
              do {
                lVar2 = lVar8 + 1;
                lVar8 = lVar8 + 1;
              } while (acStack_68[lVar2] != '\0');
              FUN_1806aba90(lVar7 + 0x28,acStack_68);
            }
            plVar11 = (longlong *)(param_2 + 2);
            if (0xf < *(ulonglong *)(param_2 + 8)) {
              plVar11 = (longlong *)*plVar11;
            }
            FUN_1806ab400(&uStack_88,plVar11);
            puVar12 = &uStack_88;
            if (0xf < uStack_70) {
              puVar12 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
            }
            lVar7 = FUN_1806adcb0(lVar9,&UNK_1807d308c);
            if (lVar7 != 0) {
              lVar8 = -1;
              do {
                lVar8 = lVar8 + 1;
              } while (puVar12[lVar8] != '\0');
              FUN_1806aba90(lVar7 + 0x28,puVar12);
            }
            puVar13 = (undefined8 *)(param_2 + 10);
            if (0xf < *(ulonglong *)(param_2 + 0x10)) {
              puVar13 = (undefined8 *)*puVar13;
            }
            lVar7 = FUN_1806adcb0(lVar9,&UNK_1807d3080);
            if (lVar7 != 0) {
              lVar8 = -1;
              do {
                lVar8 = lVar8 + 1;
              } while (*(char *)((longlong)puVar13 + lVar8) != '\0');
              FUN_1806aba90(lVar7 + 0x28,puVar13);
            }
            uVar1 = param_2[1];
            lVar9 = FUN_1806adcb0(lVar9,&UNK_1807d3068);
            if (lVar9 != 0) {
              FUN_1806ae680(acStack_68,0x40,&UNK_1807c90b0,uVar1);
              lVar7 = -1;
              do {
                lVar8 = lVar7 + 1;
                lVar7 = lVar7 + 1;
              } while (acStack_68[lVar8] != '\0');
              FUN_1806aba90(lVar9 + 0x28,acStack_68);
            }
            puStack_e8 = &UNK_1807d43f8;
            uStack_e0 = 0;
            uStack_dc = 0;
            puStack_d8 = (undefined4 *)0x180879250;
            puStack_d0 = (undefined8 *)0x0;
            uVar6 = SUB168(ZEXT816(4) * ZEXT816(7),0);
            if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
              uVar6 = 0xffffffffffffffff;
            }
            puStack_d0 = (undefined8 *)func_0x000180745af4(uVar6);
            *puStack_d0 = 4;
            *(undefined1 *)((longlong)puStack_d0 + 0x14) = 0;
            puStack_d0[1] = 4;
            func_0x000180746604(puStack_d0 + 2,&UNK_1807d194c,*puStack_d0);
            puStack_c8 = (undefined8 *)0x0;
            uVar6 = SUB168(ZEXT816(4) * ZEXT816(7),0);
            if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
              uVar6 = 0xffffffffffffffff;
            }
            puStack_c8 = (undefined8 *)func_0x000180745af4(uVar6);
            *puStack_c8 = 1;
            *(undefined1 *)((longlong)puStack_c8 + 0x11) = 0;
            puStack_c8[1] = 1;
            func_0x000180746604(puStack_c8 + 2,&UNK_1807d1954,*puStack_c8);
            cVar3 = (**(code **)(*plVar5 + 0x80))(plVar5,&puStack_e8);
            if (cVar3 == '\0') {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                uVar6 = FUN_18057a310();
                uStack_f8 = 0x8d3;
                FUN_18057a4b0(uVar6,4,&UNK_1807d3038,&UNK_1807d2f90);
              }
              if (puStack_c8 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_d0 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_d8 != (undefined4 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              puStack_e8 = &UNK_1807d43a8;
              if (0xf < uStack_70) {
                __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
              }
              uStack_70 = 0xf;
              uStack_78 = 0;
              uStack_88 = 0;
            }
            else {
              uStack_90 = 7;
              uStack_98 = 0;
              uStack_a8 = 0;
              iVar4 = FUN_1805c95f0();
              if (iVar4 == 0) {
                puVar10 = &uStack_a8;
                if (7 < uStack_90) {
                  puVar10 = (undefined2 *)CONCAT62(uStack_a6,uStack_a8);
                }
                cVar3 = FUN_18058e250(puVar10,puStack_d8 + 4,*puStack_d8);
                if ((cVar3 == '\0') && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
                  uVar6 = FUN_18057a310();
                  uStack_f8 = 0x8ec;
                  FUN_18057a4b0(uVar6,4,&UNK_1807d30c0,&UNK_1807d2f90);
                }
              }
              else {
                cVar3 = FUN_18057a5b0(4);
                if (cVar3 != '\0') {
                  uVar6 = FUN_18057a310();
                  uStack_f8 = 0x8e5;
                  FUN_18057a4b0(uVar6,4,&UNK_1807d3100,&UNK_1807d2f90);
                }
              }
              if (7 < uStack_90) {
                __3_YAXPEAX_Z(CONCAT62(uStack_a6,uStack_a8));
              }
              uStack_90 = 7;
              uStack_98 = 0;
              uStack_a8 = 0;
              if (puStack_c8 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_d0 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_d8 != (undefined4 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              puStack_e8 = &UNK_1807d43a8;
              if (0xf < uStack_70) {
                __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
              }
            }
          }
        }
      }
    }
    (**(code **)*plVar5)(plVar5,1);
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_f8 = 0x8f6;
      FUN_18057a4b0(uVar6,2,&UNK_1807d3098,&UNK_1807d2f90);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_118);
  return;
}

