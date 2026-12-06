
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180595cb0(longlong param_1,undefined1 *param_2,undefined8 *param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 *puStack_80;
  undefined4 uStack_78;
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
  uStack_78 = 0;
  FUN_180577de0(param_3,&UNK_1807c90ad,0);
  if (*(char *)(param_1 + 0x50) != '\0') {
    puVar4 = (undefined8 *)(param_1 + 0x10);
    lVar2 = FUN_180582280(puVar4,&UNK_1807c9448,0xffffffffffffffff,2);
    if (lVar2 == -1) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puVar5 = puVar4;
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          puVar5 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18057a310();
        uStack_88 = 0x21c;
        puStack_80 = puVar5;
        FUN_18057a4b0(uVar3,4,&UNK_1807cc2b8,&UNK_1807cc260);
      }
      *(undefined8 *)(param_2 + 0x18) = 0xf;
      *(undefined8 *)(param_2 + 0x10) = 0;
      *param_2 = 0;
      FUN_180577f30(param_2,puVar4,0,0xffffffffffffffff);
      goto code_r0x000180595e3e;
    }
    uVar3 = FUN_1805815f0(puVar4,auStack_48,lVar2 + 1,0xffffffffffffffff);
    puVar4 = (undefined8 *)FUN_180596dd0(&uStack_68,&UNK_1807cc2a8,uVar3);
    if (param_3 != puVar4) {
      if (0xf < (ulonglong)param_3[3]) {
        __3_YAXPEAX_Z(*param_3);
      }
      param_3[3] = 0xf;
      param_3[2] = 0;
      *(undefined1 *)param_3 = 0;
      FUN_180581c90(param_3,puVar4);
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    if (0xf < uStack_30) {
      __3_YAXPEAX_Z(auStack_48[0]);
    }
  }
  FUN_1805955e0();
code_r0x000180595e3e:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

