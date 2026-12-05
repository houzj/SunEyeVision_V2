
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d6240(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  puStack_78 = (undefined8 *)0x0;
  puStack_70 = (undefined8 *)0x0;
  uStack_68 = 0;
  cVar4 = FUN_1806d9f90(0,param_2,&puStack_78);
  if (cVar4 != '\0') {
    uVar5 = FUN_1806b9cf0(auStack_58,&puStack_78,&UNK_1807e3124);
    FUN_180581d00(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < uStack_40) {
      func_0x000180745cac(auStack_58[0]);
    }
  }
  puVar3 = puStack_70;
  puVar2 = puStack_78;
  puVar1 = puStack_78;
  if (puStack_78 != (undefined8 *)0x0) {
    for (; puVar1 != puVar3; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        func_0x000180745cac(*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    func_0x000180745cac(puVar2);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_98);
  return;
}

