
int FUN_1807387d0(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  int aiStackX_20 [2];
  
  aiStackX_20[0] = 0;
  iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  lVar8 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar2 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar3 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar4 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar5 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar6 = (longlong)aiStackX_20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  lVar7 = (longlong)aiStackX_20[0];
  if ((iVar1 == 0) && (iVar1 = FUN_180738690(param_1,param_2,aiStackX_20), iVar1 == 0)) {
    *param_3 = ((longlong)aiStackX_20[0] << 0x38) +
               lVar8 + lVar2 * 0x100 + lVar3 * 0x10000 + lVar4 * 0x1000000 + (lVar5 << 0x20) +
               (lVar6 << 0x28) + (lVar7 << 0x30);
    return 0;
  }
  *param_3 = 0;
  return iVar1;
}

