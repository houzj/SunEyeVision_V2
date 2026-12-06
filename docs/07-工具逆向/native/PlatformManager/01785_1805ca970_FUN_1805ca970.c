
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ca970(undefined8 param_1,longlong param_2,longlong *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  undefined1 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong lVar9;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_88 = 0x984;
      FUN_18057a4b0(uVar2,4,&UNK_1807d3320,&UNK_1807d3350);
    }
  }
  else if (param_3[1] != 0) {
    lStack_78 = FUN_180746068(0x90,0x180878bb9);
    lVar3 = 0;
    if (lStack_78 != 0) {
      lVar3 = FUN_1806ac7e0(lStack_78,&UNK_1807d3308);
    }
    if (lVar3 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18057a310();
        uStack_88 = 0x992;
        FUN_18057a4b0(uVar2,4,&UNK_1807d33d8,&UNK_1807d3350);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar3);
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      FUN_180577de0(&uStack_68,&UNK_1807c90ad);
      plVar8 = *(longlong **)*param_3;
      if (plVar8 != (longlong *)*param_3) {
        do {
          lStack_78 = FUN_180746068(0x90,0x180878bb9);
          lVar4 = 0;
          if (lStack_78 != 0) {
            lVar4 = FUN_1806ac7e0(lStack_78,&UNK_1807d33c8);
          }
          if (lVar4 == 0) {
            cVar1 = FUN_18057a5b0(4);
            if (cVar1 != '\0') {
              uVar2 = FUN_18057a310();
              uStack_88 = 0x99f;
              FUN_18057a4b0(uVar2,4,&UNK_1807d3390,&UNK_1807d3350);
            }
            break;
          }
          plVar7 = plVar8 + 2;
          if (0xf < (ulonglong)plVar8[5]) {
            plVar7 = (longlong *)*plVar7;
          }
          puVar5 = (undefined1 *)FUN_1806ab400(auStack_48,plVar7);
          if (&uStack_68 != puVar5) {
            if (0xf < uStack_50) {
              __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
            }
            uStack_50 = 0xf;
            uStack_58 = 0;
            uStack_68 = 0;
            FUN_180581c90(&uStack_68,puVar5);
          }
          if (0xf < uStack_30) {
            __3_YAXPEAX_Z(auStack_48[0]);
          }
          puVar5 = &uStack_68;
          if (0xf < uStack_50) {
            puVar5 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
          }
          lVar6 = FUN_1806adcb0(lVar4 + 0x50,&UNK_1807d1ef0);
          if (lVar6 != 0) {
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (puVar5[lVar9] != '\0');
            FUN_1806aba90(lVar6 + 0x28,puVar5);
          }
          FUN_1806ac560(lVar3,lVar4);
          plVar8 = (longlong *)*plVar8;
        } while (plVar8 != (longlong *)*param_3);
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

