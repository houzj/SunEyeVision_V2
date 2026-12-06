
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d0310(undefined8 param_1,longlong param_2,longlong *param_3)

{
  undefined4 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  longlong lStack_a8;
  longlong lStack_a0;
  longlong lStack_98;
  longlong lStack_90;
  longlong lStack_88;
  undefined8 uStack_80;
  char acStack_78 [64];
  ulonglong uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (param_2 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_b8 = 0x1137;
      FUN_18057a4b0(uVar7,4,&UNK_1807d3528,&UNK_1807d3ef8);
    }
  }
  else if (param_3[1] != 0) {
    lStack_a8 = FUN_180746068(0x90,0x180878bb9);
    if (lStack_a8 == 0) {
      lVar8 = 0;
    }
    else {
      lVar8 = FUN_1806ac7e0(lStack_a8,&UNK_1807d3ee0);
    }
    lStack_a0 = lVar8;
    if (lVar8 == 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar7 = FUN_18057a310();
        uStack_b8 = 0x1142;
        FUN_18057a4b0(uVar7,4,&UNK_1807d3ea0,&UNK_1807d3ef8);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar8);
      puVar2 = (undefined8 *)*param_3;
      puVar12 = (undefined8 *)*puVar2;
      while (puVar12 != puVar2) {
        lStack_a8 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_a8 == 0) {
          lVar9 = 0;
        }
        else {
          lVar9 = FUN_1806ac7e0(lStack_a8,&UNK_1807d3e98);
        }
        lStack_90 = lVar9;
        if (lVar9 == 0) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar7 = FUN_18057a310();
            uStack_b8 = 0x114f;
            FUN_18057a4b0(uVar7,4,&UNK_1807d3fc0,&UNK_1807d3ef8);
          }
          break;
        }
        FUN_1806ac560(lVar8,lVar9);
        FUN_1806aca10(lVar9,&UNK_1807d1d64);
        puVar3 = (undefined8 *)puVar12[5];
        for (puVar4 = (undefined8 *)*puVar3; puVar4 != puVar3; puVar4 = (undefined8 *)*puVar4) {
          lStack_a8 = FUN_180746068(0x90,0x180878bb9);
          if (lStack_a8 == 0) {
            lVar8 = 0;
          }
          else {
            lVar8 = FUN_1806ac7e0(lStack_a8,&UNK_1807d3fa8);
          }
          lStack_98 = lVar8;
          if (lVar8 == 0) {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar7 = FUN_18057a310();
              uStack_b8 = 0x115b;
              FUN_18057a4b0(uVar7,4,&UNK_1807d3f60,&UNK_1807d3ef8);
            }
            goto code_r0x0001805d0773;
          }
          if ((ulonglong)puVar4[5] < 0x10) {
            puVar11 = puVar4 + 2;
          }
          else {
            puVar11 = (undefined8 *)puVar4[2];
          }
          lVar10 = FUN_1806adcb0(lVar8 + 0x50,&UNK_1807d3b58);
          if (lVar10 != 0) {
            lVar13 = -1;
            do {
              lVar13 = lVar13 + 1;
            } while (*(char *)((longlong)puVar11 + lVar13) != '\0');
            FUN_1806aba90(lVar10 + 0x28,puVar11);
          }
          FUN_1806ac560(lVar9,lVar8);
          puVar11 = (undefined8 *)puVar4[6];
          for (puVar5 = (undefined8 *)*puVar11; puVar5 != puVar11; puVar5 = (undefined8 *)*puVar5) {
            lStack_a8 = FUN_180746068(0x90,0x180878bb9);
            lVar8 = 0;
            if (lStack_a8 != 0) {
              lVar8 = FUN_1806ac7e0(lStack_a8,&UNK_1807d2874);
            }
            lStack_88 = lVar8;
            if (lVar8 == 0) {
              cVar6 = FUN_18057a5b0(4);
              if (cVar6 != '\0') {
                uVar7 = FUN_18057a310();
                uStack_b8 = 0x1166;
                FUN_18057a4b0(uVar7,4,&UNK_1807d3f18,&UNK_1807d3ef8);
              }
              goto code_r0x0001805d0773;
            }
            uVar1 = *(undefined4 *)(puVar5 + 2);
            lStack_a8 = lVar8 + 0x50;
            lVar8 = FUN_1806adcb0(lStack_a8,&UNK_1807d1d64);
            if (lVar8 != 0) {
              FUN_1806ae680(acStack_78,0x40,&UNK_1807c90b0,uVar1);
              lVar9 = -1;
              do {
                lVar10 = lVar9 + 1;
                lVar9 = lVar9 + 1;
              } while (acStack_78[lVar10] != '\0');
              FUN_1806aba90(lVar8 + 0x28,acStack_78);
            }
            puVar14 = puVar5 + 3;
            if (0xf < (ulonglong)puVar5[6]) {
              puVar14 = (undefined8 *)*puVar14;
            }
            lVar8 = FUN_1806adcb0(lStack_a8,&UNK_1807d3b58);
            if (lVar8 != 0) {
              lVar9 = -1;
              do {
                lVar9 = lVar9 + 1;
              } while (*(char *)((longlong)puVar14 + lVar9) != '\0');
              FUN_1806aba90(lVar8 + 0x28,puVar14);
            }
            FUN_1806ac560(lStack_98,lStack_88);
            lVar9 = lStack_90;
          }
          lVar8 = lStack_a0;
        }
        if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
          puVar3 = (undefined8 *)puVar12[2];
          if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
            cVar6 = *(char *)((longlong)*puVar3 + 0x19);
            puVar12 = puVar3;
            puVar3 = (undefined8 *)*puVar3;
            while (cVar6 == '\0') {
              cVar6 = *(char *)((longlong)*puVar3 + 0x19);
              puVar12 = puVar3;
              puVar3 = (undefined8 *)*puVar3;
            }
          }
          else {
            cVar6 = *(char *)((longlong)puVar12[1] + 0x19);
            puVar4 = (undefined8 *)puVar12[1];
            puVar3 = puVar12;
            while ((puVar12 = puVar4, cVar6 == '\0' && (puVar3 == (undefined8 *)puVar12[2]))) {
              cVar6 = *(char *)((longlong)puVar12[1] + 0x19);
              puVar4 = (undefined8 *)puVar12[1];
              puVar3 = puVar12;
            }
          }
        }
      }
    }
  }
code_r0x0001805d0773:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

