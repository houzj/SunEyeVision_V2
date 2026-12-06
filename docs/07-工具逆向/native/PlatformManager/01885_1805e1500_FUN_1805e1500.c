
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e1500(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  undefined4 uVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  char *pcVar7;
  longlong lVar8;
  undefined1 auStack_118 [32];
  undefined1 *puStack_f8;
  undefined1 *puStack_f0;
  undefined8 uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  char acStack_88 [64];
  ulonglong uStack_48;
  longlong lVar9;
  
  uStack_d8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  uStack_d0 = 0;
  FUN_180577de0(&uStack_d0,&UNK_1807c90ad,0);
  puStack_f0 = &uStack_d0;
  puStack_f8 = (undefined1 *)param_4;
  FUN_18066b530();
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807c90ad,0);
  puVar6 = &uStack_d0;
  if (0xf < uStack_b8) {
    puVar6 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
  }
  puStack_f0 = (undefined1 *)((ulonglong)puStack_f0 & 0xffffffffffffff00);
  puStack_f8 = &uStack_b0;
  iVar4 = FUN_1805de710(param_1,puVar6,uStack_c0,uVar1);
  if (iVar4 == 0) {
    lVar8 = 2;
    pcVar7 = "OK";
  }
  else {
    acStack_88[0] = '\0';
    acStack_88[1] = '\0';
    acStack_88[2] = '\0';
    acStack_88[3] = '\0';
    acStack_88[4] = '\0';
    acStack_88[5] = '\0';
    acStack_88[6] = '\0';
    acStack_88[7] = '\0';
    acStack_88[8] = '\0';
    acStack_88[9] = '\0';
    acStack_88[10] = '\0';
    acStack_88[0xb] = '\0';
    acStack_88[0xc] = '\0';
    acStack_88[0xd] = '\0';
    acStack_88[0xe] = '\0';
    acStack_88[0xf] = '\0';
    acStack_88[0x10] = '\0';
    acStack_88[0x11] = '\0';
    acStack_88[0x12] = '\0';
    acStack_88[0x13] = '\0';
    acStack_88[0x14] = '\0';
    acStack_88[0x15] = '\0';
    acStack_88[0x16] = '\0';
    acStack_88[0x17] = '\0';
    acStack_88[0x18] = '\0';
    acStack_88[0x19] = '\0';
    acStack_88[0x1a] = '\0';
    acStack_88[0x1b] = '\0';
    acStack_88[0x1c] = '\0';
    acStack_88[0x1d] = '\0';
    acStack_88[0x1e] = '\0';
    acStack_88[0x1f] = '\0';
    acStack_88[0x20] = '\0';
    acStack_88[0x21] = '\0';
    acStack_88[0x22] = '\0';
    acStack_88[0x23] = '\0';
    acStack_88[0x24] = '\0';
    acStack_88[0x25] = '\0';
    acStack_88[0x26] = '\0';
    acStack_88[0x27] = '\0';
    acStack_88[0x28] = '\0';
    acStack_88[0x29] = '\0';
    acStack_88[0x2a] = '\0';
    acStack_88[0x2b] = '\0';
    acStack_88[0x2c] = '\0';
    acStack_88[0x2d] = '\0';
    acStack_88[0x2e] = '\0';
    acStack_88[0x2f] = '\0';
    acStack_88[0x30] = '\0';
    acStack_88[0x31] = '\0';
    acStack_88[0x32] = '\0';
    acStack_88[0x33] = '\0';
    acStack_88[0x34] = '\0';
    acStack_88[0x35] = '\0';
    acStack_88[0x36] = '\0';
    acStack_88[0x37] = '\0';
    acStack_88[0x38] = '\0';
    acStack_88[0x39] = '\0';
    acStack_88[0x3a] = '\0';
    acStack_88[0x3b] = '\0';
    acStack_88[0x3c] = '\0';
    acStack_88[0x3d] = '\0';
    acStack_88[0x3e] = '\0';
    acStack_88[0x3f] = 0;
    _snprintf(acStack_88,0x3f,&UNK_1807d7c04,iVar4);
    if (acStack_88[0] == '\0') {
      lVar8 = 0;
    }
    else {
      lVar9 = -1;
      do {
        lVar8 = lVar9 + 1;
        lVar2 = lVar9 + 1;
        lVar9 = lVar8;
      } while (acStack_88[lVar2] != '\0');
    }
    pcVar7 = acStack_88;
  }
  FUN_180577de0(param_5,pcVar7,lVar8);
  cVar3 = FUN_18057a5b0(0);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    puStack_f0 = (undefined1 *)CONCAT44(puStack_f0._4_4_,iVar4);
    puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x1259);
    FUN_18057a4b0(uVar5,0,&UNK_1807d7de0,&UNK_1807d7e08);
  }
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  if (0xf < uStack_b8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_118);
  return;
}

