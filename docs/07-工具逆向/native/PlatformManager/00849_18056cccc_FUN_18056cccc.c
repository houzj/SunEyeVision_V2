
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056cccc(undefined4 param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  uint uVar2;
  undefined1 auStack_98 [32];
  int aiStack_78 [4];
  undefined1 uStack_68;
  undefined1 auStack_67 [63];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  iVar1 = *param_3;
  uStack_68 = 0;
  func_0x000180746610(auStack_67,0,0x3f);
  *param_3 = 0;
  aiStack_78[0] = iVar1;
  uVar2 = FUN_180447d70(param_1,&uStack_68,param_2,aiStack_78);
  if (((uVar2 & 0xff000000) != 0x2000000) && (uVar2 == 0)) {
    *param_3 = *param_3 + aiStack_78[0];
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

