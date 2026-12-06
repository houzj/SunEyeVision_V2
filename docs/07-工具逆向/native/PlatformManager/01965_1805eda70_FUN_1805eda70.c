
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805eda70(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4,
                  undefined8 param_5,ulonglong param_6)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  undefined8 uVar7;
  undefined *puVar8;
  undefined1 auStack_c8 [32];
  undefined1 *puStack_a8;
  undefined *puStack_a0;
  undefined4 uStack_98;
  undefined1 *puStack_90;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  if (*(longlong *)(param_4 + 0x10) == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1d7f);
      FUN_18057a4b0(uVar4,4,&UNK_1807da978,&UNK_1807da9a8);
    }
    goto code_r0x0001805edcd7;
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  FUN_180577de0(&uStack_80,&UNK_1807c90ad,0);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  puStack_90 = &uStack_80;
  puStack_a0 = (undefined *)param_6;
  puStack_a8 = (undefined1 *)param_5;
  uStack_98 = uVar1;
  FUN_180686990();
  puVar6 = &uStack_80;
  if (0xf < uStack_68) {
    puVar6 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
  }
  puStack_a0 = (undefined *)((ulonglong)puStack_a0 & 0xffffffffffffff00);
  puStack_a8 = &uStack_60;
  iVar3 = FUN_1805de710(param_1,puVar6,uStack_70,uVar1);
  if (iVar3 == -0x1ffffef8) {
    plVar5 = (longlong *)(param_1 + 0x7d520);
    if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
      plVar5 = (longlong *)*plVar5;
    }
    cVar2 = FUN_18058ecb0(plVar5,*(undefined4 *)(param_1 + 0x7d478));
    if (cVar2 == '\0') {
code_r0x0001805edc16:
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_a0 = &UNK_1807d59d8;
        puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1d8c);
        FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807da9a8);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1d89);
        puVar8 = &UNK_1807d8be8;
        uVar7 = 4;
code_r0x0001805edc81:
        FUN_18057a4b0(uVar4,uVar7,puVar8,&UNK_1807da9a8);
      }
    }
  }
  else {
    if (iVar3 != 0) goto code_r0x0001805edc16;
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1d8d);
      puVar8 = &UNK_1807da958;
      uVar7 = 1;
      goto code_r0x0001805edc81;
    }
  }
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
code_r0x0001805edcd7:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

