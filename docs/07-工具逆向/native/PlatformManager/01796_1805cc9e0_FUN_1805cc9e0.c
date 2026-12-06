
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cc9e0(undefined8 param_1,longlong param_2,longlong *param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong lVar9;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  longlong lStack_58;
  undefined8 uStack_50;
  char acStack_48 [32];
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_68 = 0xbf4;
      FUN_18057a4b0(uVar3,4,&UNK_1807d3410,&UNK_1807d3900);
    }
  }
  else {
    acStack_48[0] = '\0';
    acStack_48[1] = '\0';
    acStack_48[2] = '\0';
    acStack_48[3] = '\0';
    acStack_48[4] = '\0';
    acStack_48[5] = '\0';
    acStack_48[6] = '\0';
    acStack_48[7] = '\0';
    acStack_48[8] = '\0';
    acStack_48[9] = '\0';
    acStack_48[10] = '\0';
    acStack_48[0xb] = '\0';
    acStack_48[0xc] = '\0';
    acStack_48[0xd] = '\0';
    acStack_48[0xe] = '\0';
    acStack_48[0xf] = '\0';
    acStack_48[0x10] = '\0';
    acStack_48[0x11] = '\0';
    acStack_48[0x12] = '\0';
    acStack_48[0x13] = '\0';
    acStack_48[0x14] = '\0';
    acStack_48[0x15] = '\0';
    acStack_48[0x16] = '\0';
    acStack_48[0x17] = '\0';
    acStack_48[0x18] = '\0';
    acStack_48[0x19] = '\0';
    acStack_48[0x1a] = '\0';
    acStack_48[0x1b] = '\0';
    acStack_48[0x1c] = '\0';
    acStack_48[0x1d] = '\0';
    acStack_48[0x1e] = '\0';
    acStack_48[0x1f] = 0;
    lStack_58 = FUN_180746068(0x90,0x180878bb9);
    if (lStack_58 == 0) {
      lVar4 = 0;
    }
    else {
      lVar4 = FUN_1806ac7e0(lStack_58,&UNK_1807d38e8);
    }
    if (lVar4 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_68 = 0xbfd;
        FUN_18057a4b0(uVar3,4,&UNK_1807d3a00,&UNK_1807d3900);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar4);
      plVar7 = *(longlong **)*param_3;
      if (plVar7 != (longlong *)*param_3) {
        do {
          lStack_58 = FUN_180746068(0x90,0x180878bb9);
          if (lStack_58 == 0) {
            lVar5 = 0;
          }
          else {
            lVar5 = FUN_1806ac7e0(lStack_58,&UNK_1807d2874);
          }
          if (lVar5 == 0) {
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar3 = FUN_18057a310();
              uStack_68 = 0xc0b;
              FUN_18057a4b0(uVar3,4,&UNK_1807d39b0,&UNK_1807d3900);
            }
            break;
          }
          FUN_1806ac560(lVar4,lVar5);
          _snprintf(acStack_48,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar7 + 0x24));
          lVar5 = lVar5 + 0x50;
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d64);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar1 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_48[lVar1] != '\0');
            FUN_1806aba90(lVar6 + 0x28,acStack_48);
          }
          plVar8 = plVar7 + 5;
          if (0xf < (ulonglong)plVar7[8]) {
            plVar8 = (longlong *)*plVar8;
          }
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d1c);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (*(char *)((longlong)plVar8 + lVar9) != '\0');
            FUN_1806aba90(lVar6 + 0x28,plVar8);
          }
          _snprintf(acStack_48,0x1f,&UNK_1807c90b0,(int)plVar7[2]);
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d14);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar1 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_48[lVar1] != '\0');
            FUN_1806aba90(lVar6 + 0x28,acStack_48);
          }
          _snprintf(acStack_48,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar7 + 0x14));
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1da0);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar1 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_48[lVar1] != '\0');
            FUN_1806aba90(lVar6 + 0x28,acStack_48);
          }
          plVar8 = plVar7 + 0xd;
          if (0xf < (ulonglong)plVar7[0x10]) {
            plVar8 = (longlong *)*plVar8;
          }
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d90);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (*(char *)((longlong)plVar8 + lVar9) != '\0');
            FUN_1806aba90(lVar6 + 0x28,plVar8);
          }
          plVar8 = plVar7 + 0x11;
          if (0xf < (ulonglong)plVar7[0x14]) {
            plVar8 = (longlong *)*plVar8;
          }
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d80);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (*(char *)((longlong)plVar8 + lVar9) != '\0');
            FUN_1806aba90(lVar6 + 0x28,plVar8);
          }
          plVar8 = plVar7 + 9;
          if (0xf < (ulonglong)plVar7[0xc]) {
            plVar8 = (longlong *)*plVar8;
          }
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1d70);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (*(char *)((longlong)plVar8 + lVar9) != '\0');
            FUN_1806aba90(lVar6 + 0x28,plVar8);
          }
          _snprintf(acStack_48,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar7 + 0x1c));
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1e00);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar1 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_48[lVar1] != '\0');
            FUN_1806aba90(lVar6 + 0x28,acStack_48);
          }
          _snprintf(acStack_48,0x1f,&UNK_1807c90b0,(int)plVar7[4]);
          lVar6 = FUN_1806adcb0(lVar5,&UNK_1807d1df0);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar1 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_48[lVar1] != '\0');
            FUN_1806aba90(lVar6 + 0x28,acStack_48);
          }
          plVar8 = plVar7 + 0x15;
          if (0xf < (ulonglong)plVar7[0x18]) {
            plVar8 = (longlong *)*plVar8;
          }
          lVar5 = FUN_1806adcb0(lVar5,&UNK_1807d1de8);
          if (lVar5 != 0) {
            lVar6 = -1;
            do {
              lVar6 = lVar6 + 1;
            } while (*(char *)((longlong)plVar8 + lVar6) != '\0');
            FUN_1806aba90(lVar5 + 0x28,plVar8);
          }
          plVar7 = (longlong *)*plVar7;
        } while (plVar7 != (longlong *)*param_3);
      }
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

