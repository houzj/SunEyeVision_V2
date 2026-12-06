
undefined8 FUN_180014b90(longlong param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = *(undefined8 *)(param_1 + 0x38);
  lVar2 = func_0x000180014748(uVar3);
  iVar1 = func_0x000180014700(uVar3);
  if ((lVar2 == 0) || (*param_3 < iVar1)) {
    uVar3 = 0xffffffff;
  }
  else {
    FUN_1800182c0(param_2,lVar2,(longlong)iVar1);
    *param_3 = iVar1;
    uVar3 = 0;
  }
  return uVar3;
}

