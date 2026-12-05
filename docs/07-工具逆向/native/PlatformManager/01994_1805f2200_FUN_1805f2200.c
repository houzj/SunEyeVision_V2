
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f2200(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  longlong lVar8;
  undefined1 auStack_128 [32];
  undefined *puStack_108;
  undefined *puStack_100;
  undefined8 uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  char acStack_78 [64];
  ulonglong uStack_38;
  longlong lVar9;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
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
  GetCurrentProcessId();
  puVar5 = (undefined8 *)FUN_18058f9c0(auStack_a0);
  uVar3 = GetCurrentProcessId();
  if (0xf < (ulonglong)puVar5[3]) {
    puVar5 = (undefined8 *)*puVar5;
  }
  puStack_100 = (undefined *)CONCAT44(puStack_100._4_4_,uVar3);
  puStack_108 = &UNK_1807db638;
  _snprintf(acStack_78,0x3f,&UNK_1807cbcd8,puVar5);
  if (0xf < uStack_88) {
    __3_YAXPEAX_Z(auStack_a0[0]);
  }
  if (acStack_78[0] == '\0') {
    lVar8 = 0;
  }
  else {
    lVar9 = -1;
    do {
      lVar8 = lVar9 + 1;
      lVar1 = lVar9 + 1;
      lVar9 = lVar8;
    } while (acStack_78[lVar1] != '\0');
  }
  FUN_180577de0(param_4,acStack_78,lVar8);
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar3 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_c8 = 0xf;
  uStack_d0 = 0;
  uStack_e0 = 0;
  FUN_180577de0(&uStack_e0,&UNK_1807c90ad,0);
  puStack_108 = &uStack_e0;
  FUN_180690b90();
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  FUN_180577de0(&uStack_c0,&UNK_1807c90ad,0);
  puVar7 = &uStack_e0;
  if (0xf < uStack_c8) {
    puVar7 = (undefined1 *)CONCAT71(uStack_df,uStack_e0);
  }
  puStack_100 = (undefined *)((ulonglong)puStack_100 & 0xffffffffffffff00);
  puStack_108 = &uStack_c0;
  iVar4 = FUN_1805de710(param_1,puVar7,uStack_d0,uVar3);
  if ((iVar4 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
    uVar6 = FUN_18057a310();
    puStack_100 = &UNK_1807d59d8;
    puStack_108 = (undefined *)CONCAT44(puStack_108._4_4_,0x229e);
    FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807db608);
  }
  if (0xf < uStack_a8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
  }
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  if (0xf < uStack_c8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_df,uStack_e0));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

