
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c6600(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong lVar7;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  longlong lStack_48;
  undefined8 uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_58 = 0x581;
      FUN_18057a4b0(uVar2,4,&UNK_1807d2500,&UNK_1807d2530);
    }
  }
  else {
    lStack_48 = FUN_180746068(0x90,0x180878bb9);
    lVar4 = 0;
    lVar3 = lVar4;
    if (lStack_48 != 0) {
      lVar3 = FUN_1806ac7e0(lStack_48,&UNK_1807d1a10);
    }
    if (lVar3 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18057a310();
        uStack_58 = 0x587;
        FUN_18057a4b0(uVar2,4,&UNK_1807d24d0,&UNK_1807d2530);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar3);
      lStack_48 = FUN_180746068(0x90,0x180878bb9);
      if (lStack_48 != 0) {
        lVar4 = FUN_1806ac7e0(lStack_48,&UNK_1807d24c8);
      }
      if (lVar4 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar2 = FUN_18057a310();
          uStack_58 = 0x58f;
          FUN_18057a4b0(uVar2,4,&UNK_1807d25c8,&UNK_1807d2530);
        }
      }
      else {
        puVar5 = (undefined8 *)FUN_1806ab720(auStack_38,&UNK_1807d25b8);
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        lVar6 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d19a0);
        if (lVar6 != 0) {
          lVar7 = -1;
          do {
            lVar7 = lVar7 + 1;
          } while (*(char *)((longlong)puVar5 + lVar7) != '\0');
          FUN_1806aba90(lVar6 + 0x28,puVar5);
        }
        if (0xf < uStack_20) {
          __3_YAXPEAX_Z(auStack_38[0]);
        }
        FUN_1806ac560(lVar3,lVar4);
      }
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

