
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a8ad0(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  undefined8 *****pppppuVar8;
  ulonglong uVar9;
  ulonglong uVar11;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined8 uStack_128;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  ulonglong uStack_110;
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  ulonglong uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined8 ****appppuStack_a0 [3];
  ulonglong uStack_88;
  char acStack_78 [80];
  ulonglong uStack_28;
  ulonglong uVar10;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_c8 = 0xf;
  uVar9 = 0;
  uStack_d0 = 0;
  uStack_e0 = 0;
  iVar3 = FUN_1806a9000(param_1,&uStack_e0);
  if (iVar3 != 0) goto code_r0x0001806a8d95;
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
  acStack_78[0x3f] = '\0';
  acStack_78[0x40] = '\0';
  acStack_78[0x41] = '\0';
  acStack_78[0x42] = '\0';
  acStack_78[0x43] = 0;
  FUN_1805815f0(&uStack_e0,&uStack_100,0,0x20);
  FUN_1805815f0(&uStack_e0,&uStack_120,0x20,0xc);
  puVar7 = &uStack_100;
  if (0xf < uStack_e8) {
    puVar7 = (undefined1 *)CONCAT71(uStack_ff,uStack_100);
  }
  uVar10 = param_2[2];
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  uVar11 = uStack_f0;
  if (uVar10 < uStack_f0) {
    uVar11 = uVar10;
  }
  uVar5 = 0;
  uVar4 = uVar5;
  if (uVar11 != 0) {
    uVar4 = func_0x00018074660a(param_2,puVar7);
  }
  if (uVar4 == 0) {
    if (uVar10 < uStack_f0) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar10 != uStack_f0);
    }
  }
  if (uVar4 == 0) {
    if (acStack_78[0] != '\0') {
      uVar10 = 0xffffffffffffffff;
      do {
        uVar9 = uVar10 + 1;
        lVar1 = uVar10 + 1;
        uVar10 = uVar9;
      } while (acStack_78[lVar1] != '\0');
    }
    puVar7 = &uStack_120;
    if (0xf < uStack_108) {
      puVar7 = (undefined1 *)CONCAT71(uStack_11f,uStack_120);
    }
    uVar10 = uVar9;
    if (uStack_110 < uVar9) {
      uVar10 = uStack_110;
    }
    if (uVar10 != 0) {
      uVar5 = func_0x00018074660a(puVar7,acStack_78);
    }
    if (uVar5 == 0) {
      if (uStack_110 < uVar9) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uStack_110 != uVar9);
      }
    }
    if (uVar5 != 0) goto code_r0x0001806a8d0e;
    FUN_1806a8de0();
    pppppuVar8 = appppuStack_a0;
    if (7 < uStack_88) {
      pppppuVar8 = (undefined8 *****)appppuStack_a0[0];
    }
    FUN_18058da20(pppppuVar8);
    if (7 < uStack_88) {
      __3_YAXPEAX_Z(appppuStack_a0[0]);
    }
    FUN_180583670(&uStack_c0,param_3,acStack_78);
    iVar3 = FUN_1806a91a0();
    if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
      uVar6 = FUN_18057a310();
      uStack_138 = 0xd9;
      FUN_18057a4b0(uVar6,4,&UNK_1807ebee0,&UNK_1807ebf20);
    }
    if (0xf < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
  }
  else {
code_r0x0001806a8d0e:
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_138 = 0xd0;
      FUN_18057a4b0(uVar6,4,&UNK_1807ebf40,&UNK_1807ebf20);
    }
  }
  if (0xf < uStack_108) {
    __3_YAXPEAX_Z(CONCAT71(uStack_11f,uStack_120));
  }
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  if (0xf < uStack_e8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_ff,uStack_100));
  }
  uStack_e8 = 0xf;
  uStack_f0 = 0;
  uStack_100 = 0;
code_r0x0001806a8d95:
  if (0xf < uStack_c8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_df,uStack_e0));
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_158);
  return;
}

