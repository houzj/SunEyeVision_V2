
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c67f0(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 ****ppppuVar6;
  longlong lVar7;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  longlong lStack_58;
  undefined8 uStack_50;
  undefined8 ***apppuStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_68 = 0x5a2;
      FUN_18057a4b0(uVar3,4,&UNK_1807d2550,&UNK_1807d2598);
    }
  }
  else {
    lStack_58 = FUN_180746068(0x90,0x180878bb9);
    lVar4 = 0;
    lVar2 = lVar4;
    if (lStack_58 != 0) {
      lVar2 = FUN_1806ac7e0(lStack_58,&UNK_1807d1a20);
    }
    if (lVar2 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_68 = 0x5a8;
        FUN_18057a4b0(uVar3,4,&UNK_1807d2668,&UNK_1807d2598);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar2);
      lStack_58 = FUN_180746068(0x90,0x180878bb9);
      if (lStack_58 != 0) {
        lVar4 = FUN_1806ac7e0(lStack_58,&UNK_1807d2658);
      }
      if (lVar4 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_68 = 0x5b0;
          FUN_18057a4b0(uVar3,4,&UNK_1807d2620,&UNK_1807d2598);
        }
      }
      else {
        FUN_1806ab400(apppuStack_48,param_3);
        ppppuVar6 = apppuStack_48;
        if (0xf < uStack_30) {
          ppppuVar6 = (undefined8 ****)apppuStack_48[0];
        }
        lVar5 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d1ae0);
        if (lVar5 != 0) {
          lVar7 = -1;
          do {
            lVar7 = lVar7 + 1;
          } while (*(char *)((longlong)ppppuVar6 + lVar7) != '\0');
          FUN_1806aba90(lVar5 + 0x28,ppppuVar6);
        }
        FUN_1806ac560(lVar2,lVar4);
        if (0xf < uStack_30) {
          __3_YAXPEAX_Z(apppuStack_48[0]);
        }
      }
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

