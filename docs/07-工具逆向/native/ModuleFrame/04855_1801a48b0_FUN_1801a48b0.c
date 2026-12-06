
undefined8 FUN_1801a48b0(longlong *param_1,longlong param_2,int param_3)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  iVar1 = (**(code **)(*param_1 + 0x58))();
  if (param_3 < iVar1) {
    uVar3 = 0;
  }
  else {
    lVar4 = (**(code **)(*param_1 + 0x68))(param_1,param_2);
    if (lVar4 - param_2 != (longlong)iVar1) {
      uVar2 = (**(code **)(*param_1 + 0x58))(param_1);
      FUN_1801a4090(iVar1,uVar2,(int)lVar4 - (int)param_2,param_1);
    }
    uVar3 = 1;
  }
  return uVar3;
}

