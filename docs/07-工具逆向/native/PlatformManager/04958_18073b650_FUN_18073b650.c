
undefined8 FUN_18073b650(longlong param_1,uint param_2)

{
  longlong lVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  uint uVar5;
  
  lVar4 = param_1;
  uVar5 = param_2;
  iVar2 = func_0x00018073b790();
  if (iVar2 != 0) {
    return 0xfffffffe;
  }
  lVar1 = *(longlong *)(lVar4 + 0x28);
  if ((int)uVar5 < 0) {
    iVar2 = 0;
    param_2 = -param_2;
  }
  else {
    iVar2 = ((int)uVar5 >> 4) + 5;
    if ((int)uVar5 < 0x30) {
      param_2 = param_2 & 0xf;
    }
  }
  if ((param_2 == 0) || (param_2 - 8 < 8)) {
    if ((*(longlong *)(lVar1 + 0x40) != 0) && (*(uint *)(lVar1 + 0x30) != param_2)) {
      (**(code **)(param_1 + 0x38))(*(undefined8 *)(lVar4 + 0x40));
      *(undefined8 *)(lVar1 + 0x40) = 0;
    }
    *(int *)(lVar1 + 0x10) = iVar2;
    *(uint *)(lVar1 + 0x30) = param_2;
    uVar3 = FUN_18073b620(param_1);
  }
  else {
    uVar3 = 0xfffffffe;
  }
  return uVar3;
}

