
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d1e70(undefined8 param_1,longlong param_2,undefined1 *param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong lVar8;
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
      uStack_68 = 0x128e;
      FUN_18057a4b0(uVar3,4,&UNK_1807d27c0,&UNK_1807d42e8);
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
    lVar5 = 0;
    lVar4 = lVar5;
    if (lStack_58 != 0) {
      lVar4 = FUN_1806ac7e0(lStack_58,&UNK_1807d42d0);
    }
    if (lVar4 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_68 = 0x1295;
        FUN_18057a4b0(uVar3,4,&UNK_1807d4290,&UNK_1807d42e8);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar4);
      lStack_58 = FUN_180746068(0x90,0x180878bb9);
      if (lStack_58 != 0) {
        lVar5 = FUN_1806ac7e0(lStack_58,&UNK_1807d4284);
      }
      if (lVar5 == 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_68 = 0x129f;
          FUN_18057a4b0(uVar3,4,&UNK_1807d4368,&UNK_1807d42e8);
        }
      }
      else {
        FUN_1806ac560(lVar4,lVar5);
        _snprintf(acStack_48,0x1f,&UNK_1807c90b0,*param_3);
        lVar4 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d435c);
        lVar6 = -1;
        if (lVar4 != 0) {
          lVar8 = -1;
          do {
            lVar1 = lVar8 + 1;
            lVar8 = lVar8 + 1;
          } while (acStack_48[lVar1] != '\0');
          FUN_1806aba90(lVar4 + 0x28,acStack_48);
        }
        puVar7 = (undefined8 *)(param_3 + 8);
        if (0xf < *(ulonglong *)(param_3 + 0x20)) {
          puVar7 = (undefined8 *)*puVar7;
        }
        lVar4 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d308c);
        if (lVar4 != 0) {
          do {
            lVar6 = lVar6 + 1;
          } while (*(char *)((longlong)puVar7 + lVar6) != '\0');
          FUN_1806aba90(lVar4 + 0x28,puVar7,lVar6);
        }
      }
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

