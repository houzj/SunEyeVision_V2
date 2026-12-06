
int FUN_180012e74(undefined8 param_1,longlong *param_2)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  
  lVar3 = func_0x0001807466ac(1);
  *param_2 = lVar3;
  if (lVar3 == 0) {
    iVar2 = 0xd;
  }
  else {
    uVar1 = func_0x0001800100d4(param_1,lVar3);
    iVar2 = func_0x000180012b28(uVar1);
    if (iVar2 != 0) {
      func_0x00018074608e(*param_2);
    }
  }
  return iVar2;
}

