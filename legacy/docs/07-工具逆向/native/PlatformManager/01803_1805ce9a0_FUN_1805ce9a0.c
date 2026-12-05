
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ce9a0(undefined8 param_1,longlong param_2,longlong *param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong lVar13;
  longlong *plVar14;
  undefined1 auStack_178 [32];
  undefined4 uStack_158;
  longlong lStack_148;
  undefined8 uStack_140;
  char acStack_138 [256];
  ulonglong uStack_38;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  if (param_2 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_158 = 0xf6a;
      FUN_18057a4b0(uVar5,4,&UNK_1807d3320,&UNK_1807d3b18);
    }
  }
  else if (param_3[1] != 0) {
    lStack_148 = FUN_180746068(0x90,0x180878bb9);
    if (lStack_148 == 0) {
      lVar6 = 0;
    }
    else {
      lVar6 = FUN_1806ac7e0(lStack_148,&UNK_1807d3b00);
    }
    if (lVar6 == 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_158 = 0xf77;
        FUN_18057a4b0(uVar5,4,&UNK_1807d3ae0,&UNK_1807d3b18);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar6);
      puVar1 = (undefined8 *)*param_3;
      puVar9 = (undefined8 *)*puVar1;
      while (puVar9 != puVar1) {
        lStack_148 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_148 == 0) {
          lVar7 = 0;
        }
        else {
          lVar7 = FUN_1806ac7e0(lStack_148,&UNK_1807d3b80);
        }
        if (lVar7 == 0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_158 = 0xf81;
            FUN_18057a4b0(uVar5,4,&UNK_1807d3b68,&UNK_1807d3b18);
          }
          break;
        }
        FUN_1806ac560(lVar6,lVar7);
        if ((ulonglong)puVar9[7] < 0x10) {
          puVar10 = puVar9 + 4;
        }
        else {
          puVar10 = (undefined8 *)puVar9[4];
        }
        lVar8 = FUN_1806adcb0(lVar7 + 0x50,&UNK_1807d3b58);
        if (lVar8 != 0) {
          lVar12 = -1;
          do {
            lVar12 = lVar12 + 1;
          } while (*(char *)((longlong)puVar10 + lVar12) != '\0');
          FUN_1806aba90(lVar8 + 0x28,puVar10);
        }
        acStack_138[0] = '\0';
        func_0x000180746610(acStack_138 + 1,0);
        plVar11 = *(longlong **)puVar9[8];
        if (plVar11 != (longlong *)puVar9[8]) {
          do {
            lStack_148 = FUN_180746068(0x90,0x180878bb9);
            if (lStack_148 == 0) {
              lVar8 = 0;
            }
            else {
              lVar8 = FUN_1806ac7e0(lStack_148,&UNK_1807d2874);
            }
            if (lVar8 == 0) {
              cVar4 = FUN_18057a5b0(4);
              if (cVar4 != '\0') {
                uVar5 = FUN_18057a310();
                uStack_158 = 0xf8e;
                FUN_18057a4b0(uVar5,4,&UNK_1807d3b40,&UNK_1807d3b18);
              }
              goto code_r0x0001805ced8f;
            }
            FUN_1806ac560(lVar7,lVar8);
            plVar14 = plVar11 + 3;
            if (0xf < (ulonglong)plVar11[6]) {
              plVar14 = (longlong *)*plVar14;
            }
            lVar8 = lVar8 + 0x50;
            lVar12 = FUN_1806adcb0(lVar8,&UNK_1807d3bf8);
            if (lVar12 != 0) {
              lVar13 = -1;
              do {
                lVar13 = lVar13 + 1;
              } while (*(char *)((longlong)plVar14 + lVar13) != '\0');
              FUN_1806aba90(lVar12 + 0x28,plVar14);
            }
            _snprintf(acStack_138,0xff,&UNK_1807c90b0,(int)plVar11[2]);
            lVar12 = FUN_1806adcb0(lVar8,&UNK_1807d1d64);
            if (lVar12 != 0) {
              lVar13 = -1;
              do {
                lVar2 = lVar13 + 1;
                lVar13 = lVar13 + 1;
              } while (acStack_138[lVar2] != '\0');
              FUN_1806aba90(lVar12 + 0x28,acStack_138);
            }
            _snprintf(acStack_138,0xff,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar11 + 0x14));
            lVar8 = FUN_1806adcb0(lVar8,&UNK_1807d1d14);
            if (lVar8 != 0) {
              lVar12 = -1;
              do {
                lVar13 = lVar12 + 1;
                lVar12 = lVar12 + 1;
              } while (acStack_138[lVar13] != '\0');
              FUN_1806aba90(lVar8 + 0x28,acStack_138);
            }
            plVar11 = (longlong *)*plVar11;
          } while (plVar11 != (longlong *)puVar9[8]);
        }
        if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
          puVar10 = (undefined8 *)puVar9[2];
          if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
            cVar4 = *(char *)((longlong)*puVar10 + 0x19);
            puVar9 = puVar10;
            puVar10 = (undefined8 *)*puVar10;
            while (cVar4 == '\0') {
              cVar4 = *(char *)((longlong)*puVar10 + 0x19);
              puVar9 = puVar10;
              puVar10 = (undefined8 *)*puVar10;
            }
          }
          else {
            cVar4 = *(char *)((longlong)puVar9[1] + 0x19);
            puVar3 = (undefined8 *)puVar9[1];
            puVar10 = puVar9;
            while ((puVar9 = puVar3, cVar4 == '\0' && (puVar10 == (undefined8 *)puVar9[2]))) {
              cVar4 = *(char *)((longlong)puVar9[1] + 0x19);
              puVar3 = (undefined8 *)puVar9[1];
              puVar10 = puVar9;
            }
          }
        }
      }
    }
  }
code_r0x0001805ced8f:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_178);
  return;
}

