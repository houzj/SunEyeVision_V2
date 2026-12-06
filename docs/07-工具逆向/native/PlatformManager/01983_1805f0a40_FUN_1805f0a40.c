
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f0a40(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4,
                  undefined8 param_5,ulonglong param_6,undefined8 param_7)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  undefined8 uVar7;
  undefined *puVar8;
  undefined1 auStack_e8 [32];
  undefined1 *puStack_c8;
  undefined *puStack_c0;
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined1 *puStack_a8;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (*(longlong *)(param_4 + 0x10) == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_c8 = (undefined1 *)CONCAT44(puStack_c8._4_4_,0x2108);
      FUN_18057a4b0(uVar4,4,&UNK_1807da978,&UNK_1807db320);
    }
    goto code_r0x0001805f0cbc;
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  puStack_a8 = &uStack_90;
  uStack_b8 = param_7;
  puStack_c0 = (undefined *)param_6;
  puStack_c8 = (undefined1 *)param_5;
  uStack_b0 = uVar1;
  FUN_18068e2e0();
  puVar6 = &uStack_90;
  if (0xf < uStack_78) {
    puVar6 = (undefined1 *)CONCAT71(uStack_8f,uStack_90);
  }
  puStack_c0 = (undefined *)((ulonglong)puStack_c0 & 0xffffffffffffff00);
  puStack_c8 = &uStack_70;
  iVar3 = FUN_1805de710(param_1,puVar6,uStack_80,uVar1);
  if (iVar3 == -0x1ffffef8) {
    plVar5 = (longlong *)(param_1 + 0x7d520);
    if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
      plVar5 = (longlong *)*plVar5;
    }
    cVar2 = FUN_18058ecb0(plVar5,*(undefined4 *)(param_1 + 0x7d478));
    if (cVar2 == '\0') {
code_r0x0001805f0bf8:
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_c0 = &UNK_1807d59d8;
        puStack_c8 = (undefined1 *)CONCAT44(puStack_c8._4_4_,0x2115);
        FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807db320);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_c8 = (undefined1 *)CONCAT44(puStack_c8._4_4_,0x2112);
        puVar8 = &UNK_1807d8be8;
        uVar7 = 4;
code_r0x0001805f0c63:
        FUN_18057a4b0(uVar4,uVar7,puVar8,&UNK_1807db320);
      }
    }
  }
  else {
    if (iVar3 != 0) goto code_r0x0001805f0bf8;
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_c8 = (undefined1 *)CONCAT44(puStack_c8._4_4_,0x2116);
      puVar8 = &UNK_1807db3a8;
      uVar7 = 1;
      goto code_r0x0001805f0c63;
    }
  }
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
code_r0x0001805f0cbc:
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_e8);
  return;
}

