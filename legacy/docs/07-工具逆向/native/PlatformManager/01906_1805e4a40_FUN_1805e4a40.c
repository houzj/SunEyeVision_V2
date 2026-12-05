
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e4a40(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  undefined8 uVar7;
  undefined *puVar8;
  undefined1 auStack_108 [32];
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  undefined4 uStack_d8;
  undefined1 *puStack_d0;
  undefined8 uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  FUN_180577de0(&uStack_80,&UNK_1807c90ad,0);
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  puStack_d0 = &uStack_c0;
  puStack_e8 = (undefined1 *)param_3;
  puStack_e0 = (undefined *)param_4;
  uStack_d8 = uVar1;
  FUN_180671960();
  uStack_88 = 0xf;
  uStack_90 = 0;
  uStack_a0 = 0;
  FUN_180577de0(&uStack_a0,&UNK_1807c90ad,0);
  puVar6 = &uStack_c0;
  if (0xf < uStack_a8) {
    puVar6 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
  }
  puStack_e0 = (undefined *)((ulonglong)puStack_e0 & 0xffffffffffffff00);
  puStack_e8 = &uStack_a0;
  iVar3 = FUN_1805de710(param_1,puVar6,uStack_b0,uVar1);
  if (iVar3 == -0x1ffffef8) {
    plVar5 = (longlong *)(param_1 + 0x7d520);
    if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
      plVar5 = (longlong *)*plVar5;
    }
    cVar2 = FUN_18058ecb0(plVar5,*(undefined4 *)(param_1 + 0x7d478));
    if (cVar2 == '\0') {
code_r0x0001805e4bb4:
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_e0 = &UNK_1807d59d8;
        puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1500);
        FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d8c28);
      }
      goto code_r0x0001805e4c31;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805e4c31;
    uVar4 = FUN_18057a310();
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x14fd);
    puVar8 = &UNK_1807d8be8;
    uVar7 = 4;
  }
  else {
    if (iVar3 != 0) goto code_r0x0001805e4bb4;
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 == '\0') goto code_r0x0001805e4c31;
    uVar4 = FUN_18057a310();
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1502);
    puVar8 = &UNK_1807d8ba0;
    uVar7 = 1;
  }
  FUN_18057a4b0(uVar4,uVar7,puVar8,&UNK_1807d8c28);
code_r0x0001805e4c31:
  if (0xf < uStack_88) {
    __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
  }
  uStack_88 = 0xf;
  uStack_90 = 0;
  uStack_a0 = 0;
  if (0xf < uStack_a8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
  }
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
  return;
}

