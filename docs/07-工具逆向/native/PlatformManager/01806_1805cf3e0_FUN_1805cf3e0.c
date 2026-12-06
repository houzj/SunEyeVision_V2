
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cf3e0(undefined8 param_1,byte param_2,undefined4 param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined2 *puVar9;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  uint uStack_f0;
  undefined4 uStack_e8;
  undefined *puStack_d8;
  undefined4 uStack_d0;
  undefined1 uStack_cc;
  undefined4 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 *puStack_b8;
  longlong lStack_b0;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  undefined2 uStack_98;
  undefined6 uStack_96;
  undefined8 uStack_88;
  ulonglong uStack_80;
  char acStack_78 [64];
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  plStack_a8 = (longlong *)FUN_180746068(0x70,0x180878bb9);
  if (plStack_a8 == (longlong *)0x0) {
    plVar4 = (longlong *)0x0;
  }
  else {
    plVar4 = (longlong *)FUN_1806ace60(plStack_a8);
  }
  lVar8 = 0;
  plStack_a8 = plVar4;
  if (plVar4 == (longlong *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_f8 = 0xff7;
      FUN_18057a4b0(uVar5,4,&UNK_1807d3c40,&UNK_1807d3c58);
    }
  }
  else {
    lStack_b0 = FUN_180746068(0x68,0x180878bb9);
    lVar6 = lVar8;
    if (lStack_b0 != 0) {
      lVar6 = FUN_1806ad600(lStack_b0);
    }
    if (lVar6 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_f8 = 0x1002;
        FUN_18057a4b0(uVar5,4,&UNK_1807d3c28,&UNK_1807d3c58);
      }
    }
    else {
      FUN_1806ac560(plVar4,lVar6);
      lStack_b0 = FUN_180746068(0x90,0x180878bb9);
      lVar6 = lVar8;
      if (lStack_b0 != 0) {
        lVar6 = FUN_1806ac7e0(lStack_b0,&UNK_1807d23e4);
      }
      if (lVar6 == 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_f8 = 0x100c;
          FUN_18057a4b0(uVar5,4,&UNK_1807d3c08,&UNK_1807d3c58);
        }
      }
      else {
        FUN_1806ac560(plVar4,lVar6);
        lStack_b0 = FUN_180746068(0x90,0x180878bb9);
        lVar7 = lVar8;
        if (lStack_b0 != 0) {
          lVar7 = FUN_1806ac7e0(lStack_b0,&UNK_1807d3cd0);
        }
        if (lVar7 == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_f8 = 0x1016;
            FUN_18057a4b0(uVar5,4,&UNK_1807d3cb0,&UNK_1807d3c58);
          }
        }
        else {
          FUN_1806ac560(lVar6,lVar7);
          lStack_b0 = FUN_180746068(0x90,0x180878bb9);
          if (lStack_b0 != 0) {
            lVar8 = FUN_1806ac7e0(lStack_b0,&UNK_1807d2658);
          }
          if (lVar8 == 0) {
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar5 = FUN_18057a310();
              uStack_f8 = 0x1020;
              FUN_18057a4b0(uVar5,4,&UNK_1807d3c90,&UNK_1807d3c58);
            }
          }
          else {
            FUN_1806ac560(lVar7,lVar8);
            lVar6 = FUN_1806adcb0(lVar8 + 0x50,&UNK_1807d3c80);
            if (lVar6 != 0) {
              FUN_1806ae680(acStack_78,0x40,&UNK_1807c90b0,param_2 != 0);
              lVar7 = -1;
              do {
                lVar1 = lVar7 + 1;
                lVar7 = lVar7 + 1;
              } while (acStack_78[lVar1] != '\0');
              FUN_1806aba90(lVar6 + 0x28,acStack_78);
            }
            lVar8 = FUN_1806adcb0(lVar8 + 0x50,&UNK_1807d3d58);
            if (lVar8 != 0) {
              FUN_1806ae680(acStack_78,0x40,&UNK_1807c90b0,param_3);
              lVar6 = -1;
              do {
                lVar7 = lVar6 + 1;
                lVar6 = lVar6 + 1;
              } while (acStack_78[lVar7] != '\0');
              FUN_1806aba90(lVar8 + 0x28,acStack_78);
            }
            puStack_d8 = &UNK_1807d43f8;
            uStack_d0 = 0;
            uStack_cc = 0;
            puStack_c8 = (undefined4 *)0x180879250;
            puStack_c0 = (undefined8 *)0x0;
            uVar5 = SUB168(ZEXT816(4) * ZEXT816(7),0);
            if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
              uVar5 = 0xffffffffffffffff;
            }
            puStack_c0 = (undefined8 *)func_0x000180745af4(uVar5);
            *puStack_c0 = 4;
            *(undefined1 *)((longlong)puStack_c0 + 0x14) = 0;
            puStack_c0[1] = 4;
            func_0x000180746604(puStack_c0 + 2,&UNK_1807d194c,*puStack_c0);
            puStack_b8 = (undefined8 *)0x0;
            uVar5 = SUB168(ZEXT816(4) * ZEXT816(7),0);
            if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
              uVar5 = 0xffffffffffffffff;
            }
            puStack_b8 = (undefined8 *)func_0x000180745af4(uVar5);
            *puStack_b8 = 1;
            *(undefined1 *)((longlong)puStack_b8 + 0x11) = 0;
            puStack_b8[1] = 1;
            func_0x000180746604(puStack_b8 + 2,&UNK_1807d1954,*puStack_b8);
            cVar2 = (**(code **)(*plVar4 + 0x80))(plVar4,&puStack_d8);
            if (cVar2 == '\0') {
              cVar2 = FUN_18057a5b0(4);
              if (cVar2 != '\0') {
                uVar5 = FUN_18057a310();
                uStack_f8 = 0x102f;
                FUN_18057a4b0(uVar5,4,&UNK_1807d3d38,&UNK_1807d3c58);
              }
              if (puStack_b8 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_c0 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_c8 != (undefined4 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              puStack_d8 = &UNK_1807d43a8;
            }
            else {
              uStack_80 = 7;
              uStack_88 = 0;
              uStack_98 = 0;
              iVar3 = FUN_1805cf2e0();
              if (iVar3 == 0) {
                puVar9 = &uStack_98;
                if (7 < uStack_80) {
                  puVar9 = (undefined2 *)CONCAT62(uStack_96,uStack_98);
                }
                cVar2 = FUN_18058e250(puVar9,puStack_c8 + 4,*puStack_c8);
                if ((cVar2 == '\0') && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
                  uVar5 = FUN_18057a310();
                  uStack_f8 = 0x1048;
                  FUN_18057a4b0(uVar5,4,&UNK_1807d3df8,&UNK_1807d3c58);
                }
              }
              else {
                cVar2 = FUN_18057a5b0(4);
                if (cVar2 != '\0') {
                  uVar5 = FUN_18057a310();
                  uStack_f8 = 0x1041;
                  FUN_18057a4b0(uVar5,4,&UNK_1807d3ce8,&UNK_1807d3c58);
                }
              }
              if (7 < uStack_80) {
                __3_YAXPEAX_Z(CONCAT62(uStack_96,uStack_98));
              }
              uStack_80 = 7;
              uStack_88 = 0;
              uStack_98 = 0;
              if (puStack_b8 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_c0 != (undefined8 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
              if (puStack_c8 != (undefined4 *)0x180879250) {
                ___V_YAXPEAX_Z();
              }
            }
          }
        }
      }
    }
    (**(code **)*plVar4)(plVar4,1);
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_f0 = (uint)param_2;
      uStack_f8 = 0x1052;
      uStack_e8 = param_3;
      FUN_18057a4b0(uVar5,2,&UNK_1807d3db8,&UNK_1807d3c58);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

