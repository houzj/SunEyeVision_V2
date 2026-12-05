
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c8fd0(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (*(char *)(param_3 + 1) != '\0') {
    if (param_2 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18057a310();
        uStack_78 = 0x802;
        FUN_18057a4b0(uVar2,4,&UNK_1807d2db0,&UNK_1807d2de0);
      }
    }
    else {
      lStack_68 = FUN_180746068(0x90,0x180878bb9);
      lVar4 = 0;
      lVar3 = lVar4;
      if (lStack_68 != 0) {
        lVar3 = FUN_1806ac7e0(lStack_68,&UNK_1807d21f0);
      }
      if (lVar3 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar2 = FUN_18057a310();
          uStack_78 = 0x809;
          FUN_18057a4b0(uVar2,4,&UNK_1807d2d80,&UNK_1807d2de0);
        }
      }
      else {
        FUN_1806ac560(param_2,lVar3);
        lStack_68 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_68 != 0) {
          lVar4 = FUN_1806ac7e0(lStack_68,&UNK_1807d2874);
        }
        if (lVar4 == 0) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar2 = FUN_18057a310();
            uStack_78 = 0x813;
            FUN_18057a4b0(uVar2,4,&UNK_1807d2e88,&UNK_1807d2de0);
          }
        }
        else {
          FUN_1806aca10(lVar4,&UNK_1807d1d64,*param_3);
          puVar6 = (undefined8 *)(param_3 + 2);
          if (0xf < *(ulonglong *)(param_3 + 8)) {
            puVar6 = (undefined8 *)*puVar6;
          }
          lVar5 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d1d1c);
          lVar7 = -1;
          if (lVar5 != 0) {
            lVar8 = -1;
            do {
              lVar8 = lVar8 + 1;
            } while (*(char *)((longlong)puVar6 + lVar8) != '\0');
            FUN_1806aba90(lVar5 + 0x28,puVar6);
          }
          puVar6 = (undefined8 *)(param_3 + 10);
          if (0xf < *(ulonglong *)(param_3 + 0x10)) {
            puVar6 = (undefined8 *)*puVar6;
          }
          lVar5 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d1d70);
          if (lVar5 != 0) {
            lVar8 = -1;
            do {
              lVar8 = lVar8 + 1;
            } while (*(char *)((longlong)puVar6 + lVar8) != '\0');
            FUN_1806aba90(lVar5 + 0x28,puVar6);
          }
          puVar6 = (undefined8 *)FUN_1806ab720(auStack_58,&UNK_1807d2e68);
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          lVar5 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d1d80);
          if (lVar5 != 0) {
            do {
              lVar7 = lVar7 + 1;
            } while (*(char *)((longlong)puVar6 + lVar7) != '\0');
            FUN_1806aba90(lVar5 + 0x28,puVar6,lVar7);
          }
          if (0xf < uStack_40) {
            __3_YAXPEAX_Z(auStack_58[0]);
          }
          FUN_1806ac560(lVar3,lVar4);
        }
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_98);
  return;
}

