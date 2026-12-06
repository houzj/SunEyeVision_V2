
undefined8 FUN_18014d538(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined4 auStackX_18 [4];
  
  auStackX_18[0] = param_3;
  iVar1 = setsockopt(param_2,6,1,auStackX_18,4);
  if (iVar1 == -1) {
    uVar2 = WSAGetLastError();
    FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
    uVar3 = 0xffffffff;
  }
  else {
    uVar3 = 0;
  }
  return uVar3;
}

