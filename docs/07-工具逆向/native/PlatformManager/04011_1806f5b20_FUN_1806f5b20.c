
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f5b20(undefined1 *param_1,char *param_2,longlong *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 uStack_50;
  undefined1 *puStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar2 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  uStack_58 = 1;
  puStack_48 = param_1;
  FUN_180581e20(param_1,&UNK_180769e48,6);
  if (*param_2 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
  }
  FUN_180581e20(param_1,param_2,lVar2);
  FUN_180581e20(param_1,&UNK_180769e50,0x12);
  uVar1 = (**(code **)(*param_3 + 8))(param_3,auStack_40);
  FUN_180581d00(param_1,uVar1,0,0xffffffffffffffff);
  if (0xf < uStack_28) {
    func_0x000180745cac(auStack_40[0]);
  }
  FUN_180581e20(param_1,&UNK_180769e68,0x29);
  uVar1 = (**(code **)(*param_3 + 0x40))(param_3,auStack_40);
  FUN_180581d00(param_1,uVar1,0,0xffffffffffffffff);
  if (0xf < uStack_28) {
    func_0x000180745cac(auStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

