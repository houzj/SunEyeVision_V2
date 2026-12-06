
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e4790(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  longlong lVar7;
  undefined1 auStack_108 [32];
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  undefined8 uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  char acStack_78 [64];
  ulonglong uStack_38;
  longlong lVar8;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  cVar3 = FUN_18057a5b0(0);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x14d3);
    FUN_18057a4b0(uVar5,0,&UNK_1807d8b28,&UNK_1807d8b48);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_88 = 0xf;
  lVar7 = 0;
  uStack_90 = 0;
  uStack_a0 = 0;
  FUN_180577de0(&uStack_a0,&UNK_1807c90ad,0);
  FUN_180674890();
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  FUN_180577de0(&uStack_c0,&UNK_1807c90ad,0);
  puVar6 = &uStack_a0;
  if (0xf < uStack_88) {
    puVar6 = (undefined1 *)CONCAT71(uStack_9f,uStack_a0);
  }
  puStack_e0 = (undefined *)CONCAT71(puStack_e0._1_7_,1);
  puStack_e8 = &uStack_c0;
  iVar4 = FUN_1805de710(param_1,puVar6,uStack_90,uVar1);
  if (iVar4 == 0) {
    FUN_180577de0(param_3,&UNK_1807d8b24,3);
    FUN_180581d00(param_3,&uStack_c0,0,0xffffffffffffffff);
    if (0xf < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    if (0xf < uStack_88) {
      __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_e0 = &UNK_1807d59d8;
      puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x14de);
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807d8b48);
    }
    if (0xf < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    if (0xf < uStack_88) {
      __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
    }
    acStack_78[0] = '\0';
    acStack_78[1] = '\0';
    acStack_78[2] = '\0';
    acStack_78[3] = '\0';
    acStack_78[4] = '\0';
    acStack_78[5] = '\0';
    acStack_78[6] = '\0';
    acStack_78[7] = '\0';
    acStack_78[8] = '\0';
    acStack_78[9] = '\0';
    acStack_78[10] = '\0';
    acStack_78[0xb] = '\0';
    acStack_78[0xc] = '\0';
    acStack_78[0xd] = '\0';
    acStack_78[0xe] = '\0';
    acStack_78[0xf] = '\0';
    acStack_78[0x10] = '\0';
    acStack_78[0x11] = '\0';
    acStack_78[0x12] = '\0';
    acStack_78[0x13] = '\0';
    acStack_78[0x14] = '\0';
    acStack_78[0x15] = '\0';
    acStack_78[0x16] = '\0';
    acStack_78[0x17] = '\0';
    acStack_78[0x18] = '\0';
    acStack_78[0x19] = '\0';
    acStack_78[0x1a] = '\0';
    acStack_78[0x1b] = '\0';
    acStack_78[0x1c] = '\0';
    acStack_78[0x1d] = '\0';
    acStack_78[0x1e] = '\0';
    acStack_78[0x1f] = '\0';
    acStack_78[0x20] = '\0';
    acStack_78[0x21] = '\0';
    acStack_78[0x22] = '\0';
    acStack_78[0x23] = '\0';
    acStack_78[0x24] = '\0';
    acStack_78[0x25] = '\0';
    acStack_78[0x26] = '\0';
    acStack_78[0x27] = '\0';
    acStack_78[0x28] = '\0';
    acStack_78[0x29] = '\0';
    acStack_78[0x2a] = '\0';
    acStack_78[0x2b] = '\0';
    acStack_78[0x2c] = '\0';
    acStack_78[0x2d] = '\0';
    acStack_78[0x2e] = '\0';
    acStack_78[0x2f] = '\0';
    acStack_78[0x30] = '\0';
    acStack_78[0x31] = '\0';
    acStack_78[0x32] = '\0';
    acStack_78[0x33] = '\0';
    acStack_78[0x34] = '\0';
    acStack_78[0x35] = '\0';
    acStack_78[0x36] = '\0';
    acStack_78[0x37] = '\0';
    acStack_78[0x38] = '\0';
    acStack_78[0x39] = '\0';
    acStack_78[0x3a] = '\0';
    acStack_78[0x3b] = '\0';
    acStack_78[0x3c] = '\0';
    acStack_78[0x3d] = '\0';
    acStack_78[0x3e] = '\0';
    acStack_78[0x3f] = 0;
    _snprintf(acStack_78,0x3f,&UNK_1807d7c04,iVar4);
    if (acStack_78[0] != '\0') {
      lVar8 = -1;
      do {
        lVar7 = lVar8 + 1;
        lVar2 = lVar8 + 1;
        lVar8 = lVar7;
      } while (acStack_78[lVar2] != '\0');
    }
    FUN_180577de0(param_3,acStack_78,lVar7);
  }
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    puStack_e0 = (undefined *)CONCAT44(puStack_e0._4_4_,iVar4);
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x14eb);
    FUN_18057a4b0(uVar5,1,&UNK_1807d8b00,&UNK_1807d8b48);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_108);
  return;
}

