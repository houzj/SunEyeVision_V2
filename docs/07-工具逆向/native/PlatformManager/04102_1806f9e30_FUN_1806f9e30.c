
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f9e30(undefined8 *param_1)

{
  int *piVar1;
  longlong lVar2;
  bool bVar3;
  undefined1 auStack_128 [32];
  undefined4 uStack_108;
  int aiStack_100 [2];
  longlong alStack_f8 [4];
  undefined8 *puStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 *puStack_a8;
  int aiStack_a0 [2];
  undefined8 uStack_98;
  undefined8 uStack_80;
  undefined8 uStack_78;
  int aiStack_70 [2];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  int iStack_40;
  int iStack_3c;
  int iStack_38;
  int iStack_34;
  int iStack_30;
  int iStack_2c;
  int iStack_28;
  int iStack_24;
  int iStack_20;
  int iStack_1c;
  int iStack_18;
  int iStack_14;
  ulonglong uStack_10;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  uStack_108 = 0;
  *param_1 = &UNK_18076aef0;
  puStack_a8 = param_1;
  FUN_1806fedc0(param_1 + 7,aiStack_100);
  do {
    if (*(char *)((longlong)param_1 + 0x44) == '\0') {
      uStack_d0 = 0;
      uStack_b8 = 0;
      aiStack_70[0] = 2;
      uStack_68 = 0;
      uStack_60 = uStack_c8;
      uStack_58 = uStack_c0;
      uStack_50 = 0;
      uStack_48 = 0;
      piVar1 = aiStack_70;
    }
    else {
      aiStack_a0[0] = 1;
      uStack_98 = 0;
      uStack_80 = 0;
      uStack_78 = *(undefined8 *)param_1[9];
      piVar1 = aiStack_a0;
    }
    iStack_40 = *piVar1;
    iStack_3c = piVar1[1];
    iStack_38 = (int)*(longlong *)(piVar1 + 2);
    iStack_34 = piVar1[3];
    iStack_30 = piVar1[4];
    iStack_2c = piVar1[5];
    iStack_28 = piVar1[6];
    iStack_24 = piVar1[7];
    iStack_20 = piVar1[8];
    iStack_1c = piVar1[9];
    iStack_18 = piVar1[10];
    iStack_14 = piVar1[0xb];
    if (aiStack_100[0] == iStack_40) {
      if (aiStack_100[0] == 0) {
code_r0x0001806f9f64:
        FUN_1806feff0(param_1 + 7);
        FUN_1806f9c00(param_1 + 7);
        *param_1 = &UNK_18076ae70;
        lVar2 = param_1[2];
        if ((lVar2 != 0) && (param_1[1] == 0)) {
          FUN_1807055d0(lVar2);
          func_0x000180745cac(lVar2);
        }
        FUN_1806e5610(param_1 + 5);
        FUN_180745b60(uStack_10 ^ (ulonglong)auStack_128);
        return;
      }
      if (aiStack_100[0] == 1) {
        bVar3 = puStack_d8 == *(undefined8 **)(piVar1 + 10);
      }
      else {
        bVar3 = alStack_f8[0] == *(longlong *)(piVar1 + 2);
      }
      if (bVar3) goto code_r0x0001806f9f64;
    }
    if (aiStack_100[0] == 1) {
      lVar2 = puStack_d8[4];
    }
    else {
      lVar2 = *(longlong *)(alStack_f8[0] + 0x10);
    }
    FUN_1806fabd0(lVar2 + 0x10);
    if (aiStack_100[0] == 1) {
      puStack_d8 = (undefined8 *)*puStack_d8;
    }
    else {
      FUN_1806fa360(alStack_f8);
    }
  } while( true );
}

