
undefined8 FUN_1800f46d0(longlong *param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  if (param_2 < 0) {
    uVar2 = 0xe0000014;
  }
  else {
    FUN_18000fb90();
    iVar1 = (**(code **)(*param_1 + 0x18))(param_1);
    if (param_2 < iVar1) {
      lVar3 = *(longlong *)(*(longlong *)(param_1[2] + 0x60) + 8 + (longlong)param_2 * 8);
      FUN_18000fae0(lVar3,param_3,param_4);
    }
    else {
      lVar3 = FUN_180007330(param_1[2]);
      FUN_18000fae0(lVar3,param_3,param_4);
    }
    *(int *)(lVar3 + 0x20) = (int)param_4;
    *(uint *)(lVar3 + 0x10) = *(uint *)(lVar3 + 0x10) | 1;
    uVar2 = 0;
  }
  return uVar2;
}

