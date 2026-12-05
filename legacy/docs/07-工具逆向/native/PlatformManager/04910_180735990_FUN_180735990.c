
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180735990(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined1 auStack_58 [32];
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar1 = FUN_180582280(param_1,&UNK_1807cfb78,0xffffffffffffffff,1);
  if ((lVar1 != -1) && (lVar1 + 1 != *(longlong *)(param_1 + 0x10))) {
    puVar2 = (undefined8 *)FUN_1805815f0(param_1,auStack_38,lVar1 + 1,0xffffffffffffffff);
    if (param_2 != puVar2) {
      if (0xf < (ulonglong)param_2[3]) {
        func_0x000180745cac(*param_2);
      }
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      FUN_180581c90(param_2,puVar2);
    }
    if (0xf < uStack_20) {
      func_0x000180745cac(auStack_38[0]);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

