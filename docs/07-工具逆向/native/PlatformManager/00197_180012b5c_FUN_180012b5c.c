
int FUN_180012b5c(longlong *param_1)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  
  lVar3 = func_0x0001807466ac(1);
  *param_1 = lVar3;
  if (lVar3 == 0) {
    iVar2 = 0xd;
  }
  else {
    uVar1 = FUN_18000f16c(lVar3);
    iVar2 = func_0x000180012b28(uVar1);
    if (iVar2 != 0) {
      func_0x00018074608e(*param_1);
    }
  }
  return iVar2;
}

