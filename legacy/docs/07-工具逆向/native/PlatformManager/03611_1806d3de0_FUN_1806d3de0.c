
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d3de0(longlong param_1,undefined1 *param_2,undefined8 param_3)

{
  longlong *plVar1;
  undefined4 uVar2;
  undefined1 auStack_278 [32];
  undefined8 *puStack_258;
  undefined8 *puStack_250;
  undefined8 *puStack_248;
  undefined8 *puStack_240;
  undefined8 *puStack_238;
  undefined8 *puStack_230;
  undefined8 *puStack_228;
  undefined8 *puStack_220;
  undefined4 uStack_218;
  undefined8 uStack_210;
  undefined1 *puStack_208;
  undefined8 uStack_200;
  undefined4 uStack_1f8;
  undefined8 uStack_1d0;
  undefined4 uStack_1c8;
  undefined8 uStack_1a0;
  undefined4 uStack_198;
  undefined8 uStack_170;
  undefined4 uStack_168;
  undefined8 uStack_140;
  undefined4 uStack_138;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_b0;
  undefined4 uStack_a8;
  undefined8 uStack_80;
  undefined4 uStack_78;
  longlong lStack_50;
  undefined4 uStack_48;
  ulonglong uStack_20;
  
  uStack_210 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_278;
  uVar2 = 0;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  uStack_218 = 1;
  puStack_208 = param_2;
  if (*(char *)(param_1 + 0x44) != '\0') {
    plVar1 = *(longlong **)(*(longlong *)(param_1 + 0x50) + 8);
    lStack_50 = (longlong)plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      lStack_50 = *plVar1;
    }
    uStack_48 = (undefined4)plVar1[2];
    uStack_140 = 0;
    uStack_138 = 0xffffffff;
    uStack_1a0 = 0;
    uStack_198 = 0xffffffff;
    uStack_e0 = 0;
    uStack_d8 = 0xffffffff;
    uStack_200 = 0;
    uStack_1f8 = 0xffffffff;
    uStack_80 = 0;
    uStack_78 = 0xffffffff;
    uStack_1d0 = 0;
    uStack_1c8 = 0xffffffff;
    uStack_170 = 0;
    uStack_168 = 0xffffffff;
    uStack_110 = 0;
    uStack_108 = 0xffffffff;
    uStack_b0 = 0;
    uStack_a8 = 0xffffffff;
    puStack_220 = &uStack_140;
    puStack_228 = &uStack_1a0;
    puStack_230 = &uStack_e0;
    puStack_238 = &uStack_200;
    puStack_240 = &uStack_80;
    puStack_248 = &uStack_1d0;
    puStack_250 = &uStack_170;
    puStack_258 = &uStack_110;
    FUN_18072b800(param_2,&UNK_180765828,&lStack_50,&uStack_b0);
    uVar2 = 1;
  }
  puStack_258 = (undefined8 *)param_3;
  FUN_1806d2ff0(param_1,uVar2,0,param_2);
  if (*(char *)(param_1 + 0x44) != '\0') {
    FUN_180581e20(param_2,&UNK_1807658c8,2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_278);
  return;
}

