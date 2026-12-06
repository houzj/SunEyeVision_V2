
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c8dd0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  undefined8 uVar1;
  undefined1 auStack_138 [32];
  undefined8 uStack_118;
  undefined8 uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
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
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_108 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  if ((*(longlong *)(param_1 + 0x88) == 0) && (*(longlong *)(param_1 + 0xc0) == 0)) {
    uVar1 = FUN_1805fb7b0(&uStack_e0,&UNK_1807ec9e8,param_5);
    uStack_118 = FUN_180583260(&uStack_100,uVar1,&UNK_1807659a8);
    FUN_1806c8710(param_1,param_2,param_3,param_4);
    if (0xf < uStack_e8) {
      func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
    }
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    if (uStack_c8 < 0x10) goto code_r0x0001806c914c;
    auStack_60[0] = CONCAT71(uStack_df,uStack_e0);
  }
  else {
    if (*(longlong *)(param_1 + 0x88) != 0) {
      uVar1 = FUN_1805fb7b0(auStack_60,&UNK_1807ec9e8,param_1 + 0x90);
      uVar1 = FUN_180583260(&uStack_e0,uVar1,&UNK_180765a18);
      uVar1 = FUN_1806c0350(&uStack_80,uVar1,**(undefined8 **)(param_1 + 0x88));
      uVar1 = FUN_180583260(&uStack_c0,uVar1,&UNK_1807659f8);
      uVar1 = FUN_1806c0350(&uStack_a0,uVar1,param_1 + 0x38);
      uStack_118 = FUN_180583260(&uStack_100,uVar1,&UNK_1807659c0);
      FUN_1806c8710(param_1,param_2,param_3,param_4);
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      if (0xf < uStack_88) {
        func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
      }
      uStack_88 = 0xf;
      uStack_90 = 0;
      uStack_a0 = 0;
      if (0xf < uStack_a8) {
        func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
      }
      uStack_a8 = 0xf;
      uStack_b0 = 0;
      uStack_c0 = 0;
      if (0xf < uStack_68) {
        func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      if (0xf < uStack_c8) {
        func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
      }
      uStack_c8 = 0xf;
      uStack_d0 = 0;
      uStack_e0 = 0;
      if (0xf < uStack_48) {
        func_0x000180745cac(auStack_60[0]);
      }
    }
    if (*(longlong *)(param_1 + 0xc0) == 0) goto code_r0x0001806c914c;
    uVar1 = FUN_1805fb7b0(auStack_60,&UNK_1807ec9e8,param_5);
    uVar1 = FUN_180583260(&uStack_100,uVar1,&UNK_180765ae0);
    uVar1 = FUN_1806c0350(&uStack_a0,uVar1,param_1 + 0xb0);
    uVar1 = FUN_180583260(&uStack_c0,uVar1,&UNK_180765a60);
    uVar1 = FUN_1806c0350(&uStack_80,uVar1,param_5);
    uStack_118 = FUN_180583260(&uStack_e0,uVar1,&UNK_180765a38);
    FUN_1806c8710(param_1,param_2,param_3,param_4);
    if (0xf < uStack_c8) {
      func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
    }
    uStack_c8 = 0xf;
    uStack_d0 = 0;
    uStack_e0 = 0;
    if (0xf < uStack_68) {
      func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
    }
    uStack_68 = 0xf;
    uStack_70 = 0;
    uStack_80 = 0;
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    if (0xf < uStack_88) {
      func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
    }
    uStack_88 = 0xf;
    uStack_90 = 0;
    uStack_a0 = 0;
    if (0xf < uStack_e8) {
      func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
    }
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    if (uStack_48 < 0x10) goto code_r0x0001806c914c;
  }
  uStack_e8 = 0xf;
  uStack_f0 = 0;
  uStack_100 = 0;
  func_0x000180745cac(auStack_60[0]);
code_r0x0001806c914c:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_138);
  return;
}

