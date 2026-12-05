
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180721f00(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [16];
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined1 *puStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (lVar1 != 0) {
    uVar3 = FUN_180723860(lVar1,param_4);
    *(undefined8 *)(param_1 + 0x10) = uVar3;
  }
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  cVar2 = FUN_180723160(param_1,&uStack_58);
  if (cVar2 != '\0') {
    puStack_68 = auStack_88;
    uStack_70 = 0xf;
    uStack_78 = 0;
    auStack_88[0] = 0;
    if (*(int *)(param_4 + 0x40) == 3) {
      FUN_180577f30(auStack_88,&uStack_58,0);
      uVar3 = (**(code **)(*param_3 + 0x250))(param_3,param_2,param_4,0);
      cVar2 = FUN_180722f10(param_1,uVar3,auStack_88);
    }
    else {
      FUN_180577f30(auStack_88,&uStack_58,0,0xffffffffffffffff);
      uVar3 = (**(code **)(*param_3 + 0x130))(param_3,param_2,param_4,0);
      cVar2 = FUN_180722f10(param_1,uVar3,auStack_88);
    }
    if (cVar2 != '\0') {
      *(longlong *)(param_1 + 0x10) = lVar1;
    }
  }
  if (0xf < uStack_40) {
    func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

