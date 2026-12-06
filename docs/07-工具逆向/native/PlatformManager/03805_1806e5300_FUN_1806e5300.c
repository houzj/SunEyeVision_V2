
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e5300(longlong param_1,char *param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x800;
  uStack_18 = 0xf;
  uStack_20 = 0;
  uStack_30 = 0;
  if (*param_2 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
  }
  FUN_180577de0(&uStack_30);
  puVar1 = *(undefined1 **)(param_1 + 0xd0);
  if (puVar1 == puRam000000018085ce30) {
    FUN_180571410(param_1 + 0xd0,&uStack_30);
  }
  else if (puVar1 != &uStack_30) {
    FUN_180577f30(puVar1,&uStack_30,0,0xffffffffffffffff);
  }
  if (0xf < uStack_18) {
    func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

