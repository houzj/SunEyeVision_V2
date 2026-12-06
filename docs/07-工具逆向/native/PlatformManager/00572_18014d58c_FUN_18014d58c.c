
undefined8 FUN_18014d58c(longlong param_1,undefined8 param_2,int param_3,undefined4 param_4)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  int aiStackX_18 [2];
  undefined4 auStackX_20 [2];
  
  aiStackX_18[0] = param_3;
  auStackX_20[0] = param_4;
  iVar1 = setsockopt(param_2,0xffff,8,aiStackX_18,4);
  if (iVar1 == -1) {
code_r0x00018014d5ca:
    uVar2 = WSAGetLastError();
    FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
    uVar3 = 0xffffffff;
  }
  else {
    if (aiStackX_18[0] != 0) {
      iVar1 = setsockopt(param_2,6,3,auStackX_20,4);
      if (iVar1 == -1) goto code_r0x00018014d5ca;
    }
    uVar3 = 0;
  }
  return uVar3;
}

