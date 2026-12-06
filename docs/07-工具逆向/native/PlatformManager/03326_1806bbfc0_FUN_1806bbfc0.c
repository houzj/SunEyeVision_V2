
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bbfc0(undefined8 param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_88 [32];
  undefined8 *puStack_68;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_50 = 0;
  puStack_68 = (undefined8 *)0x0;
  puStack_60 = (undefined8 *)0x0;
  uStack_58 = 0;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  FUN_1806f4810(param_1,&uStack_40,&puStack_68);
  if (0xf < uStack_28) {
    func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_1806b9cf0(param_2,&puStack_68,&UNK_1807e3124);
  puVar2 = puStack_60;
  puVar1 = puStack_68;
  if (puStack_68 != (undefined8 *)0x0) {
    for (; puVar1 != puVar2; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        func_0x000180745cac(*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    func_0x000180745cac(puStack_68);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

